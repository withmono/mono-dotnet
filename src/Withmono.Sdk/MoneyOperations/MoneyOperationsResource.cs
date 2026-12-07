using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.MoneyOperations;

namespace Withmono.Sdk.MoneyOperations
{
    /// <inheritdoc cref="IMoneyOperationsResource"/>
    public sealed class MoneyOperationsResource : IMoneyOperationsResource
    {
        private readonly IMonoTransport _transport;

        internal MoneyOperationsResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateASubaccountData>> CreateASubaccountAsync(
            CreateASubaccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v2/payments/payout/sub-account").WithBody(request);
            return _transport.SendAsync<CreateASubaccountData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<FetchAllSubaccountsItem>>> FetchAllSubaccountsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/v2/payments/payout/sub-accounts");
            return _transport.SendAsync<IReadOnlyList<FetchAllSubaccountsItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<PayoutsData>> PayoutsAsync(
            PayoutsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/v2/payments/payouts").WithQuery("status", query?.Status);
            return _transport.SendAsync<PayoutsData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<PayoutTransactionsData>> PayoutTransactionsAsync(
            string payout,
            PayoutTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v2/payments/payout/{MonoPath.Segment(payout, nameof(payout))}/transactions")
                .WithQuery("account", query?.Account);
            return _transport.SendAsync<PayoutTransactionsData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RefundData>> RefundAsync(
            RefundRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v2/payments/refund").WithBody(request);
            return _transport.SendAsync<RefundData>(monoRequest, options, cancellationToken);
        }
    }
}
