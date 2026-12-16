using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Prove;

namespace Withmono.Sdk.Prove
{
    /// <inheritdoc cref="IProveResource"/>
    public sealed class ProveResource : IProveResource
    {
        private readonly IMonoTransport _transport;

        internal ProveResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<BlacklistCustomerData>> BlacklistCustomerAsync(
            BlacklistCustomerRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            MonoPath.Required(request.Reason, "reason", nameof(request));
            MonoPath.Required(request.Code, "code", nameof(request));
            var httpRequest = MonoRequest.Post("/v1/prove/customers/blacklist").WithBody(request);
            return _transport.SendAsync<BlacklistCustomerData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<ProveCustomer>>> FetchAllSharedCustomersDetailsAsync(
            FetchAllSharedCustomersDetailsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v1/prove/customers")
                .WithQuery("page", query?.Page)
                .WithQuery("include_identity_images", query?.IncludeIdentityImages);
            return _transport.SendAsync<IReadOnlyList<ProveCustomer>>(httpRequest, options, cancellationToken);
        }

        // Fetch Customer Details and Revoke Data Access share /v1/prove/customers/{reference} (GET vs DELETE).

        /// <inheritdoc/>
        public Task<MonoResponse<ProveCustomer>> FetchCustomerDetailsAsync(
            string reference,
            FetchCustomerDetailsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v1/prove/customers/{MonoPath.Segment(reference, nameof(reference))}";
            var httpRequest = MonoRequest.Get(path).WithQuery("include_identity_images", query?.IncludeIdentityImages);
            return _transport.SendAsync<ProveCustomer>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateProveData>> InitiateProveAsync(
            InitiateProveRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Customer, "customer", nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            MonoPath.Required(request.KycLevel, "kyc_level", nameof(request));
            MonoPath.Required(request.BankAccounts, "bank_accounts", nameof(request));

            // The same rule and message as the Python SDK. Only the exact value "custom" triggers it, and an
            // "identities" entry in AdditionalProperties counts as given.
            if (string.Equals(request.KycLevel, "custom", StringComparison.Ordinal)
                && (request.Identities == null || request.Identities.Count == 0)
                && request.AdditionalProperties?.ContainsKey("identities") != true)
            {
                throw new ArgumentException(
                    "initiate_prove is missing identities (required when kyc_level is \"custom\")", nameof(request));
            }

            var httpRequest = MonoRequest.Post("/v1/prove/initiate").WithBody(request);
            return _transport.SendAsync<InitiateProveData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RevokeDataAccessData>> RevokeDataAccessAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v1/prove/customers/{MonoPath.Segment(reference, nameof(reference))}";
            var httpRequest = MonoRequest.Delete(path);
            return _transport.SendAsync<RevokeDataAccessData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<WhitelistCustomerData>> WhitelistCustomerAsync(
            WhitelistCustomerRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            var httpRequest = MonoRequest.Post("/v1/prove/customers/whitelist").WithBody(request);
            return _transport.SendAsync<WhitelistCustomerData>(httpRequest, options, cancellationToken);
        }
    }
}
