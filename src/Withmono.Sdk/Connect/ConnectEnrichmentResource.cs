using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectEnrichmentResource"/>
    public sealed class ConnectEnrichmentResource : IConnectEnrichmentResource
    {
        // The enrichment guides name the multipart field of the CSV upload ("-F transactions=@file.csv").
        private const string UploadFieldName = "transactions";

        private readonly IMonoTransport _transport;

        internal ConnectEnrichmentResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<EnrichmentRecordsItem>>> EnrichmentRecordsAsync(
            string jobId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v2/enrichments/record/{MonoPath.Segment(jobId, nameof(jobId))}");
            return _transport.SendAsync<IReadOnlyList<EnrichmentRecordsItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JobTrackerData>> JobTrackerAsync(
            string id, RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v2/accounts/jobs/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<JobTrackerData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> StatementInsightsAsync(
            string id, RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/statement/insights");
            return _transport.SendAsync<ConnectEnrichmentJobData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> StatementInsightsRecordsAsync(
            string id, RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v2/enrichments/{MonoPath.Segment(id, nameof(id))}/statement-insights/records");
            return _transport.SendAsync<JToken>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionCategorisationAsync(
            string id, RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Post($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/transactions/categorise");
            return _transport.SendAsync<ConnectEnrichmentJobData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<TransactionCategorisationRecordsItem>>> TransactionCategorisationRecordsAsync(
            RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/v1/enrichments/transaction-categorisation/records");
            return _transport.SendAsync<IReadOnlyList<TransactionCategorisationRecordsItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionCategorisationUploadAsync(
            MonoFile file, RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(file, nameof(file));
            var request = MonoRequest.Post("/v2/enrichments/transaction-categorisation").WithFile(UploadFieldName, file);
            return _transport.SendAsync<ConnectEnrichmentJobData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionMetadataAsync(
            string id, RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Post($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/transactions/metadata");
            return _transport.SendAsync<ConnectEnrichmentJobData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<TransactionMetadataRecordsItem>>> TransactionMetadataRecordsAsync(
            RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/v1/enrichments/transaction-metadata/records");
            return _transport.SendAsync<IReadOnlyList<TransactionMetadataRecordsItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionMetadataUploadAsync(
            MonoFile file, RequestOptions? options = null, CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(file, nameof(file));
            var request = MonoRequest.Post("/v2/enrichments/transaction-metadata").WithFile(UploadFieldName, file);
            return _transport.SendAsync<ConnectEnrichmentJobData>(request, options, cancellationToken);
        }
    }
}
