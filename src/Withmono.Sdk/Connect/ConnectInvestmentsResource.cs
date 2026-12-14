using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectInvestmentsResource"/>
    public sealed class ConnectInvestmentsResource : IConnectInvestmentsResource
    {
        private readonly IMonoTransport _transport;

        internal ConnectInvestmentsResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AssetsData>> AssetsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/assets";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<AssetsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<EarningsItem>>> EarningsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/earnings";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<IReadOnlyList<EarningsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> LiabilitiesAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/liabilities";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }
    }
}
