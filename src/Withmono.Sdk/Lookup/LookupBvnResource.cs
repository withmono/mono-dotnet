using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Lookup;

namespace Withmono.Sdk.Lookup
{
    /// <inheritdoc cref="ILookupBvnResource"/>
    public sealed class LookupBvnResource : ILookupBvnResource
    {
        // Required header carrying the session id from Initiate BVN Lookup. RequestOptions.SessionId and
        // RequestOptions.Headers can still override the value set here.
        private const string SessionIdHeader = "x-session-id";

        private readonly IMonoTransport _transport;

        internal LookupBvnResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchBvnDetailsData>> FetchBvnDetailsAsync(
            string sessionId,
            FetchBvnDetailsRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNullOrEmpty(sessionId, nameof(sessionId));
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Otp, "otp", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/bvn/details")
                .WithHeader(SessionIdHeader, sessionId)
                .WithBody(request);
            return _transport.SendAsync<FetchBvnDetailsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> FetchBvnAsync(
            FetchBvnRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Undocumented route: no session header is added here (callers can set RequestOptions.SessionId).
            MonoPath.NotNull(request, nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/bvn");

            // Python: payload = dict(body); payload["bvn"] = bvn when given; an empty payload sends no body.
            var body = new JObject();
            foreach (var extra in request.AdditionalProperties)
            {
                body[extra.Key] = extra.Value ?? JValue.CreateNull();
            }

            if (request.Bvn != null)
            {
                body["bvn"] = request.Bvn;
            }

            if (body.Count > 0)
            {
                httpRequest.WithBody(body);
            }

            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateBvnLookupData>> InitiateBvnLookupAsync(
            InitiateBvnLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Bvn, "bvn", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/bvn/initiate").WithBody(request);
            return _transport.SendAsync<InitiateBvnLookupData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> VerifyBvnOtpAsync(
            string sessionId,
            VerifyBvnOtpRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNullOrEmpty(sessionId, nameof(sessionId));
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Method, "method", nameof(request));

            // A4 (Python verify_bvn_otp): the phone methods need phone_number. An AdditionalProperties entry counts.
            if ((request.Method == "phone" || request.Method == "phone_1" || request.Method == "alternate_phone")
                && request.PhoneNumber == null
                && !request.AdditionalProperties.ContainsKey("phone_number"))
            {
                throw new ArgumentException(
                    $"verify_bvn_otp is missing phone_number (required when method is \"{request.Method}\")",
                    nameof(request));
            }

            var httpRequest = MonoRequest.Post("/v3/lookup/bvn/verify")
                .WithHeader(SessionIdHeader, sessionId)
                .WithBody(request);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }
    }
}
