using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Misc;

namespace Withmono.Sdk.Misc
{
    /// <inheritdoc cref="IMiscResource"/>
    public sealed class MiscResource : IMiscResource
    {
        private readonly IMonoTransport _transport;

        internal MiscResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<BankCoverageItem>>> BankCoverageAsync(
            BankCoverageQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v3/institutions")
                .WithQuery("type", query?.Type)
                .WithQuery("country", query?.Country)
                .WithQuery("scope", query?.Scope)
                .WithQuery("auth_method", query?.AuthMethod);
            return _transport.SendAsync<IReadOnlyList<BankCoverageItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> NameEnquiryAsync(
            NameEnquiryRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var httpRequest = MonoRequest.Post("/v1/misc/verify/account").WithBody(request);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }
    }
}
