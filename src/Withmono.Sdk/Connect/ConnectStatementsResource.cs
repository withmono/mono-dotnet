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
            MonoPath.NotNull(query, nameof(query));
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/statement")
                .WithQuery("period", query.Period)
                .WithQuery("output", query.Output)
                .WithQuery("format", query.Format);
            return _transport.SendAsync<StatementsData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<PollPdfStatusData>> PollPdfStatusAsync(
            string id,
            string jobId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/statement/jobs/{MonoPath.Segment(jobId, nameof(jobId))}");
            return _transport.SendAsync<PollPdfStatusData>(monoRequest, options, cancellationToken);
        }
    }
}
