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
            MonoPath.Required(request.Code, "code", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/accounts/auth").WithBody(request);
            return _transport.SendAsync<ExchangeTokenData>(httpRequest, options, cancellationToken);
        }

        // Account linking and reauthorisation share POST /v2/accounts/initiate; the request DTO carries the "scope".

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateAccountLinkingData>> InitiateAccountLinkingAsync(
            InitiateAccountLinkingRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Customer, "customer", nameof(request));
            MonoPath.Required(request.Scope, "scope", nameof(request));
            MonoPath.Required(request.RedirectUrl, "redirect_url", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/accounts/initiate").WithBody(request);
            return _transport.SendAsync<InitiateAccountLinkingData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AccountReauthorisationData>> AccountReauthorisationAsync(
            AccountReauthorisationRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Account, "account", nameof(request));
            MonoPath.Required(request.RedirectUrl, "redirect_url", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/accounts/initiate").WithBody(request);
            return _transport.SendAsync<AccountReauthorisationData>(httpRequest, options, cancellationToken);
        }
    }
}
