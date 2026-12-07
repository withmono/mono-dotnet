using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectAuthResource"/>
    public sealed class ConnectAuthResource : IConnectAuthResource
    {
        private readonly IMonoTransport _transport;

        internal ConnectAuthResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ExchangeTokenData>> ExchangeTokenAsync(
            ExchangeTokenRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v2/accounts/auth").WithBody(request);
            return _transport.SendAsync<ExchangeTokenData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateAccountLinkingData>> InitiateAccountLinkingAsync(
            InitiateAccountLinkingRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v2/accounts/initiate").WithBody(request);
            return _transport.SendAsync<InitiateAccountLinkingData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AccountReauthorisationData>> AccountReauthorisationAsync(
            AccountReauthorisationRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v2/accounts/initiate").WithBody(request);
            return _transport.SendAsync<AccountReauthorisationData>(monoRequest, options, cancellationToken);
        }
    }
}
