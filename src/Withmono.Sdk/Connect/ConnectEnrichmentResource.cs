using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectEnrichmentResource"/>
    public sealed class ConnectEnrichmentResource : IConnectEnrichmentResource
    {
        // Multipart field name of the CSV uploads. The API reference pages do not describe the upload body, but
        // the enrichment guides send the file as "-F transactions=@file.csv".
        private const string UploadFieldName = "transactions";

        private readonly IMonoTransport _transport;

        internal ConnectEnrichmentResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<EnrichmentRecordsData>> EnrichmentRecordsAsync(
            string jobId,
            EnrichmentRecordsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/enrichments/record/{MonoPath.Segment(jobId, nameof(jobId))}";
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<EnrichmentRecordsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JobTrackerData>> JobTrackerAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/jobs/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<JobTrackerData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> StatementInsightsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/statement/insights";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<ConnectEnrichmentJobData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> StatementInsightsRecordsAsync(
            string id,
            StatementInsightsRecordsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/enrichments/{MonoPath.Segment(id, nameof(id))}/statement-insights/records";
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionCategorisationAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/transactions/categorise";
            var httpRequest = MonoRequest.Post(path);
            return _transport.SendAsync<ConnectEnrichmentJobData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<TransactionCategorisationRecordsItem>>> TransactionCategorisationRecordsAsync(
            TransactionCategorisationRecordsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v1/enrichments/transaction-categorisation/records")
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<TransactionCategorisationRecordsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionCategorisationUploadAsync(
            MonoFile file,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(file, nameof(file));
            var httpRequest = MonoRequest.Post("/v2/enrichments/transaction-categorisation")
                .WithFile(UploadFieldName, file);
            return _transport.SendAsync<ConnectEnrichmentJobData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionMetadataAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/transactions/metadata";
            var httpRequest = MonoRequest.Post(path);
            return _transport.SendAsync<ConnectEnrichmentJobData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<TransactionMetadataRecordsItem>>> TransactionMetadataRecordsAsync(
            TransactionMetadataRecordsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v1/enrichments/transaction-metadata/records")
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<TransactionMetadataRecordsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionMetadataUploadAsync(
            MonoFile file,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(file, nameof(file));
            var httpRequest = MonoRequest.Post("/v2/enrichments/transaction-metadata")
                .WithFile(UploadFieldName, file);
            return _transport.SendAsync<ConnectEnrichmentJobData>(httpRequest, options, cancellationToken);
        }
    }
}
