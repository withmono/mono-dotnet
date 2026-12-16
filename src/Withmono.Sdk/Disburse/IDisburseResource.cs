using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Disburse;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Disburse
{
    /// <summary>
    /// Disburse: source accounts, disbursement batches and distributions.
    /// </summary>
    /// <remarks>
    /// Amounts are sent and returned exactly as given; the SDK never converts between major and minor units and
    /// never retries a Disburse call.
    /// </remarks>
    public interface IDisburseResource
    {
        /// <summary>
        /// Create Source Account: creates a source account to be used for disbursements.
        /// <para><c>POST /v3/payments/disburse/source-accounts</c> - https://docs.mono.co/api/disburse/create-source-account</para>
        /// </summary>
        /// <param name="request">The app id, the account number and bank code to link, and the email of a dashboard member.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<CreateSourceAccountData>> CreateSourceAccountAsync(
            CreateSourceAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch All Source Accounts: retrieves a paginated list of all source accounts.
        /// <para><c>GET /v3/payments/disburse/source-accounts</c> - https://docs.mono.co/api/disburse/fetch-all-source-accounts</para>
        /// </summary>
        /// <remarks>The docs list no query parameters. The response's paging details are in the <c>pagination</c> object of the data, which is also exposed as <see cref="MonoResponse.Pagination"/>.</remarks>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<FetchAllSourceAccountsData>> FetchAllSourceAccountsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch Source Account: retrieves a specific source account by its id.
        /// <para><c>GET /v3/payments/disburse/source-accounts/{account_id}</c> - https://docs.mono.co/api/disburse/fetch-source-account</para>
        /// </summary>
        /// <param name="accountId">The unique identifier for the source account (<c>account_id</c>).</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<FetchSourceAccountData>> FetchSourceAccountAsync(
            string accountId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Source Account: enables or disables a source account.
        /// <para><c>PUT /v3/payments/disburse/source-accounts/{account_id}/status</c> - https://docs.mono.co/api/disburse/update-source-account</para>
        /// </summary>
        /// <param name="accountId">The unique identifier for the source account (<c>account_id</c>).</param>
        /// <param name="request">The action to perform: <c>enable</c> or <c>disable</c>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<UpdateSourceAccountData>> UpdateSourceAccountAsync(
            string accountId,
            UpdateSourceAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Instant Disbursement: initiates immediate payouts to one or more recipients.
        /// <para><c>POST /v3/payments/disburse/disbursements</c> - https://docs.mono.co/api/disburse/create-instant-disbursement</para>
        /// </summary>
        /// <remarks>This operation moves money: the SDK sends exactly one request and never retries it.</remarks>
        /// <param name="request">The disbursement and its distributions. <see cref="CreateInstantDisbursementRequest.Type"/> is already <c>instant</c>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<CreateInstantDisbursementData>> CreateInstantDisbursementAsync(
            CreateInstantDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Scheduled Disbursement: sets up payouts that will be executed at a later time.
        /// <para><c>POST /v3/payments/disburse/disbursements</c> - https://docs.mono.co/api/disburse/create-scheduled-disbursement</para>
        /// </summary>
        /// <remarks>
        /// This operation moves money: the SDK sends exactly one request and never retries it. The docs give no field
        /// for a run date; start the payout with <c>TransitionDisbursementAsync</c> and <c>Action = "trigger"</c>.
        /// <c>Distribution</c> can be left out and added later with <c>AddDistributionsToBatchAsync</c>.
        /// </remarks>
        /// <param name="request">The disbursement and its distributions. <see cref="CreateScheduledDisbursementRequest.Type"/> is already <c>scheduled</c>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<CreateScheduledDisbursementData>> CreateScheduledDisbursementAsync(
            CreateScheduledDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch All Disbursements: retrieves a paginated list of all disbursement batches.
        /// <para><c>GET /v3/payments/disburse/disbursements</c> - https://docs.mono.co/api/disburse/fetch-all-disbursements</para>
        /// </summary>
        /// <remarks>The docs list no query parameters. The response's paging details are in the <c>pagination</c> object of the data, which is also exposed as <see cref="MonoResponse.Pagination"/>.</remarks>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<FetchAllDisbursementsData>> FetchAllDisbursementsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch a Disbursement: retrieves a specific disbursement batch by its id.
        /// <para><c>GET /v3/payments/disburse/disbursements/{batch_id}</c> - https://docs.mono.co/api/disburse/fetch-a-disbursement</para>
        /// </summary>
        /// <param name="batchId">The unique identifier for the disbursement batch (<c>batch_id</c>).</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<FetchADisbursementData>> FetchADisbursementAsync(
            string batchId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Transition Disbursement: changes the state of a scheduled disbursement, to <c>trigger</c> its execution or <c>cancel</c> it.
        /// <para><c>POST /v3/payments/disburse/disbursements/{batch_id}/transition</c> - https://docs.mono.co/api/disburse/transition-disbursement</para>
        /// </summary>
        /// <remarks>This operation moves money: the SDK sends exactly one request and never retries it.</remarks>
        /// <param name="batchId">The unique identifier for the disbursement batch (<c>batch_id</c>).</param>
        /// <param name="request">The action to perform: <c>trigger</c> or <c>cancel</c>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<TransitionDisbursementData>> TransitionDisbursementAsync(
            string batchId,
            TransitionDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Add Distributions to Batch: adds distributions to an existing batch.
        /// <para><c>POST /v3/payments/disburse/disbursements/{batch_id}/distributions</c> - https://docs.mono.co/api/disburse/add-distributions-to-batch</para>
        /// </summary>
        /// <remarks>This operation moves money: the SDK sends exactly one request and never retries it.</remarks>
        /// <param name="batchId">The unique identifier for the disbursement batch (<c>batch_id</c>).</param>
        /// <param name="request">The distributions to add to the batch.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<AddDistributionsToBatchData>> AddDistributionsToBatchAsync(
            string batchId,
            AddDistributionsToBatchRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch All Distributions in Batch: lists the individual distributions within a batch.
        /// <para><c>GET /v3/payments/disburse/disbursements/{batch_id}/distributions</c> - https://docs.mono.co/api/disburse/fetch-all-distributions-in-batch</para>
        /// </summary>
        /// <remarks>The docs list no query parameters. The response's paging details are in the <c>pagination</c> object of the data, which is also exposed as <see cref="MonoResponse.Pagination"/>.</remarks>
        /// <param name="batchId">The unique identifier for the disbursement batch (<c>batch_id</c>).</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<FetchAllDistributionsInBatchData>> FetchAllDistributionsInBatchAsync(
            string batchId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch a Single Distribution: retrieves the details of a single distribution within a batch.
        /// <para><c>GET /v3/payments/disburse/disbursements/{batch_id}/distributions/{distribution_id}</c> - https://docs.mono.co/api/disburse/fetch-a-single-distribution</para>
        /// </summary>
        /// <param name="batchId">The unique identifier for the disbursement batch (<c>batch_id</c>).</param>
        /// <param name="distributionId">The unique identifier for the distribution within the batch (<c>distribution_id</c>).</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<FetchASingleDistributionData>> FetchASingleDistributionAsync(
            string batchId,
            string distributionId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Update Distribution In Batch: updates details of an individual distribution within a batch.
        /// <para><c>PATCH /v3/payments/disburse/disbursements/{batch_id}/distributions/{distribution_id}</c> - https://docs.mono.co/api/disburse/update-distribution-in-batch</para>
        /// </summary>
        /// <remarks>This operation moves money: the SDK sends exactly one request and never retries it.</remarks>
        /// <param name="batchId">The unique identifier for the disbursement batch (<c>batch_id</c>).</param>
        /// <param name="distributionId">The unique identifier for the distribution within the batch (<c>distribution_id</c>).</param>
        /// <param name="request">The distribution with its updated details.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<UpdateDistributionInBatchData>> UpdateDistributionInBatchAsync(
            string batchId,
            string distributionId,
            UpdateDistributionInBatchRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete Distribution in Batch: deletes a specific distribution within a batch. The documented response has a null <c>data</c>.
        /// <para><c>DELETE /v3/payments/disburse/disbursements/{batch_id}/distributions/{distribution_id}</c> - https://docs.mono.co/api/disburse/delete-distribution-in-batch</para>
        /// </summary>
        /// <param name="batchId">The unique identifier for the disbursement batch (<c>batch_id</c>).</param>
        /// <param name="distributionId">The unique identifier for the distribution within the batch (<c>distribution_id</c>).</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> DeleteDistributionInBatchAsync(
            string batchId,
            string distributionId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
