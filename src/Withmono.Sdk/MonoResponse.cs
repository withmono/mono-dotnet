using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using Withmono.Sdk.Http;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk
{
    /// <summary>
    /// The parts of a Mono API response that do not depend on the type of its data: HTTP details, the raw
    /// body, and the envelope fields (<c>status</c>, <c>message</c>, <c>timestamp</c>, pagination).
    /// </summary>
    public abstract class MonoResponse
    {
        internal const string HasNewDataHeader = "x-has-new-data";
        internal const string JobIdHeader = "x-job-id";
        internal const string JobStatusHeader = "x-job-status";

        private static readonly IReadOnlyDictionary<string, string> NoHeaders =
            new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

        private static readonly IReadOnlyList<string> NoWarnings = new string[0];

        private protected MonoResponse(
            HttpStatusCode statusCode,
            IReadOnlyDictionary<string, string>? headers,
            string? rawBody,
            JToken? json,
            bool enveloped,
            IReadOnlyList<string>? warnings)
        {
            StatusCode = statusCode;
            Headers = headers ?? NoHeaders;
            RawBody = rawBody ?? string.Empty;
            Json = json;
            DeserializationWarnings = warnings ?? NoWarnings;

            if (enveloped && json is JObject envelope)
            {
                Status = MonoJson.AsString(envelope["status"]);
                Message = MonoJson.AsString(envelope["message"]);
                var timestamp = envelope["timestamp"];
                if (timestamp == null || timestamp.Type == JTokenType.Null)
                {
                    // Some Direct Debit bodies spell the key "timestamps".
                    timestamp = envelope["timestamps"];
                }

                Timestamp = MonoJson.AsDateTimeOffset(timestamp);
                ResponseCode = MonoJson.AsString(MonoJson.ResponseCodeToken(envelope));
                Pagination = MonoPagination.FromEnvelope(envelope);
            }
        }

        /// <summary>The HTTP status code.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>
        /// The response headers (including content headers). Names are case-insensitive; a header sent
        /// several times has its values joined with <c>", "</c>.
        /// </summary>
        public IReadOnlyDictionary<string, string> Headers { get; }

        /// <summary>The response body exactly as received (empty when there was none).</summary>
        public string RawBody { get; }

        /// <summary>
        /// The whole response body as JSON, or null when the body was empty. Strings that look like dates
        /// are left as strings. Use it to reach anything the typed model does not cover.
        /// </summary>
        public JToken? Json { get; }

        /// <summary>The envelope's <c>status</c>, e.g. <c>successful</c>. Null for un-enveloped responses.</summary>
        public string? Status { get; }

        /// <summary>The envelope's <c>message</c>.</summary>
        public string? Message { get; }

        /// <summary>
        /// The envelope's <c>timestamp</c> (or <c>timestamps</c>, the spelling some Direct Debit responses use
        /// when <c>timestamp</c> is absent); null when missing or not a date.
        /// </summary>
        public DateTimeOffset? Timestamp { get; }

        /// <summary>
        /// The envelope's <c>response_code</c>, returned by some payment operations (e.g. <c>"00"</c>), or its
        /// camelCase spelling <c>responseCode</c>, returned by the Partners API as a number (e.g. <c>"99"</c>).
        /// Always a string, whatever the JSON type; <c>response_code</c> wins when both are present.
        /// </summary>
        public string? ResponseCode { get; }

        /// <summary>
        /// Pagination details, when the response carries them: a top-level <c>meta</c>, <c>meta.paging</c>,
        /// <c>paging</c> or <c>pagination</c> object, or <c>paging</c>, <c>meta</c> or <c>pagination</c> inside
        /// <c>data</c>. Null otherwise.
        /// </summary>
        public MonoPagination? Pagination { get; }

        /// <summary>
        /// The <c>x-has-new-data</c> header of a real-time request: whether new data was fetched (and billed).
        /// Null when the header is absent.
        /// </summary>
        public bool? HasNewData =>
            Headers.TryGetValue(HasNewDataHeader, out var value) && bool.TryParse(value.Trim(), out var parsed)
                ? parsed
                : (bool?)null;

        /// <summary>The <c>x-job-id</c> header of a real-time request: the id of the background sync job.</summary>
        public string? JobId => Headers.TryGetValue(JobIdHeader, out var value) ? value : null;

        /// <summary>
        /// The <c>x-job-status</c> header of a real-time request, as sent
        /// (documented values: <c>finished</c>, <c>processing</c>, <c>failed</c>; casing varies).
        /// </summary>
        public string? JobStatus => Headers.TryGetValue(JobStatusHeader, out var value) ? value : null;

        /// <summary>
        /// Notes about values that could not be converted to the typed model. Such values are left at their
        /// default instead of failing the call; the originals remain available through <see cref="Json"/>.
        /// Empty when the body mapped cleanly.
        /// </summary>
        public IReadOnlyList<string> DeserializationWarnings { get; }
    }

    /// <summary>
    /// A successful Mono API response: the typed <see cref="Data"/> plus everything in <see cref="MonoResponse"/>.
    /// </summary>
    /// <typeparam name="T">The type of the response data.</typeparam>
    public sealed class MonoResponse<T> : MonoResponse
    {
        /// <summary>
        /// Creates a response by hand, for test doubles of the SDK's resource interfaces.
        /// </summary>
        /// <param name="data">The typed data.</param>
        /// <param name="statusCode">The HTTP status code.</param>
        /// <param name="rawBody">An optional raw body; when it is a JSON envelope, the envelope fields are read from it.</param>
        /// <param name="headers">Optional response headers (use a case-insensitive dictionary).</param>
        public MonoResponse(
            T? data,
            HttpStatusCode statusCode = HttpStatusCode.OK,
            string? rawBody = null,
            IReadOnlyDictionary<string, string>? headers = null)
            : this(data, statusCode, headers, rawBody, MonoJson.TryParse(rawBody), enveloped: true, warnings: null)
        {
        }

        internal MonoResponse(
            T? data,
            HttpStatusCode statusCode,
            IReadOnlyDictionary<string, string>? headers,
            string? rawBody,
            JToken? json,
            bool enveloped,
            IReadOnlyList<string>? warnings)
            : base(statusCode, headers, rawBody, json, enveloped, warnings)
        {
            Data = data;
        }

        /// <summary>
        /// The response data: the envelope's <c>data</c> field, or the whole body for un-enveloped endpoints.
        /// Null when Mono returned no data.
        /// </summary>
        public T? Data { get; }
    }
}
