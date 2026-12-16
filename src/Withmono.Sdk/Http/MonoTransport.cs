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
    /// URIs are absolute and every header is set on the individual request, so a shared or
    /// factory-managed client is safe to pass in.
    /// </summary>
    internal sealed class MonoTransport : IMonoTransport, IDisposable
    {
        internal const string SecretKeyHeader = "mono-sec-key";
        internal const string RealtimeHeader = "x-realtime";
        internal const string SessionIdHeader = "x-session-id";

        private const string JsonMediaType = "application/json";

        // Default for file endpoints. The two Lookup PDF operations send "application/pdf, application/json" instead, as the Python SDK does.
        private const string AnyMediaType = "*/*";

        private static readonly byte[] EmptyBody = new byte[0];

        private static readonly string UserAgentVersion =
            typeof(MonoTransport).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";

        private readonly HttpClient _httpClient;
        private readonly bool _ownsHttpClient;
        private readonly string _secretKey;
        private readonly string _baseUrl;
        private readonly TimeSpan _defaultTimeout;

        /// <param name="options">Options already validated with <see cref="MonoClientOptions.ValidatedCopy()"/>.</param>
        /// <param name="httpClient">The client to send with.</param>
        /// <param name="ownsHttpClient">Whether <see cref="Dispose"/> disposes <paramref name="httpClient"/>.</param>
        public MonoTransport(MonoClientOptions options, HttpClient httpClient, bool ownsHttpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _ownsHttpClient = ownsHttpClient;
            _secretKey = options.SecretKey;
            _baseUrl = options.BaseUrl;
            _defaultTimeout = options.Timeout;
        }

        public async Task<MonoResponse<T>> SendAsync<T>(
            MonoRequest request, RequestOptions? options, CancellationToken cancellationToken)
        {
            var response = await SendCoreAsync(request, options, JsonMediaType, cancellationToken).ConfigureAwait(false);
            var rawBody = DecodeBody(response.Body);
            if (!response.IsSuccess)
            {
                throw MonoApiException.FromResponse(response.StatusCode, rawBody, response.Headers).RedactSecret(_secretKey);
            }

            return BuildResponse<T>(response.StatusCode, response.Headers, rawBody, request.EnvelopeMode);
        }

        public async Task<MonoFileResponse> SendFileAsync(
            MonoRequest request, RequestOptions? options, CancellationToken cancellationToken)
        {
            var response = await SendCoreAsync(request, options, AnyMediaType, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccess)
            {
                // Errors are JSON even on file endpoints, so only an error body is decoded as text.
                throw MonoApiException.FromResponse(response.StatusCode, DecodeBody(response.Body), response.Headers)
                    .RedactSecret(_secretKey);
            }

            return new MonoFileResponse(
                response.Body, response.ContentType, response.FileName, response.StatusCode, response.Headers);
        }

        public void Dispose()
        {
            if (_ownsHttpClient)
            {
                _httpClient.Dispose();
            }
        }

        /// <summary>
        /// Turns a decoded 2xx body into a <see cref="MonoResponse{T}"/>. Data that does not fit
        /// <typeparamref name="T"/> becomes a deserialization warning instead of an exception.
        /// </summary>
        /// <exception cref="MonoInvalidResponseException">The body is not empty and not valid JSON.</exception>
        internal static MonoResponse<T> BuildResponse<T>(
            HttpStatusCode statusCode, IReadOnlyDictionary<string, string> headers, string rawBody, MonoEnvelopeMode envelopeMode)
        {
            if (string.IsNullOrWhiteSpace(rawBody))
            {
                return new MonoResponse<T>(
                    default, statusCode, headers, rawBody, null, envelopeMode == MonoEnvelopeMode.Enveloped, null);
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

            var enveloped = envelopeMode == MonoEnvelopeMode.Enveloped
                || (envelopeMode == MonoEnvelopeMode.Detect && HasEnvelope(json));
            var warnings = new List<string>();
            T? data;
            if (!enveloped)
            {
                data = MonoJson.ToObject<T>(json, warnings);
            }
            else if (json is JObject envelope)
            {
                data = MonoJson.ToObject<T>(envelope["data"], warnings);
            }
            else
            {
                data = default;
                warnings.Add("The response body is not a JSON object, so no envelope could be read.");
            }

            return new MonoResponse<T>(
                data, statusCode, headers, rawBody, json, enveloped, warnings.Count == 0 ? null : warnings.ToArray());
        }

        /// <summary>
        /// Whether a body read with <see cref="MonoEnvelopeMode.Detect"/> carries the standard envelope: a JSON
        /// object with a <c>data</c> key alongside <c>status</c> and/or <c>message</c>.
        /// </summary>
        private static bool HasEnvelope(JToken json) =>
            json is JObject body
            && body.Property("data") != null
            && (body.Property("status") != null || body.Property("message") != null);

        /// <summary>
        /// Sends the request exactly once and buffers the whole response. Failures to send or read become
        /// SDK exceptions; the HTTP status is not checked here.
        /// </summary>
        private async Task<RawResponse> SendCoreAsync(
            MonoRequest request, RequestOptions? options, string accept, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var timeout = ResolveTimeout(options);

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
                        return await ReadResponseAsync(response).ConfigureAwait(false);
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
                    throw new MonoNetworkException(
                        "The request to Mono failed: " + ex.Message.Replace(_secretKey, MonoApiException.Redacted), ex);
                }
                catch (IOException ex)
                {
                    throw new MonoNetworkException(
                        "The response from Mono could not be read: " + ex.Message.Replace(_secretKey, MonoApiException.Redacted),
                        ex);
                }
            }
        }

        /// <summary>The per-call timeout when one is given (validated here), otherwise the client's.</summary>
        private TimeSpan ResolveTimeout(RequestOptions? options)
        {
            if (options?.Timeout is TimeSpan perCallTimeout)
            {
                MonoClientOptions.ValidateTimeout(perCallTimeout, nameof(RequestOptions.Timeout));
                return perCallTimeout;
            }

            return _defaultTimeout;
        }

        private static async Task<RawResponse> ReadResponseAsync(HttpResponseMessage response)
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

        private HttpRequestMessage BuildMessage(MonoRequest request, RequestOptions? options, string accept)
        {
            var message = new HttpRequestMessage(request.Method, BuildUri(request, options));
            try
            {
                message.Content = BuildContent(request);
                ApplyHeaders(message, request, options, accept);
                return message;
            }
            catch
            {
                message.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Sets the request headers from least to most specific, each one replacing an earlier header of the
        /// same name: SDK defaults and the secret key, then operation headers, then <see cref="RequestOptions"/>.
        /// </summary>
        private void ApplyHeaders(HttpRequestMessage message, MonoRequest request, RequestOptions? options, string accept)
        {
            message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(accept));

            // Respect a User-Agent the caller configured on an injected HttpClient.
            if (_httpClient.DefaultRequestHeaders.UserAgent.Count == 0)
            {
                message.Headers.UserAgent.Add(new ProductInfoHeaderValue("Withmono.Sdk", UserAgentVersion));
            }

            SetHeader(message, SecretKeyHeader, _secretKey);

            foreach (var header in request.Headers)
            {
                SetHeader(message, header.Key, header.Value);
            }

            if (options == null)
            {
                return;
            }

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

        private Uri BuildUri(MonoRequest request, RequestOptions? options)
        {
            var query = MergeQuery(request, options);
            var url = new StringBuilder(_baseUrl).Append(request.Path);
            for (var i = 0; i < query.Count; i++)
            {
                url.Append(i == 0 ? '?' : '&')
                    .Append(Uri.EscapeDataString(query[i].Key))
                    .Append('=')
                    .Append(Uri.EscapeDataString(query[i].Value));
            }

            return new Uri(url.ToString(), UriKind.Absolute);
        }

        /// <summary>
        /// The operation's query parameters, with each non-null <see cref="RequestOptions.QueryParameters"/>
        /// entry replacing every operation parameter of the same name.
        /// </summary>
        private static List<KeyValuePair<string, string>> MergeQuery(MonoRequest request, RequestOptions? options)
        {
            if (options == null || options.QueryParameters.Count == 0)
            {
                return request.Query;
            }

            // Copy so the extra parameters do not leak into the MonoRequest.
            var query = new List<KeyValuePair<string, string>>(request.Query);
            foreach (var extra in options.QueryParameters)
            {
                if (extra.Value == null)
                {
                    continue;
                }

                query.RemoveAll(existing => existing.Key == extra.Key);
                query.Add(extra);
            }

            return query;
        }

        private static HttpContent? BuildContent(MonoRequest request)
        {
            if (request.IsMultipart)
            {
                if (request.Body != null)
                {
                    throw new InvalidOperationException("A request cannot have both a JSON body and multipart parts.");
                }

                return BuildMultipartContent(request);
            }

            return request.Body == null
                ? null
                : new StringContent(MonoJson.Serialize(request.Body), Encoding.UTF8, JsonMediaType);
        }

        private static MultipartFormDataContent BuildMultipartContent(MonoRequest request)
        {
            var multipart = new MultipartFormDataContent();
            foreach (var field in request.FormFields)
            {
                var fieldContent = new StringContent(field.Value, Encoding.UTF8);
                fieldContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data") { Name = Quote(field.Key) };
                multipart.Add(fieldContent);
            }

            foreach (var part in request.Files)
            {
                var file = part.Value;
                var fileContent = new LeaveOpenStreamContent(file.Content);
                // Quoted, as the Python SDK sends it; this is the form Mono's sandbox accepted.
                fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = Quote(part.Key),
                    FileName = Quote(file.FileName),
                };
                if (MediaTypeHeaderValue.TryParse(file.ContentType, out var mediaType))
                {
                    fileContent.Headers.ContentType = mediaType;
                }

                multipart.Add(fileContent);
            }

            return multipart;
        }

        private static string Quote(string value) => "\"" + value + "\"";

        /// <summary>Replaces a request header. A null value leaves the header untouched.</summary>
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
                // Thrown for invalid names and for content headers (e.g. Content-Type), which cannot go here.
                added = false;
            }

            if (!added)
            {
                throw new ArgumentException($"'{name}' cannot be set as a request header.");
            }
        }

        /// <summary>
        /// Response and content headers in one case-insensitive dictionary; repeated values are joined
        /// with <c>", "</c>.
        /// </summary>
        private static IReadOnlyDictionary<string, string> ReadHeaders(HttpResponseMessage response)
        {
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            CopyHeaders(response.Headers, headers);
            if (response.Content != null)
            {
                CopyHeaders(response.Content.Headers, headers);
            }

            return new ReadOnlyDictionary<string, string>(headers);
        }

        private static void CopyHeaders(HttpHeaders source, Dictionary<string, string> destination)
        {
            foreach (var header in source)
            {
                destination[header.Key] = string.Join(", ", header.Value);
            }
        }

        private static string? ReadContentType(HttpResponseMessage response)
        {
            var mediaType = response.Content?.Headers.ContentType?.MediaType;
            return string.IsNullOrWhiteSpace(mediaType) ? null : mediaType;
        }

        /// <summary>
        /// The file name of the Content-Disposition header, reduced to its last path segment because the
        /// server chooses it and callers may use it to build a local path. Null when absent or unusable.
        /// </summary>
        private static string? ReadFileName(HttpResponseMessage response)
        {
            ContentDispositionHeaderValue? disposition;
            try
            {
                disposition = response.Content?.Headers.ContentDisposition;
            }
            catch (Exception ex) when (ex is FormatException || ex is InvalidOperationException)
            {
                // A malformed header only costs the file name, not the download.
                return null;
            }

            var name = disposition?.FileNameStar ?? disposition?.FileName;
            if (name == null)
            {
                return null;
            }

            name = name.Trim().Trim('"');
            var lastSeparator = name.LastIndexOfAny(new[] { '/', '\\' });
            if (lastSeparator >= 0)
            {
                name = name.Substring(lastSeparator + 1);
            }

            name = name.Trim();
            return name.Length == 0 || name == "." || name == ".." ? null : name;
        }

        /// <summary>
        /// Decodes a body as UTF-8. A leading byte order mark is dropped: <see cref="Encoding.GetString(byte[])"/>
        /// would keep it as U+FEFF, which the JSON parser rejects.
        /// </summary>
        private static string DecodeBody(byte[] bytes)
        {
            var hasBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            return hasBom
                ? Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3)
                : Encoding.UTF8.GetString(bytes);
        }

        /// <summary>A fully buffered HTTP response, before its status is checked.</summary>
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

        /// <summary>
        /// Stream content that leaves the caller's stream open: <see cref="StreamContent"/> would dispose the
        /// <see cref="MonoFile"/> stream along with the request, and the SDK does not own it.
        /// </summary>
        private sealed class LeaveOpenStreamContent : HttpContent
        {
            private readonly Stream _source;

            public LeaveOpenStreamContent(Stream source)
            {
                _source = source;
            }

            protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
            {
                return _source.CopyToAsync(stream);
            }

            protected override bool TryComputeLength(out long length)
            {
                if (_source.CanSeek)
                {
                    length = _source.Length - _source.Position;
                    return true;
                }

                length = 0;
                return false;
            }
        }
    }
}
