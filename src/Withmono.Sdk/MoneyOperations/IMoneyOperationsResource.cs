using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.MoneyOperations;

namespace Withmono.Sdk.MoneyOperations
{
    /// <summary>
    /// Money operations: sub-accounts, payouts and refunds.
    /// </summary>
    public interface IMoneyOperationsResource
    {
        /// <summary>
        /// Create a Sub-Account: creates a sub-account for split payments. The new sub-account's id is what goes in the
        /// <c>split</c> object of a payment or debit.
        /// <para><c>POST /v2/payments/payout/sub-account</c> - https://docs.mono.co/api/money-operations/create-a-subaccount</para>
        /// </summary>
        /// <param name="request">The bank and account number of the sub-account.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <remarks>The SDK sends this request exactly once and never retries it.</remarks>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<CreateASubaccountData>> CreateASubaccountAsync(
            CreateASubaccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch all Sub-Accounts: returns all sub-accounts created for split payments.
        /// <para><c>GET /v2/payments/payout/sub-accounts</c> - https://docs.mono.co/api/money-operations/fetch-subaccounts</para>
        /// </summary>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>
        /// The sub-accounts. Mono returns paging for this operation under <c>meta.paging</c>; it is exposed as
        /// <see cref="MonoResponse.Pagination"/>.
        /// </returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<FetchAllSubaccountsItem>>> FetchAllSubaccountsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Payouts: returns payout details filtered by status.
        /// <para><c>GET /v2/payments/payouts</c> - https://docs.mono.co/api/money-operations/payout</para>
        /// </summary>
        /// <param name="query">The status filter, e.g. <c>settled</c>. Required: the SDK throws <see cref="ArgumentException"/> when it is null.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>
        /// The payouts. Mono returns paging for this operation under <c>meta.paging</c>; it is exposed as
        /// <see cref="MonoResponse.Pagination"/>.
        /// </returns>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<PayoutsData>> PayoutsAsync(
            PayoutsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Payout Transactions: returns the payments that make up a payout.
        /// <para><c>GET /v2/payments/payout/{payout}/transactions</c> - https://docs.mono.co/api/money-operations/payout-transactions</para>
        /// </summary>
        /// <param name="payout">The payout id.</param>
        /// <param name="query">The payout's account, from the payout's <c>business_account</c>. Required: the SDK throws <see cref="ArgumentException"/> when it is null.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>
        /// The payments. Mono returns paging for this operation under <c>meta.paging</c>; it is exposed as
        /// <see cref="MonoResponse.Pagination"/>.
        /// </returns>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<PayoutTransactionsData>> PayoutTransactionsAsync(
            string payout,
            PayoutTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Refund: initiates a refund of a payment to the customer, from the pending payout (default) or the wallet.
        /// <para><c>POST /v2/payments/refund</c> - https://docs.mono.co/api/money-operations/refund</para>
        /// </summary>
        /// <param name="request">The reference of the payment to refund and the refund source.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <remarks>
        /// This moves money. The SDK sends the request exactly once and never retries it; after a timeout or network
        /// failure, check the payment before calling again.
        /// </remarks>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> when the payment has already been refunded.</exception>
        Task<MonoResponse<RefundData>> RefundAsync(
            RefundRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
