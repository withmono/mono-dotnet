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
            MonoPath.Required(request.NipCode, "nip_code", nameof(request));
            MonoPath.Required(request.AccountNumber, "account_number", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/payments/payout/sub-account").WithBody(request);
            return _transport.SendAsync<CreateASubaccountData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<FetchAllSubaccountsItem>>> FetchAllSubaccountsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Note the plural "sub-accounts" here; Create a Sub-Account uses the singular.
            var httpRequest = MonoRequest.Get("/v2/payments/payout/sub-accounts");
            return _transport.SendAsync<IReadOnlyList<FetchAllSubaccountsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<PayoutsData>> PayoutsAsync(
            PayoutsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.Required(query?.Status, "status", nameof(query));
            var httpRequest = MonoRequest.Get("/v2/payments/payouts")
                .WithQuery("status", query?.Status);
            return _transport.SendAsync<PayoutsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<PayoutTransactionsData>> PayoutTransactionsAsync(
            string payout,
            PayoutTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/payments/payout/{MonoPath.Segment(payout, nameof(payout))}/transactions";
            MonoPath.Required(query?.Account, "account", nameof(query));
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("account", query?.Account);
            return _transport.SendAsync<PayoutTransactionsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RefundData>> RefundAsync(
            RefundRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/payments/refund").WithBody(request);
            return _transport.SendAsync<RefundData>(httpRequest, options, cancellationToken);
        }
    }
}
