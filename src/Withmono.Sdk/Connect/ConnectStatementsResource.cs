using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectStatementsResource"/>
    public sealed class ConnectStatementsResource : IConnectStatementsResource
    {
        private readonly IMonoTransport _transport;

        internal ConnectStatementsResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<StatementsData>> StatementsAsync(
            string id,
            StatementsQuery query,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // The query is a required argument here (not optional) because it carries the mandatory "period".
            MonoPath.NotNull(query, nameof(query));
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/statement";
            MonoPath.Required(query.Period, "period", nameof(query));
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("period", query.Period)
                .WithQuery("output", query.Output)
                .WithQuery("format", query.Format);
            return _transport.SendAsync<StatementsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<PollPdfStatusData>> PollPdfStatusAsync(
            string id,
            string jobId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/statement/jobs/{MonoPath.Segment(jobId, nameof(jobId))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<PollPdfStatusData>(httpRequest, options, cancellationToken);
        }
    }
}
