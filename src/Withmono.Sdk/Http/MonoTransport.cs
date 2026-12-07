using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Http
{
    /// <summary>
    /// <see cref="IMonoTransport"/> over <see cref="HttpClient"/>. It never changes the client it is given:
    /// URIs are absolute and every header is set on the individual request.
    /// </summary>
    internal sealed class MonoTransport : IMonoTransport, IDisposable
    {
        internal const string SecretKeyHeader = "mono-sec-key";
        internal const string RealtimeHeader = "x-realtime";
        internal const string SessionIdHeader = "x-session-id";

        private const string JsonMediaType = "application/json";

        // File endpoints answer with a file on success and JSON on failure; this is also what the documented
        // curl examples send.
        private const string AnyMediaType = "*/*";

        private static readonly byte[] EmptyBody = new byte[0];

        private static readonly string UserAgentVersion =
            typeof(MonoTransport).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";

        private readonly HttpClient _httpClient;
        private readonly bool _ownsHttpClient;
        private readonly string _secretKey;
        private readonly string _baseUrl;
        private readonly TimeSpan _timeout;

        /// <param name="options">Options already validated with <see cref="MonoClientOptions.ValidatedCopy"/>.</param>
        /// <param name="httpClient">The client to send with.</param>
        /// <param name="ownsHttpClient">Whether <see cref="Dispose"/> disposes <paramref name="httpClient"/>.</param>
        public MonoTransport(MonoClientOptions options, HttpClient httpClient, bool ownsHttpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _ownsHttpClient = ownsHttpClient;
            _secretKey = options.SecretKey;
            _baseUrl = options.BaseUrl;
            _timeout = options.Timeout;
        }

        public async Task<MonoResponse<T>> SendAsync<T>(
            MonoRequest request, RequestOptions? options, CancellationToken cancellationToken)
        {
            var raw = await SendCoreAsync(request, options, JsonMediaType, cancellationToken).ConfigureAwait(false);
            var rawBody = DecodeBody(raw.Body);
            if (!raw.IsSuccess)
            {
                throw MonoApiException.FromResponse(raw.StatusCode, rawBody, raw.Headers);
            }

            return BuildResponse<T>(raw.StatusCode, raw.Headers, rawBody, request.Unenveloped);
        }

        public async Task<MonoFileResponse> SendFileAsync(
            MonoRequest request, RequestOptions? options, CancellationToken cancellationToken)
        {
            var raw = await SendCoreAsync(request, options, AnyMediaType, cancellationToken).ConfigureAwait(false);
            if (!raw.IsSuccess)
            {
                // Errors are JSON even on file endpoints; only here is the body decoded as text.
                throw MonoApiException.FromResponse(raw.StatusCode, DecodeBody(raw.Body), raw.Headers);
            }

            return new MonoFileResponse(raw.Body, raw.ContentType, raw.FileName, raw.StatusCode, raw.Headers);
        }

        private async Task<RawResponse> SendCoreAsync(
            MonoRequest request, RequestOptions? options, string accept, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var timeout = options?.Timeout ?? _timeout;
            if (options?.Timeout != null)
            {
                MonoClientOptions.ValidateTimeout(timeout, nameof(RequestOptions.Timeout));
            }

            // Do not start a request the caller has already given up on.
            cancellationToken.ThrowIfCancellationRequested();

            using (var message = BuildMessage(request, options, accept))
            using (var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                if (timeout != Timeout.InfiniteTimeSpan)
                {
                    timeoutSource.CancelAfter(timeout);
                }

                try
                {
                    // ResponseContentRead buffers the body inside SendAsync, so the timeout covers it too.
                    using (var response = await _httpClient
                               .SendAsync(message, HttpCompletionOption.ResponseContentRead, timeoutSource.Token)
                               .ConfigureAwait(false))
                    {
                        var body = response.Content == null
                            ? EmptyBody
                            : await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                        return new RawResponse(
                            response.StatusCode,
                            ReadHeaders(response),
                            body,
                            ReadContentType(response),
                            ReadFileName(response));
                    }
                }
                catch (OperationCanceledException ex)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        // The caller cancelled: surface it as cancellation carrying the caller's token.
                        throw new OperationCanceledException(ex.Message, ex, cancellationToken);
                    }

                    // Our timeout, or the injected HttpClient's own Timeout, elapsed.
                    throw new MonoTimeoutException(timeout, ex);
                }
                catch (HttpRequestException ex)
                {
                    throw new MonoNetworkException("The request to Mono failed: " + ex.Message, ex);
                }
                catch (IOException ex)
                {
                    throw new MonoNetworkException("The response from Mono could not be read: " + ex.Message, ex);
                }
            }
        }

        public void Dispose()
        {
            if (_ownsHttpClient)
            {
                _httpClient.Dispose();
            }
        }

        internal static MonoResponse<T> BuildResponse<T>(
            HttpStatusCode statusCode, IReadOnlyDictionary<string, string> headers, string rawBody, bool unenveloped)
        {
            if (string.IsNullOrWhiteSpace(rawBody))
            {
                return new MonoResponse<T>(default, statusCode, headers, rawBody, null, !unenveloped, null);
            }

            JToken json;
            try
            {
                json = MonoJson.Parse(rawBody);
            }
            catch (JsonException ex)
            {
                throw new MonoInvalidResponseException(statusCode, rawBody, headers, ex);
            }

            var warnings = new List<string>();
            T? data;
            if (unenveloped)
            {
                data = MonoJson.ToObject<T>(json, warnings);
            }
            else
            {
                data = json is JObject envelope ? MonoJson.ToObject<T>(envelope["data"], warnings) : default;
                if (!(json is JObject))
                {
                    warnings.Add("The response body is not a JSON object, so no envelope could be read.");
                }
            }

            return new MonoResponse<T>(
                data, statusCode, headers, rawBody, json, !unenveloped, warnings.Count == 0 ? null : warnings.ToArray());
        }

        private HttpRequestMessage BuildMessage(MonoRequest request, RequestOptions? options, string accept)
        {
            var message = new HttpRequestMessage(request.Method, BuildUri(request, options));
            try
            {
                message.Content = BuildContent(request);

                message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(accept));
                if (_httpClient.DefaultRequestHeaders.UserAgent.Count == 0)
                {
                    message.Headers.UserAgent.Add(new ProductInfoHeaderValue("Withmono.Sdk", UserAgentVersion));
                }

                SetHeader(message, SecretKeyHeader, _secretKey);

                foreach (var header in request.Headers)
                {
                    SetHeader(message, header.Key, header.Value);
                }

                if (options != null)
                {
                    if (options.Realtime)
                    {
                        SetHeader(message, RealtimeHeader, "true");
                    }

                    if (options.SessionId != null)
                    {
                        SetHeader(message, SessionIdHeader, options.SessionId);
                    }

                    foreach (var header in options.Headers)
                    {
                        SetHeader(message, header.Key, header.Value);
                    }
                }

                return message;
            }
            catch
            {
                message.Dispose();
                throw;
            }
        }

        private Uri BuildUri(MonoRequest request, RequestOptions? options)
        {
            var query = request.Query;
            if (options != null && options.QueryParameters.Count > 0)
            {
                query = new List<KeyValuePair<string, string>>(request.Query);
                foreach (var extra in options.QueryParameters)
                {
                    if (extra.Value == null)
                    {
                        continue;
                    }

                    query.RemoveAll(existing => existing.Key == extra.Key);
                    query.Add(extra);
                }
            }

            var builder = new StringBuilder(_baseUrl).Append(request.Path);
            for (var i = 0; i < query.Count; i++)
            {
                builder.Append(i == 0 ? '?' : '&')
                    .Append(Uri.EscapeDataString(query[i].Key))
                    .Append('=')
                    .Append(Uri.EscapeDataString(query[i].Value));
            }

            return new Uri(builder.ToString(), UriKind.Absolute);
        }

        private static HttpContent? BuildContent(MonoRequest request)
        {
            if (request.IsMultipart)
            {
                if (request.Body != null)
                {
                    throw new InvalidOperationException("A request cannot have both a JSON body and multipart parts.");
                }

                var multipart = new MultipartFormDataContent();
                foreach (var field in request.FormFields)
                {
                    multipart.Add(new StringContent(field.Value, Encoding.UTF8), field.Key);
                }

                foreach (var part in request.Files)
                {
                    var fileContent = new LeaveOpenStreamContent(part.Value.Content);
                    if (MediaTypeHeaderValue.TryParse(part.Value.ContentType, out var mediaType))
                    {
                        fileContent.Headers.ContentType = mediaType;
                    }

                    multipart.Add(fileContent, part.Key, part.Value.FileName);
                }

                return multipart;
            }

            return request.Body == null
                ? null
                : new StringContent(MonoJson.Serialize(request.Body), Encoding.UTF8, "application/json");
        }

        private static void SetHeader(HttpRequestMessage message, string name, string? value)
        {
            if (value == null)
            {
                return;
            }

            // Never echo header values in these messages: one of them is the secret key.
            if (value.IndexOf('\r') >= 0 || value.IndexOf('\n') >= 0)
            {
                throw new ArgumentException($"The value of the '{name}' header contains a line break.");
            }

            bool added;
            try
            {
                message.Headers.Remove(name);
                added = message.Headers.TryAddWithoutValidation(name, value);
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is FormatException)
            {
                added = false;
            }

            if (!added)
            {
                throw new ArgumentException($"'{name}' cannot be set as a request header.");
            }
        }

        private static IReadOnlyDictionary<string, string> ReadHeaders(HttpResponseMessage response)
        {
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in response.Headers)
            {
                headers[header.Key] = string.Join(", ", header.Value);
            }

            if (response.Content != null)
            {
                foreach (var header in response.Content.Headers)
                {
                    headers[header.Key] = string.Join(", ", header.Value);
                }
            }

            return new ReadOnlyDictionary<string, string>(headers);
        }

        private static string? ReadContentType(HttpResponseMessage response)
        {
            var mediaType = response.Content?.Headers.ContentType?.MediaType;
            return string.IsNullOrWhiteSpace(mediaType) ? null : mediaType;
        }

        /// <summary>The file name of a Content-Disposition header, reduced to its last path segment.</summary>
        private static string? ReadFileName(HttpResponseMessage response)
        {
            ContentDispositionHeaderValue? disposition;
            try
            {
                disposition = response.Content?.Headers.ContentDisposition;
            }
            catch (Exception ex) when (ex is FormatException || ex is InvalidOperationException)
            {
                return null;
            }

            var name = disposition?.FileNameStar ?? disposition?.FileName;
            if (name == null)
            {
                return null;
            }

            name = name.Trim().Trim('"');
            var separator = name.LastIndexOfAny(new[] { '/', '\\' });
            if (separator >= 0)
            {
                name = name.Substring(separator + 1);
            }

            name = name.Trim();
            return name.Length == 0 || name == "." || name == ".." ? null : name;
        }

        private static string DecodeBody(byte[] bytes)
        {
            var hasBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            return hasBom
                ? Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3)
                : Encoding.UTF8.GetString(bytes);
        }

        private readonly struct RawResponse
        {
            public RawResponse(
                HttpStatusCode statusCode,
                IReadOnlyDictionary<string, string> headers,
                byte[] body,
                string? contentType,
                string? fileName)
            {
                StatusCode = statusCode;
                Headers = headers;
                Body = body;
                ContentType = contentType;
                FileName = fileName;
            }

            public HttpStatusCode StatusCode { get; }

            public IReadOnlyDictionary<string, string> Headers { get; }

            public byte[] Body { get; }

            public string? ContentType { get; }

            public string? FileName { get; }

            public bool IsSuccess => (int)StatusCode >= 200 && (int)StatusCode <= 299;
        }

        /// <summary>Stream content that leaves the caller's stream open when the request is disposed.</summary>
        private sealed class LeaveOpenStreamContent : HttpContent
        {
            private readonly Stream _stream;

            public LeaveOpenStreamContent(Stream stream)
            {
                _stream = stream;
            }

            protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
            {
                return _stream.CopyToAsync(stream);
            }

            protected override bool TryComputeLength(out long length)
            {
                if (_stream.CanSeek)
                {
                    length = _stream.Length - _stream.Position;
                    return true;
                }

                length = 0;
                return false;
            }
        }
    }
}
