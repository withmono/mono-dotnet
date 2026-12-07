using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;
using Newtonsoft.Json.Linq;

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
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/assets");
            return _transport.SendAsync<AssetsData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<EarningsItem>>> EarningsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/earnings");
            return _transport.SendAsync<IReadOnlyList<EarningsItem>>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> LiabilitiesAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/liabilities");
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }
    }
}
