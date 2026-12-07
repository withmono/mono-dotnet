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
            // Documented as a bare JSON array.
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/balances").AsUnenveloped();
            return _transport.SendAsync<IReadOnlyList<TelcoBalancesItem>>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoDetailsData>> TelcoDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Documented as { "meta": {...}, "account": {...} } with no envelope.
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}").AsUnenveloped();
            return _transport.SendAsync<TelcoDetailsData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoIdentityData>> TelcoIdentityAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Documented as a bare identity object.
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/identity").AsUnenveloped();
            return _transport.SendAsync<TelcoIdentityData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoLoginData>> TelcoLoginAsync(
            TelcoLoginRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v2/telecom/auth").WithBody(request);
            return _transport.SendAsync<TelcoLoginData>(monoRequest, options, cancellationToken);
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
            var monoRequest = MonoRequest.Post("/v2/telecom/verify")
                .WithHeader("x-session-id", sessionId)
                .WithBody(request);
            return _transport.SendAsync<TelcoOtpVerificationData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TelcoTokenExchangeData>> TelcoTokenExchangeAsync(
            TelcoTokenExchangeRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));

            // Documented as a bare { "id": "..." } object.
            var monoRequest = MonoRequest.Post("/v2/accounts/auth").WithBody(request).AsUnenveloped();
            return _transport.SendAsync<TelcoTokenExchangeData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<TelcoTransactionsItem>>> TelcoTransactionsAsync(
            string id,
            TelcoTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Documented as { "paging": {...}, "data": [...] }: no status or message, but data and paging sit
            // where the standard envelope has them, so the envelope reader is used.
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/transactions")
                .WithQuery("start", query?.Start)
                .WithQuery("end", query?.End)
                .WithQuery("narration", query?.Narration)
                .WithQuery("type", query?.Type)
                .WithQuery("paginate", query?.Paginate)
                .WithQuery("limit", query?.Limit)
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<TelcoTransactionsItem>>(monoRequest, options, cancellationToken);
        }
    }
}
