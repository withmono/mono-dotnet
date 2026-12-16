using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Connect enrichment: transaction categorisation, transaction metadata and statement insights.
    /// </summary>
    /// <remarks>
    /// Enrichment runs as a background job: the operations that start one return a
    /// <see cref="ConnectEnrichmentJobData"/> with the job id, Mono sends a webhook when the job is done, and the
    /// result is read with <see cref="EnrichmentRecordsAsync"/> (or the transactions endpoint for account jobs).
    /// </remarks>
    public interface IConnectEnrichmentResource
    {
        /// <summary>
        /// Enrichment Records: returns the data enrichment records of a particular job. <c>data</c> is the job
        /// (<c>jobId</c>, <c>jobStatus</c>) with its enriched transactions in <c>jobData</c>, as Mono's sandbox returns it
        /// (the API reference shows a list of records instead).
        /// <para><c>GET /v2/enrichments/record/{jobId}</c> - https://docs.mono.co/api/bank-data/enrichment/enrichment-records</para>
        /// </summary>
        /// <param name="jobId">The job id returned by the operation that started the enrichment job.</param>
        /// <param name="query">Optional page number.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<EnrichmentRecordsData>> EnrichmentRecordsAsync(
            string jobId,
            EnrichmentRecordsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Job Tracker: returns the current or final status of a job started by a data enrichment operation.
        /// <para><c>GET /v2/accounts/jobs/{id}</c> - https://docs.mono.co/api/bank-data/enrichment/job-tracker</para>
        /// </summary>
        /// <param name="id">The job id returned from any data enrichment endpoint.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JobTrackerData>> JobTrackerAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Statement Insights: starts analysing all transactions linked to the account and producing insights.
        /// The envelope <c>status</c> is <c>processing</c>; read the result with
        /// <see cref="EnrichmentRecordsAsync"/> once the <c>mono.events.statement_insights</c> webhook arrives.
        /// <para><c>GET /v2/accounts/{id}/statement/insights</c> - https://docs.mono.co/api/bank-data/enrichment/statement-insights</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange or webhook.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoAuthenticationException"/> when the app has no webhook.</exception>
        Task<MonoResponse<ConnectEnrichmentJobData>> StatementInsightsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Transaction Categorisation: starts updating all transactions linked to the account with their
        /// categories. The envelope <c>status</c> is <c>processing</c>; a
        /// <c>mono.events.transaction_categorisation</c> webhook is sent when it is done.
        /// <para><c>POST /v2/accounts/{id}/transactions/categorise</c> - https://docs.mono.co/api/bank-data/enrichment/transaction-categorisation</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange or webhook.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoAuthenticationException"/> when the app has no webhook.</exception>
        Task<MonoResponse<ConnectEnrichmentJobData>> TransactionCategorisationAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Transaction Categorisation (Upload): uploads a CSV file of transactions with the columns
        /// <c>type</c> (credit or debit) and <c>narration</c> to be categorised. The envelope <c>status</c> is
        /// <c>processing</c>; the results are available for one hour through <see cref="EnrichmentRecordsAsync"/>
        /// (when the job finishes at once, as on Mono's sandbox, they can also be in <see cref="ConnectEnrichmentJobData.JobData"/>).
        /// <para><c>POST /v2/enrichments/transaction-categorisation</c> - https://docs.mono.co/api/bank-data/enrichment/transaction-categorisation-upload</para>
        /// </summary>
        /// <param name="transactions">
        /// The CSV file, sent as the multipart part <c>transactions</c>. The API reference does not name the part;
        /// <c>transactions</c> comes from Mono's enrichment guide and was accepted by the sandbox.
        /// </param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> for "No file uploaded".</exception>
        Task<MonoResponse<ConnectEnrichmentJobData>> TransactionCategorisationUploadAsync(
            MonoFile transactions,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Transaction Metadata: starts updating all transactions linked to the account with their metadata.
        /// The envelope <c>status</c> is <c>processing</c>; a <c>mono.events.transaction_metadata</c> webhook is
        /// sent when it is done.
        /// <para><c>POST /v2/accounts/{id}/transactions/metadata</c> - https://docs.mono.co/api/bank-data/enrichment/transaction-metadata</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange or webhook.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoAuthenticationException"/> when the app has no webhook.</exception>
        Task<MonoResponse<ConnectEnrichmentJobData>> TransactionMetadataAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Transaction Metadata (Upload): uploads a CSV file of transactions with the columns <c>type</c>
        /// (credit or debit) and <c>narration</c> to be enriched with metadata. The envelope <c>status</c> is
        /// <c>processing</c>; the results are available for one hour through <see cref="EnrichmentRecordsAsync"/>
        /// (when the job finishes at once, as on Mono's sandbox, they can also be in <see cref="ConnectEnrichmentJobData.JobData"/>).
        /// <para><c>POST /v2/enrichments/transaction-metadata</c> - https://docs.mono.co/api/bank-data/enrichment/transaction-metadata-upload</para>
        /// </summary>
        /// <param name="transactions">
        /// The CSV file, sent as the multipart part <c>transactions</c>. The API reference does not name the part;
        /// <c>transactions</c> comes from Mono's enrichment guide and was accepted by the sandbox.
        /// </param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> for "No file uploaded".</exception>
        Task<MonoResponse<ConnectEnrichmentJobData>> TransactionMetadataUploadAsync(
            MonoFile transactions,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
