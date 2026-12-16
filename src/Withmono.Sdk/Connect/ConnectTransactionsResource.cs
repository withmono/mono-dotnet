using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectTransactionsResource"/>
    public sealed class ConnectTransactionsResource : IConnectTransactionsResource
    {
        private readonly IMonoTransport _transport;

        internal ConnectTransactionsResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreditsData>> CreditsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/credits";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<CreditsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<DebitsData>> DebitsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/debits";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<DebitsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<TransactionsItem>>> TransactionsAsync(
            string id,
            TransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/transactions";

            // Python's conditional rule, with its exact message. An end given through QueryParameters counts;
            // a null entry does not, because the transport skips it.
            if (query?.Start != null
                && query.End == null
                && !(options != null && options.QueryParameters.TryGetValue("end", out var extraEnd) && extraEnd != null))
            {
                throw new ArgumentException("transactions is missing end (required when start is given)", nameof(query));
            }

            var httpRequest = MonoRequest.Get(path)
                .WithQuery("start", query?.Start)
                .WithQuery("end", query?.End)
                .WithQuery("narration", query?.Narration)
                .WithQuery("type", query?.Type)
                .WithQuery("paginate", query?.Paginate)
                .WithQuery("limit", query?.Limit)
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<TransactionsItem>>(httpRequest, options, cancellationToken);
        }
    }
}
