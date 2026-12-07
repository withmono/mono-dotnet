using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Lookup;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Lookup
{
    /// <inheritdoc cref="ILookupWatchlistResource"/>
    public sealed class LookupWatchlistResource : ILookupWatchlistResource
    {
        private readonly IMonoTransport _transport;

        internal LookupWatchlistResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<string>>> BatchScreeningAsync(
            BatchScreeningRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v3/lookup/watchlist/batch").WithBody(request);
            return _transport.SendAsync<IReadOnlyList<string>>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<GetAuditLogData>> GetAuditLogAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/watchlist/{MonoPath.Segment(id, nameof(id))}/audit-log");
            return _transport.SendAsync<GetAuditLogData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoFileResponse> GetScreeningReportAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/watchlist/{MonoPath.Segment(id, nameof(id))}/report");
            return _transport.SendFileAsync(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<GetScreeningResultData>> GetScreeningResultAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/watchlist/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<GetScreeningResultData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<StartMonitoringData>> StartMonitoringAsync(
            StartMonitoringRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v3/lookup/watchlist/monitor").WithBody(request);
            return _transport.SendAsync<StartMonitoringData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<StopMonitoringData>> StopMonitoringAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Delete($"/v3/lookup/watchlist/monitor/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<StopMonitoringData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<SubmitScreeningData>> SubmitScreeningAsync(
            SubmitScreeningRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v3/lookup/watchlist").WithBody(request);
            return _transport.SendAsync<SubmitScreeningData>(monoRequest, options, cancellationToken);
        }
    }
}
