using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Connect statements: bank statements and PDF statement job polling.
    /// </summary>
    public interface IConnectStatementsResource
    {
        /// <summary>
        /// Statements: returns 1-12 months of the bank statement of the account, as JSON transactions or as a PDF job.
        /// <para><c>GET /v2/accounts/{id}/statement</c> - https://docs.mono.co/api/bank-data/bank-statement</para>
        /// <para>The JSON output fills <see cref="StatementsData.Transactions"/>; with <c>output=PDF</c> the response fills <see cref="StatementsData.Pdf"/>, whose id is polled with <see cref="PollPdfStatusAsync"/>.</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="query">The period (required), output and format.</param>
        /// <param name="options">
        /// Optional per-call settings. Set <see cref="RequestOptions.Realtime"/> to request a real-time sync
        /// (<c>x-realtime: true</c>); the result is reported by <see cref="MonoResponse.HasNewData"/>,
        /// <see cref="MonoResponse.JobId"/> and <see cref="MonoResponse.JobStatus"/>.
        /// </param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">query.Period is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<StatementsData>> StatementsAsync(
            string id,
            StatementsQuery query,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Poll PDF Status: returns the status of a PDF statement job.
        /// <para><c>GET /v2/accounts/{id}/statement/jobs/{jobId}</c> - https://docs.mono.co/api/bank-data/poll-pdf-status</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="jobId">The job id returned by the Statements operation with the PDF output.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<PollPdfStatusData>> PollPdfStatusAsync(
            string id,
            string jobId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
