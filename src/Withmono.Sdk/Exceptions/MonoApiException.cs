using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using Withmono.Sdk.Http;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk
{
    /// <summary>
    /// Mono answered with a non-2xx HTTP status. More specific subclasses exist for the documented statuses;
    /// any other status is reported with this type.
    /// </summary>
    /// <remarks>
    /// The error body is parsed defensively: it may be the usual
    /// <c>{"status":"failed","message":"...","data":null}</c> envelope, a bare <c>{"message":"..."}</c>,
    /// empty, or not JSON at all. Whatever was received is kept in <see cref="RawBody"/>.
    /// </remarks>
    public class MonoApiException : MonoException
    {
        /// <summary>Creates the exception from an HTTP status and the raw error body.</summary>
        /// <param name="statusCode">The HTTP status code.</param>
        /// <param name="rawBody">The response body as received; may be null, empty or not JSON.</param>
        /// <param name="headers">The response headers (use a case-insensitive dictionary).</param>
        public MonoApiException(
            HttpStatusCode statusCode,
            string? rawBody = null,
            IReadOnlyDictionary<string, string>? headers = null)
            : base(BuildMessage(statusCode, rawBody))
        {
            StatusCode = statusCode;
            RawBody = rawBody ?? string.Empty;
            Headers = headers ?? MonoHeaders.Empty;
            Json = MonoJson.TryParse(rawBody);

            if (Json is JObject body)
            {
                ApiMessage = ReadApiMessage(body);
                Status = body["status"] is JValue status ? MonoJson.AsString(status) : null;
                ResponseCode = MonoJson.AsString(MonoJson.ResponseCodeToken(body));
            }
        }

        internal const string Redacted = "[redacted]";
        private string? _message;

        /// <inheritdoc/>
        public override string Message => _message ?? base.Message;

        /// <summary>The HTTP status code.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>The <c>message</c> returned by Mono, or null when the body had none.</summary>
        public string? ApiMessage { get; private set; }

        /// <summary>The <c>status</c> string returned by Mono (usually <c>failed</c>), or null.</summary>
        public string? Status { get; }

        /// <summary>
        /// The <c>response_code</c> returned by Mono (or its camelCase spelling <c>responseCode</c>, which the
        /// Partners API returns as a number), as a string, or null. For Direct Debit this is the bank response
        /// code listed at https://docs.mono.co/docs/errors (e.g. <c>"51"</c> for insufficient funds).
        /// </summary>
        public string? ResponseCode { get; }

        /// <summary>The response body exactly as received (empty when there was none).</summary>
        public string RawBody { get; }

        /// <summary>The response body as JSON, or null when it was empty or not JSON.</summary>
        public JToken? Json { get; }

        /// <summary>The response headers (case-insensitive names).</summary>
        public IReadOnlyDictionary<string, string> Headers { get; }

        /// <summary>Replaces the secret key in <see cref="Message"/> and <see cref="ApiMessage"/> with "[redacted]".
        /// <see cref="RawBody"/> and <see cref="Json"/> keep the body exactly as received.</summary>
        internal MonoApiException RedactSecret(string secretKey)
        {
            if (string.IsNullOrEmpty(secretKey))
            {
                return this;
            }

            _message = base.Message.Replace(secretKey, Redacted);
            ApiMessage = ApiMessage?.Replace(secretKey, Redacted);
            return this;
        }

        /// <summary>Creates the most specific exception type for an HTTP status.</summary>
        internal static MonoApiException FromResponse(
            HttpStatusCode statusCode, string? rawBody, IReadOnlyDictionary<string, string>? headers)
        {
            var status = (int)statusCode;
            switch (status)
            {
                case 400:
                case 422:
                    return new MonoValidationException(statusCode, rawBody, headers);
                case 401:
                    return new MonoAuthenticationException(statusCode, rawBody, headers);
                case 402:
                    return new MonoRequestFailedException(statusCode, rawBody, headers);
                case 403:
                    return new MonoPermissionException(statusCode, rawBody, headers);
                case 404:
                    return new MonoNotFoundException(statusCode, rawBody, headers);
                case 409:
                    return new MonoConflictException(statusCode, rawBody, headers);
                case 429:
                    return new MonoRateLimitException(statusCode, rawBody, headers);
                default:
                    return status >= 500
                        ? new MonoServerException(statusCode, rawBody, headers)
                        : new MonoApiException(statusCode, rawBody, headers);
            }
        }

        /// <summary>
        /// "Mono API request failed with HTTP 404 (NotFound): {message}". Static because the base constructor
        /// needs the message before <see cref="Json"/> is set, so the body is parsed here as well.
        /// </summary>
        private static string BuildMessage(HttpStatusCode statusCode, string? rawBody)
        {
            var prefix = string.Format(
                CultureInfo.InvariantCulture, "Mono API request failed with HTTP {0} ({1})", (int)statusCode, statusCode);
            var apiMessage = MonoJson.TryParse(rawBody) is JObject body ? ReadApiMessage(body) : null;
            return string.IsNullOrWhiteSpace(apiMessage) ? prefix + "." : prefix + ": " + apiMessage;
        }

        /// <summary>The body's <c>message</c>, falling back to <c>error.message</c> or a scalar <c>error</c>.</summary>
        private static string? ReadApiMessage(JObject body)
        {
            var message = MonoJson.AsString(body["message"]);
            if (!string.IsNullOrWhiteSpace(message))
            {
                return message;
            }

            // Not documented by Mono, but common enough from gateways to be worth reading.
            var error = body["error"];
            if (error is JObject errorObject)
            {
                return MonoJson.AsString(errorObject["message"]);
            }

            return error is JValue ? MonoJson.AsString(error) : null;
        }
    }

    /// <summary>HTTP 400 or 422: the request was rejected, usually because a parameter is missing or invalid.</summary>
    public sealed class MonoValidationException : MonoApiException
    {
        /// <inheritdoc cref="MonoApiException(HttpStatusCode, string, IReadOnlyDictionary{string, string})"/>
        public MonoValidationException(HttpStatusCode statusCode, string? rawBody = null, IReadOnlyDictionary<string, string>? headers = null)
            : base(statusCode, rawBody, headers)
        {
        }
    }

    /// <summary>HTTP 401: no valid secret key was provided.</summary>
    public sealed class MonoAuthenticationException : MonoApiException
    {
        /// <inheritdoc cref="MonoApiException(HttpStatusCode, string, IReadOnlyDictionary{string, string})"/>
        public MonoAuthenticationException(HttpStatusCode statusCode, string? rawBody = null, IReadOnlyDictionary<string, string>? headers = null)
            : base(statusCode, rawBody, headers)
        {
        }
    }

    /// <summary>
    /// HTTP 402, documented by Mono as "Request Failed": the request was well-formed but could not be carried out.
    /// </summary>
    public sealed class MonoRequestFailedException : MonoApiException
    {
        /// <inheritdoc cref="MonoApiException(HttpStatusCode, string, IReadOnlyDictionary{string, string})"/>
        public MonoRequestFailedException(HttpStatusCode statusCode, string? rawBody = null, IReadOnlyDictionary<string, string>? headers = null)
            : base(statusCode, rawBody, headers)
        {
        }
    }

    /// <summary>HTTP 403: the secret key does not have permission to perform the request.</summary>
    public sealed class MonoPermissionException : MonoApiException
    {
        /// <inheritdoc cref="MonoApiException(HttpStatusCode, string, IReadOnlyDictionary{string, string})"/>
        public MonoPermissionException(HttpStatusCode statusCode, string? rawBody = null, IReadOnlyDictionary<string, string>? headers = null)
            : base(statusCode, rawBody, headers)
        {
        }
    }

    /// <summary>HTTP 404: the requested resource does not exist.</summary>
    public sealed class MonoNotFoundException : MonoApiException
    {
        /// <inheritdoc cref="MonoApiException(HttpStatusCode, string, IReadOnlyDictionary{string, string})"/>
        public MonoNotFoundException(HttpStatusCode statusCode, string? rawBody = null, IReadOnlyDictionary<string, string>? headers = null)
            : base(statusCode, rawBody, headers)
        {
        }
    }

    /// <summary>HTTP 409: the request conflicts with another request or with the current state of the resource.</summary>
    public sealed class MonoConflictException : MonoApiException
    {
        /// <inheritdoc cref="MonoApiException(HttpStatusCode, string, IReadOnlyDictionary{string, string})"/>
        public MonoConflictException(HttpStatusCode statusCode, string? rawBody = null, IReadOnlyDictionary<string, string>? headers = null)
            : base(statusCode, rawBody, headers)
        {
        }
    }

    /// <summary>HTTP 429: too many requests. The SDK does not retry; back off before calling again.</summary>
    public sealed class MonoRateLimitException : MonoApiException
    {
        /// <inheritdoc cref="MonoApiException(HttpStatusCode, string, IReadOnlyDictionary{string, string})"/>
        public MonoRateLimitException(HttpStatusCode statusCode, string? rawBody = null, IReadOnlyDictionary<string, string>? headers = null)
            : base(statusCode, rawBody, headers)
        {
        }

        /// <summary>The delay from the <c>Retry-After</c> header, when Mono sends one in seconds; otherwise null.</summary>
        public TimeSpan? RetryAfter =>
            Headers.TryGetValue("Retry-After", out var value)
            && int.TryParse(value.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
                ? TimeSpan.FromSeconds(seconds)
                : (TimeSpan?)null;
    }

    /// <summary>HTTP 5xx: something went wrong on Mono's side.</summary>
    public sealed class MonoServerException : MonoApiException
    {
        /// <inheritdoc cref="MonoApiException(HttpStatusCode, string, IReadOnlyDictionary{string, string})"/>
        public MonoServerException(HttpStatusCode statusCode, string? rawBody = null, IReadOnlyDictionary<string, string>? headers = null)
            : base(statusCode, rawBody, headers)
        {
        }
    }

    /// <summary>
    /// Mono answered with a success status but a body that is not valid JSON, so no response could be built.
    /// </summary>
    public sealed class MonoInvalidResponseException : MonoException
    {
        /// <summary>Creates the exception.</summary>
        public MonoInvalidResponseException(
            HttpStatusCode statusCode,
            string? rawBody,
            IReadOnlyDictionary<string, string>? headers = null,
            Exception? innerException = null)
            : base(
                string.Format(
                    CultureInfo.InvariantCulture,
                    "Mono returned HTTP {0} with a body that is not valid JSON.",
                    (int)statusCode),
                innerException)
        {
            StatusCode = statusCode;
            RawBody = rawBody ?? string.Empty;
            Headers = headers ?? MonoHeaders.Empty;
        }

        /// <summary>The HTTP status code.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>The response body exactly as received.</summary>
        public string RawBody { get; }

        /// <summary>The response headers (case-insensitive names).</summary>
        public IReadOnlyDictionary<string, string> Headers { get; }
    }
}
