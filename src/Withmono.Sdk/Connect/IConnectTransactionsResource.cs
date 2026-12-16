using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Connect transactions: transactions, credits and debits of a linked account.
    /// </summary>
    public interface IConnectTransactionsResource
    {
        /// <summary>
        /// Credits: returns all the inflows into an account, grouped by month.
        /// <para><c>GET /v2/accounts/{id}/credits</c> - https://docs.mono.co/api/bank-data/credits</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<CreditsData>> CreditsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Debits: returns all the outflows from an account, grouped by month.
        /// <para><c>GET /v2/accounts/{id}/debits</c> - https://docs.mono.co/api/bank-data/debits</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<DebitsData>> DebitsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Transactions: returns the known transactions on the account, most recent first. Paging details are in <see cref="MonoResponse.Pagination"/>.
        /// <para><c>GET /v2/accounts/{id}/transactions</c> - https://docs.mono.co/api/bank-data/transactions</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="query">Optional filters and paging settings.</param>
        /// <param name="options">
        /// Optional per-call settings. Set <see cref="RequestOptions.Realtime"/> to request a real-time sync
        /// (<c>x-realtime: true</c>); the result is reported by <see cref="MonoResponse.HasNewData"/>,
        /// <see cref="MonoResponse.JobId"/> and <see cref="MonoResponse.JobStatus"/>.
        /// </param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException"><see cref="TransactionsQuery.Start"/> is set without <see cref="TransactionsQuery.End"/>.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<TransactionsItem>>> TransactionsAsync(
            string id,
            TransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
