using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Telco;

namespace Withmono.Sdk.Telco
{
    /// <inheritdoc cref="ITelcoResource"/>
    public sealed class TelcoResource : ITelcoResource
    {
        // Several Telco routes are the same as Connect routes (/v2/accounts/...) but stay separate methods
        // because the documented responses differ. Balances, Details, Identity and Token exchange are documented
        // without the usual {status, message, data} envelope, but the sandbox wraps them in it, so they are
        // requested with AsEnvelopeDetected(): an enveloped reply is unwrapped, any other body is the data.

        // Required header of OTP verification, carrying the session id returned by Login.
        private const string SessionIdHeader = "x-session-id";

        private readonly IMonoTransport _transport;

        internal TelcoResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<TelcoBalancesItem>>> TelcoBalancesAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Documented as a bare JSON array; the sandbox wraps the array in the envelope.
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/balances";
            var httpRequest = MonoRequest.Get(path).AsEnvelopeDetected();
            return _transport.SendAsync<IReadOnlyList<TelcoBalancesItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoDetailsData>> TelcoDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Documented as { "meta": {...}, "account": {...} } with no envelope; the sandbox wraps it in one.
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path).AsEnvelopeDetected();
            return _transport.SendAsync<TelcoDetailsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoIdentityData>> TelcoIdentityAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Documented as a bare identity object; the sandbox wraps it in the envelope.
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/identity";
            var httpRequest = MonoRequest.Get(path).AsEnvelopeDetected();
            return _transport.SendAsync<TelcoIdentityData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoLoginData>> TelcoLoginAsync(
            TelcoLoginRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Phone, "phone", nameof(request));
            MonoPath.Required(request.Provider, "provider", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/telecom/auth").WithBody(request);
            return _transport.SendAsync<TelcoLoginData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoOtpVerificationData>> TelcoOtpVerificationAsync(
            string sessionId,
            TelcoOtpVerificationRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNullOrEmpty(sessionId, nameof(sessionId));
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Otp, "otp", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/telecom/verify")
                .WithHeader(SessionIdHeader, sessionId)
                .WithBody(request);
            return _transport.SendAsync<TelcoOtpVerificationData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoTokenExchangeData>> TelcoTokenExchangeAsync(
            TelcoTokenExchangeRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Documented as a bare { "id": "..." } object; the sandbox wraps it in the envelope.
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Code, "code", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/accounts/auth").WithBody(request).AsEnvelopeDetected();
            return _transport.SendAsync<TelcoTokenExchangeData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<TelcoTransactionsItem>>> TelcoTransactionsAsync(
            string id,
            TelcoTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Documented as { "paging": {...}, "data": [...] }: no status or message, but data and paging sit
            // where the standard envelope has them, so this one is read as enveloped.
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/transactions";
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("start", query?.Start)
                .WithQuery("end", query?.End)
                .WithQuery("narration", query?.Narration)
                .WithQuery("type", query?.Type)
                .WithQuery("paginate", query?.Paginate)
                .WithQuery("limit", query?.Limit)
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<TelcoTransactionsItem>>(httpRequest, options, cancellationToken);
        }
    }
}
