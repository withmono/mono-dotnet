using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Connect accounts: details, balance, identity, income, creditworthiness and unlinking.
    /// </summary>
    public interface IConnectAccountsResource
    {
        /// <summary>
        /// Account Balance: returns the balance of a linked account.
        /// <para><c>GET /v2/accounts/{id}/balance</c> - https://docs.mono.co/api/bank-data/accounts/account-balance</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">
        /// Optional per-call settings. Set <see cref="RequestOptions.Realtime"/> to request a real-time sync
        /// (<c>x-realtime: true</c>); the result is reported by <see cref="MonoResponse.HasNewData"/>,
        /// <see cref="MonoResponse.JobId"/> and <see cref="MonoResponse.JobStatus"/>.
        /// </param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<AccountBalanceData>> AccountBalanceAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Credit Worthiness: starts a creditworthiness assessment of the account holder for a loan.
        /// <para><c>POST /v2/accounts/{id}/creditworthiness</c> - https://docs.mono.co/api/bank-data/accounts/credit-worthiness</para>
        /// <para>The response carries no data: the result is delivered to your webhook as a <c>mono.events.account_credit_worthiness</c> event.</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange or account linkage.</param>
        /// <param name="request">The loan to assess.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field (bvn, principal, interest_rate, term, run_credit_check) is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> CreditWorthinessAsync(
            string id,
            CreditWorthinessRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Account Details: returns the account details held by the financial institution, with the data status.
        /// <para><c>GET /v2/accounts/{id}</c> - https://docs.mono.co/api/bank-data/accounts/details</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">
        /// Optional per-call settings. Set <see cref="RequestOptions.Realtime"/> to request a real-time sync
        /// (<c>x-realtime: true</c>); the result is reported by <see cref="MonoResponse.HasNewData"/>,
        /// <see cref="MonoResponse.JobId"/> and <see cref="MonoResponse.JobStatus"/>.
        /// </param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<AccountDetailsData>> AccountDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Customer Accounts: returns all accounts linked to your business. Paging details are in <see cref="MonoResponse.Pagination"/>.
        /// <para><c>GET /v2/accounts</c> - https://docs.mono.co/api/bank-data/accounts/get-accounts</para>
        /// </summary>
        /// <param name="query">Optional paging settings.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<GetCustomerAccountsItem>>> GetCustomerAccountsAsync(
            GetCustomerAccountsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Account Identity: returns the identity information of the account holder.
        /// <para><c>GET /v2/accounts/{id}/identity</c> - https://docs.mono.co/api/bank-data/accounts/identity</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<AccountIdentityData>> AccountIdentityAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Income: starts an income analysis of the account.
        /// <para><c>GET /v2/accounts/{id}/income</c> - https://docs.mono.co/api/bank-data/accounts/income</para>
        /// <para>The response carries no data: the result is delivered to your webhook as a <c>mono.events.account_income</c> event and is returned by <see cref="IncomeRecordsAsync"/>.</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="query">Optional period to consider.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> IncomeAsync(
            string id,
            IncomeQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Income Records: returns the income record of an account. <c>data</c> is a single object (as Mono's sandbox
        /// returns it), not the list the API reference shows. Paging details, when returned, are in <see cref="MonoResponse.Pagination"/>.
        /// <para><c>GET /v2/accounts/{id}/income-records</c> - https://docs.mono.co/api/bank-data/accounts/income-records</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange or webhook.</param>
        /// <param name="query">Optional page number.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IncomeRecordsData>> IncomeRecordsAsync(
            string id,
            IncomeRecordsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Unlink: unlinks a customer's financial account. The response carries no data.
        /// <para><c>POST /v2/accounts/{id}/unlink</c> - https://docs.mono.co/api/bank-data/accounts/unlink</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> UnlinkAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
