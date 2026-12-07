using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Lookup;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Lookup
{
    /// <inheritdoc cref="ILookupCacResource"/>
    public sealed class LookupCacResource : ILookupCacResource
    {
        internal const string DeprecatedByMono =
            "Mono lists this operation as deprecated (changelog, August 2025); it may stop working without notice.";

        private readonly IMonoTransport _transport;

        internal LookupCacResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupABusinessItem>>> LookupABusinessAsync(
            LookupABusinessQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/v3/lookup/cac")
                .WithQuery("search", query?.Search)
                .WithQuery("exact", query?.Exact);
            return _transport.SendAsync<IReadOnlyList<LookupABusinessItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete(DeprecatedByMono)]
        public Task<MonoResponse<JToken>> LookupChangeOfNameAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/cac/company/{MonoPath.Segment(id, nameof(id))}/change-of-name");
            return _transport.SendAsync<JToken>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupTheDirectorsItem>>> LookupTheDirectorsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/cac/company/{MonoPath.Segment(id, nameof(id))}/directors");
            return _transport.SendAsync<IReadOnlyList<LookupTheDirectorsItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete(DeprecatedByMono)]
        public Task<MonoResponse<JToken>> LookupPreviousAddressAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/cac/company/{MonoPath.Segment(id, nameof(id))}/previous-address");
            return _transport.SendAsync<JToken>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<LookupCompanyProfileData>> LookupCompanyProfileAsync(
            string rcnumber,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/cac/profile/{MonoPath.Segment(rcnumber, nameof(rcnumber))}");
            return _transport.SendAsync<LookupCompanyProfileData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupPersonsWithSignificantControlItem>>> LookupPersonsWithSignificantControlAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/cac/company/{MonoPath.Segment(id, nameof(id))}/psc");
            return _transport.SendAsync<IReadOnlyList<LookupPersonsWithSignificantControlItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupASecretaryItem>>> LookupASecretaryAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/cac/company/{MonoPath.Segment(id, nameof(id))}/secretary");
            return _transport.SendAsync<IReadOnlyList<LookupASecretaryItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupShareholderDetailsItem>>> LookupShareholderDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/cac/company/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<IReadOnlyList<LookupShareholderDetailsItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoFileResponse> CacStatusReportAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v3/lookup/cac/company/{MonoPath.Segment(id, nameof(id))}/status-report");
            return _transport.SendFileAsync(request, options, cancellationToken);
        }
    }
}
