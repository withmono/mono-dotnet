using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Lookup;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Lookup
{
    /// <inheritdoc cref="ILookupBvnResource"/>
    public sealed class LookupBvnResource : ILookupBvnResource
    {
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
            var monoRequest = MonoRequest.Post("/v3/lookup/bvn/details")
                .WithHeader(SessionIdHeader, sessionId)
                .WithBody(request);
            return _transport.SendAsync<FetchBvnDetailsData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> FetchBvnAsync(
            FetchBvnRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v3/lookup/bvn").WithBody(request);
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateBvnLookupData>> InitiateBvnLookupAsync(
            InitiateBvnLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v3/lookup/bvn/initiate").WithBody(request);
            return _transport.SendAsync<InitiateBvnLookupData>(monoRequest, options, cancellationToken);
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
            var monoRequest = MonoRequest.Post("/v3/lookup/bvn/verify")
                .WithHeader(SessionIdHeader, sessionId)
                .WithBody(request);
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }
    }
}
