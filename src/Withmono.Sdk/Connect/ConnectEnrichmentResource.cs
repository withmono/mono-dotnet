using System;
using System.Threading;
using System.Threading.Tasks;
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
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionCategorisationUploadAsync(
            MonoFile transactions,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(transactions, nameof(transactions));
            var httpRequest = MonoRequest.Post("/v2/enrichments/transaction-categorisation")
                .WithFile(UploadFieldName, transactions);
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
        public Task<MonoResponse<ConnectEnrichmentJobData>> TransactionMetadataUploadAsync(
            MonoFile transactions,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(transactions, nameof(transactions));
            var httpRequest = MonoRequest.Post("/v2/enrichments/transaction-metadata")
                .WithFile(UploadFieldName, transactions);
            return _transport.SendAsync<ConnectEnrichmentJobData>(httpRequest, options, cancellationToken);
        }
    }
}
