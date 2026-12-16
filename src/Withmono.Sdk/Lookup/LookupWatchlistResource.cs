using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Lookup;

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
            MonoPath.Required(request.Entries, "entries", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/watchlist/batch").WithBody(request);
            return _transport.SendAsync<IReadOnlyList<string>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<GetAuditLogData>> GetAuditLogAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v3/lookup/watchlist/{MonoPath.Segment(id, nameof(id))}/audit-log";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<GetAuditLogData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoFileResponse> GetScreeningReportAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // The success response is a PDF, so the raw bytes are returned instead of a JSON envelope.
            var path = $"/v3/lookup/watchlist/{MonoPath.Segment(id, nameof(id))}/report";
            var httpRequest = MonoRequest.Get(path).WithHeader("Accept", "application/pdf, application/json");
            return _transport.SendFileAsync(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<GetScreeningResultData>> GetScreeningResultAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v3/lookup/watchlist/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<GetScreeningResultData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<StartMonitoringData>> StartMonitoringAsync(
            StartMonitoringRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Type, "type", nameof(request));
            MonoPath.Required(request.Name, "name", nameof(request));
            MonoPath.Required(request.Country, "country", nameof(request));
            RequireScreeningFields("start_monitoring", request.Type, request.DateOfBirth, request.Gender, request.Address, request.AdditionalProperties);
            var httpRequest = MonoRequest.Post("/v3/lookup/watchlist/monitor").WithBody(request);
            return _transport.SendAsync<StartMonitoringData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<StopMonitoringData>> StopMonitoringAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v3/lookup/watchlist/monitor/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Delete(path);
            return _transport.SendAsync<StopMonitoringData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<SubmitScreeningData>> SubmitScreeningAsync(
            SubmitScreeningRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Type, "type", nameof(request));
            MonoPath.Required(request.Name, "name", nameof(request));
            MonoPath.Required(request.Country, "country", nameof(request));
            RequireScreeningFields("submit_screening", request.Type, request.DateOfBirth, request.Gender, request.Address, request.AdditionalProperties);
            var httpRequest = MonoRequest.Post("/v3/lookup/watchlist").WithBody(request);
            return _transport.SendAsync<SubmitScreeningData>(httpRequest, options, cancellationToken);
        }

        // Python _require_screening_fields: individual needs date_of_birth and gender; entity needs address.
        // A field counts as given when the property is set or AdditionalProperties has the key.
        private static void RequireScreeningFields(
            string operation, string? type, string? dateOfBirth, string? gender, string? address,
            IDictionary<string, JToken> extra)
        {
            var missing = new List<string>();
            if (type == "individual")
            {
                if (dateOfBirth == null && !extra.ContainsKey("date_of_birth")) missing.Add("date_of_birth");
                if (gender == null && !extra.ContainsKey("gender")) missing.Add("gender");
            }
            else if (type == "entity")
            {
                if (address == null && !extra.ContainsKey("address")) missing.Add("address");
            }

            if (missing.Count > 0)
            {
                throw new ArgumentException(
                    $"{operation} is missing {string.Join(", ", missing)} (required when type is \"{type}\")",
                    "request");
            }
        }
    }
}
