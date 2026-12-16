using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Lookup;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Lookup
{
    /// <summary>
    /// Watchlist screening: submit screenings, read results, reports and audit logs, and manage monitoring.
    /// </summary>
    public interface ILookupWatchlistResource
    {
        /// <summary>
        /// Batch Screening: submits multiple watchlist screening requests in a single API call. The response data
        /// is the list of created screening ids.
        /// <para><c>POST /v3/lookup/watchlist/batch</c> - https://docs.mono.co/api/watchlist/batch-screening</para>
        /// </summary>
        /// <param name="request">The screenings to submit.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        /// <exception cref="System.ArgumentException"><c>entries</c> is null.</exception>
        Task<MonoResponse<IReadOnlyList<string>>> BatchScreeningAsync(
            BatchScreeningRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Audit Log: retrieves the screening lifecycle events and audit activity of a watchlist screening.
        /// <para><c>GET /v3/lookup/watchlist/{id}/audit-log</c> - https://docs.mono.co/api/watchlist/get-audit-log</para>
        /// </summary>
        /// <param name="id">The screening id returned when the screening was created.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<GetAuditLogData>> GetAuditLogAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Screening Report: generates or downloads the report of a completed watchlist screening.
        /// <para><c>GET /v3/lookup/watchlist/{id}/report</c> - https://docs.mono.co/api/watchlist/get-screening-report</para>
        /// <para>
        /// The documented success response is the PDF file itself, not JSON, so the result is a
        /// <see cref="MonoFileResponse"/> holding the exact bytes; save them with
        /// <see cref="MonoFileResponse.WriteToAsync"/>. The docs show no other success body; should Mono answer
        /// a 2xx with something else, it is returned as-is and <see cref="MonoFileResponse.ContentType"/> says
        /// what it is. Error responses are JSON and throw the usual <see cref="MonoApiException"/> types.
        /// </para>
        /// </summary>
        /// <param name="id">The screening id returned when the screening was created.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoFileResponse> GetScreeningReportAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Screening Result: fetches the current screening status and, once completed, the watchlist result.
        /// <para><c>GET /v3/lookup/watchlist/{id}</c> - https://docs.mono.co/api/watchlist/get-screening-result</para>
        /// </summary>
        /// <param name="id">The screening id returned when the screening was created.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<GetScreeningResultData>> GetScreeningResultAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Start Monitoring: starts recurring monitoring for a watchlist profile. An <c>individual</c> needs
        /// <c>date_of_birth</c> and <c>gender</c>; an <c>entity</c> needs <c>address</c>. <c>data.id</c> in the
        /// response is the id for <see cref="StopMonitoringAsync"/>.
        /// <para><c>POST /v3/lookup/watchlist/monitor</c> - https://docs.mono.co/api/watchlist/start-monitoring</para>
        /// </summary>
        /// <param name="request">The profile to monitor.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        /// <exception cref="System.ArgumentException">A required field is null, or a field that <c>type</c> requires is missing. Thrown before any request is sent; an <c>AdditionalProperties</c> entry counts as given for the <c>type</c> rule.</exception>
        Task<MonoResponse<StartMonitoringData>> StartMonitoringAsync(
            StartMonitoringRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Stop Monitoring: stops a watchlist monitoring job.
        /// <para><c>DELETE /v3/lookup/watchlist/monitor/{id}</c> - https://docs.mono.co/api/watchlist/stop-monitoring</para>
        /// </summary>
        /// <param name="id">The monitoring id returned when monitoring was created.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<StopMonitoringData>> StopMonitoringAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Submit Screening: initiates watchlist screening for an individual or entity. An <c>individual</c> needs
        /// <c>date_of_birth</c> and <c>gender</c>; an <c>entity</c> needs <c>address</c>.
        /// <para><c>POST /v3/lookup/watchlist</c> - https://docs.mono.co/api/watchlist/submit-screening</para>
        /// </summary>
        /// <param name="request">The individual or entity to screen.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        /// <exception cref="System.ArgumentException">A required field is null, or a field that <c>type</c> requires is missing. Thrown before any request is sent; an <c>AdditionalProperties</c> entry counts as given for the <c>type</c> rule.</exception>
        Task<MonoResponse<SubmitScreeningData>> SubmitScreeningAsync(
            SubmitScreeningRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
