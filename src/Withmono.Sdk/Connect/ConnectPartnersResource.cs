using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectPartnersResource"/>
    public sealed class ConnectPartnersResource : IConnectPartnersResource
    {
        // Required header of the operations that continue an existing connect session. RequestOptions.SessionId
        // and RequestOptions.Headers can still override the value set here.
        private const string SessionIdHeader = "x-session-id";

        private readonly IMonoTransport _transport;

        internal ConnectPartnersResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CommitSessionData>> CommitSessionAsync(
            string sessionId,
            CommitSessionRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNullOrEmpty(sessionId, nameof(sessionId));
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.AccountNumber, "accountNumber", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/connect/commit")
                .WithHeader(SessionIdHeader, sessionId)
                .WithBody(request);
            return _transport.SendAsync<CommitSessionData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateAccountLinkingSessionData>> CreateAccountLinkingSessionAsync(
            CreateAccountLinkingSessionRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Customer, "customer", nameof(request));
            MonoPath.Required(request.Scope, "scope", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/connect/session").WithBody(request);
            return _transport.SendAsync<CreateAccountLinkingSessionData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<LoginData>> LoginAsync(
            string sessionId,
            LoginRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNullOrEmpty(sessionId, nameof(sessionId));
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Username, "username", nameof(request));
            MonoPath.Required(request.Password, "password", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/connect/login")
                .WithHeader(SessionIdHeader, sessionId)
                .WithBody(request);
            return _transport.SendAsync<LoginData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ReauthLoginData>> ReauthLoginAsync(
            string sessionId,
            ReauthLoginRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNullOrEmpty(sessionId, nameof(sessionId));
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Username, "username", nameof(request));
            MonoPath.Required(request.Password, "password", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/connect/reauth/login")
                .WithHeader(SessionIdHeader, sessionId)
                .WithBody(request);
            return _transport.SendAsync<ReauthLoginData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ReauthSessionData>> ReauthSessionAsync(
            ReauthSessionRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Account, "account", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/connect/reauth/session").WithBody(request);
            return _transport.SendAsync<ReauthSessionData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveSandboxCredentialsData>> RetrieveSandboxCredentialsAsync(
            string sessionId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNullOrEmpty(sessionId, nameof(sessionId));
            var httpRequest = MonoRequest.Get("/v2/connect/sandbox")
                .WithHeader(SessionIdHeader, sessionId);
            return _transport.SendAsync<RetrieveSandboxCredentialsData>(httpRequest, options, cancellationToken);
        }
    }
}
