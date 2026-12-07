using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Tests.Infrastructure
{
    /// <summary>
    /// An in-memory <see cref="HttpMessageHandler"/>: it records every request and answers with the responses
    /// queued on it, in order. Nothing touches the network.
    /// </summary>
    internal sealed class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Queue<Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>> _responses = new();

        /// <summary>Every request sent so far, oldest first.</summary>
        public List<RecordedRequest> Requests { get; } = new();

        /// <summary>The single request sent so far; fails when there were none or several.</summary>
        public RecordedRequest SingleRequest => Requests.Single();

        /// <summary>Queues a JSON response.</summary>
        public FakeHttpMessageHandler EnqueueJson(
            string json, HttpStatusCode statusCode = HttpStatusCode.OK, params (string Name, string Value)[] headers)
        {
            return Enqueue(statusCode, json, "application/json", headers);
        }

        /// <summary>Queues a response with any (or no) body.</summary>
        public FakeHttpMessageHandler Enqueue(
            HttpStatusCode statusCode,
            string? body = null,
            string contentType = "application/json",
            params (string Name, string Value)[] headers)
        {
            return Enqueue((_, _) =>
            {
                var response = new HttpResponseMessage(statusCode);
                if (body != null)
                {
                    response.Content = new StringContent(body, Encoding.UTF8, contentType);
                }

                foreach (var (name, value) in headers)
                {
                    response.Headers.TryAddWithoutValidation(name, value);
                }

                return Task.FromResult(response);
            });
        }

        /// <summary>
        /// Queues a binary response (e.g. a PDF). The bytes are sent untouched; <paramref name="fileName"/>, when
        /// given, is sent as <c>Content-Disposition: attachment; filename="..."</c>.
        /// </summary>
        public FakeHttpMessageHandler EnqueueBytes(
            byte[] content,
            string? contentType = "application/pdf",
            HttpStatusCode statusCode = HttpStatusCode.OK,
            string? fileName = null,
            params (string Name, string Value)[] headers)
        {
            return Enqueue((_, _) =>
            {
                var response = new HttpResponseMessage(statusCode) { Content = new ByteArrayContent(content) };
                if (contentType != null)
                {
                    response.Content.Headers.TryAddWithoutValidation("Content-Type", contentType);
                }

                if (fileName != null)
                {
                    response.Content.Headers.TryAddWithoutValidation(
                        "Content-Disposition", $"attachment; filename=\"{fileName}\"");
                }

                foreach (var (name, value) in headers)
                {
                    if (!response.Headers.TryAddWithoutValidation(name, value))
                    {
                        response.Content.Headers.TryAddWithoutValidation(name, value);
                    }
                }

                return Task.FromResult(response);
            });
        }

        /// <summary>Queues an exception thrown instead of a response (e.g. <see cref="HttpRequestException"/>).</summary>
        public FakeHttpMessageHandler EnqueueException(Exception exception)
        {
            return Enqueue((_, _) => Task.FromException<HttpResponseMessage>(exception));
        }

        /// <summary>Queues a response that never arrives: the call only ends by timeout or cancellation.</summary>
        public FakeHttpMessageHandler EnqueueNeverCompletes()
        {
            return Enqueue(async (_, cancellationToken) =>
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                throw new InvalidOperationException("unreachable");
            });
        }

        /// <summary>Queues a custom responder.</summary>
        public FakeHttpMessageHandler Enqueue(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
        {
            _responses.Enqueue(responder);
            return this;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(await RecordedRequest.CaptureAsync(request));

            if (_responses.Count == 0)
            {
                throw new InvalidOperationException(
                    $"FakeHttpMessageHandler has no response queued for {request.Method} {request.RequestUri}.");
            }

            return await _responses.Dequeue()(request, cancellationToken);
        }
    }

    /// <summary>A snapshot of a request, taken before the SDK disposes it.</summary>
    internal sealed class RecordedRequest
    {
        private RecordedRequest(HttpMethod method, Uri uri, Dictionary<string, string> headers, string? body)
        {
            Method = method;
            Uri = uri;
            Headers = headers;
            Body = body;
        }

        public HttpMethod Method { get; }

        /// <summary>The absolute request URI.</summary>
        public Uri Uri { get; }

        /// <summary>The path and query exactly as sent, e.g. <c>/v2/accounts?page=2</c>.</summary>
        public string PathAndQuery => Uri.PathAndQuery;

        /// <summary>Request and content headers; names are case-insensitive, repeated values joined with ", ".</summary>
        public IReadOnlyDictionary<string, string> Headers { get; }

        /// <summary>The request body as text, or null when there was none.</summary>
        public string? Body { get; }

        /// <summary>The request body parsed as JSON (dates left as strings); fails when there is no body.</summary>
        public JToken JsonBody => Withmono.Sdk.Http.MonoJson.Parse(Body ?? throw new InvalidOperationException("The request had no body."));

        /// <summary>
        /// Asserts that the JSON body equals <paramref name="expectedJson"/> structurally: property order and
        /// whitespace are ignored, but every property and value must match and no extra property may be present.
        /// </summary>
        public void ShouldHaveJsonBody(string expectedJson)
        {
            var expected = Withmono.Sdk.Http.MonoJson.Parse(expectedJson);
            if (!JToken.DeepEquals(JsonBody, expected))
            {
                throw new Shouldly.ShouldAssertException(
                    $"Request body\n{JsonBody.ToString(Newtonsoft.Json.Formatting.Indented)}\nshould be\n{expected.ToString(Newtonsoft.Json.Formatting.Indented)}");
            }
        }

        /// <summary>The value of a header, or null when it was not sent.</summary>
        public string? Header(string name) => Headers.TryGetValue(name, out var value) ? value : null;

        internal static async Task<RecordedRequest> CaptureAsync(HttpRequestMessage request)
        {
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in request.Headers)
            {
                headers[header.Key] = string.Join(", ", header.Value);
            }

            string? body = null;
            if (request.Content != null)
            {
                foreach (var header in request.Content.Headers)
                {
                    headers[header.Key] = string.Join(", ", header.Value);
                }

                body = await request.Content.ReadAsStringAsync();
            }

            return new RecordedRequest(request.Method, request.RequestUri!, headers, body);
        }
    }
}
