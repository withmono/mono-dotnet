using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Lookup;

namespace Withmono.Sdk.Lookup
{
    /// <inheritdoc cref="ILookupCacResource"/>
    public sealed class LookupCacResource : ILookupCacResource
    {
        /// <summary>
        /// The <see cref="ObsoleteAttribute"/> message of the CAC operations Mono has deprecated. Shared by the
        /// interface and this class so both carry the same message.
        /// </summary>
        internal const string DeprecatedByMono =
            "Mono lists this operation as deprecated (changelog, August 2025); it may stop working without notice.";

        // Base path of the operations on one company; {id} is the company id from Lookup a Business.
        private const string CompanyPath = "/v3/lookup/cac/company";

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
            var httpRequest = MonoRequest.Get("/v3/lookup/cac")
                .WithQuery("search", query?.Search)
                .WithQuery("exact", query?.Exact);
            return _transport.SendAsync<IReadOnlyList<LookupABusinessItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete(DeprecatedByMono)]
        public Task<MonoResponse<JToken>> LookupChangeOfNameAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{CompanyPath}/{MonoPath.Segment(id, nameof(id))}/change-of-name";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupTheDirectorsItem>>> LookupTheDirectorsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{CompanyPath}/{MonoPath.Segment(id, nameof(id))}/directors";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<IReadOnlyList<LookupTheDirectorsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete(DeprecatedByMono)]
        public Task<MonoResponse<JToken>> LookupPreviousAddressAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{CompanyPath}/{MonoPath.Segment(id, nameof(id))}/previous-address";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<LookupCompanyProfileData>> LookupCompanyProfileAsync(
            string rcnumber,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Keyed by RC number on its own route, not by the company id like the other operations.
            var path = $"/v3/lookup/cac/profile/{MonoPath.Segment(rcnumber, nameof(rcnumber))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<LookupCompanyProfileData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupPersonsWithSignificantControlItem>>> LookupPersonsWithSignificantControlAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{CompanyPath}/{MonoPath.Segment(id, nameof(id))}/psc";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<IReadOnlyList<LookupPersonsWithSignificantControlItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupASecretaryItem>>> LookupASecretaryAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{CompanyPath}/{MonoPath.Segment(id, nameof(id))}/secretary";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<IReadOnlyList<LookupASecretaryItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<LookupShareholderDetailsItem>>> LookupShareholderDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{CompanyPath}/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<IReadOnlyList<LookupShareholderDetailsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoFileResponse> CacStatusReportAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // The success response is a PDF, so the raw bytes are returned instead of a JSON envelope.
            var path = $"{CompanyPath}/{MonoPath.Segment(id, nameof(id))}/status-report";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendFileAsync(httpRequest, options, cancellationToken);
        }
    }
}
