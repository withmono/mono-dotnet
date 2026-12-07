using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Customers;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Customers
{
    /// <inheritdoc cref="ICustomersResource"/>
    public sealed class CustomersResource : ICustomersResource
    {
        private readonly IMonoTransport _transport;

        internal CustomersResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateACustomerIndividualData>> CreateACustomerIndividualAsync(
            CreateACustomerIndividualRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v2/customers").WithBody(request);
            return _transport.SendAsync<CreateACustomerIndividualData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateACustomerBusinessData>> CreateACustomerBusinessAsync(
            CreateACustomerBusinessRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v2/customers").WithBody(request);
            return _transport.SendAsync<CreateACustomerBusinessData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<ListAllCustomersItem>>> ListAllCustomersAsync(
            ListAllCustomersQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/v2/customers")
                .WithQuery("page", query?.Page)
                .WithQuery("phone", query?.Phone)
                .WithQuery("email", query?.Email);
            return _transport.SendAsync<IReadOnlyList<ListAllCustomersItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveACustomerData>> RetrieveACustomerAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v2/customers/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<RetrieveACustomerData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> UpdateACustomerAsync(
            string id,
            UpdateACustomerRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/customers/{MonoPath.Segment(id, nameof(id))}";
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Patch(path).WithBody(request);
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> DeleteACustomerAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Delete($"/v2/customers/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<JToken>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<GetAllCustomerTransactionsItem>>> GetAllCustomerTransactionsAsync(
            string id,
            GetAllCustomerTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/v2/customers/{MonoPath.Segment(id, nameof(id))}/transactions")
                .WithQuery("period", query?.Period)
                .WithQuery("page", query?.Page)
                .WithQuery("account", query?.Account);
            return _transport.SendAsync<IReadOnlyList<GetAllCustomerTransactionsItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<FetchAllLinkedAccountsItem>>> FetchAllLinkedAccountsAsync(
            FetchAllLinkedAccountsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/v2/accounts")
                .WithQuery("account_number", query?.AccountNumber)
                .WithQuery("page", query?.Page)
                .WithQuery("name", query?.Name)
                .WithQuery("institution", query?.Institution);
            return _transport.SendAsync<IReadOnlyList<FetchAllLinkedAccountsItem>>(request, options, cancellationToken);
        }
    }
}
