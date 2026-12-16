using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Customers;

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

        // The individual and business variants share POST /v2/customers; the request DTO carries the "type".

        /// <inheritdoc/>
        public Task<MonoResponse<CreateACustomerIndividualData>> CreateACustomerIndividualAsync(
            CreateACustomerIndividualRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Email, "email", nameof(request));
            MonoPath.Required(request.FirstName, "first_name", nameof(request));
            MonoPath.Required(request.LastName, "last_name", nameof(request));
            MonoPath.Required(request.Address, "address", nameof(request));
            MonoPath.Required(request.Phone, "phone", nameof(request));
            MonoPath.Required(request.Identity, "identity", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/customers").WithBody(request);
            return _transport.SendAsync<CreateACustomerIndividualData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateACustomerBusinessData>> CreateACustomerBusinessAsync(
            CreateACustomerBusinessRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Email, "email", nameof(request));
            MonoPath.Required(request.BusinessName, "business_name", nameof(request));
            MonoPath.Required(request.Address, "address", nameof(request));
            MonoPath.Required(request.Phone, "phone", nameof(request));
            MonoPath.Required(request.Identity, "identity", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/customers").WithBody(request);
            return _transport.SendAsync<CreateACustomerBusinessData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<ListAllCustomersItem>>> ListAllCustomersAsync(
            ListAllCustomersQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v2/customers")
                .WithQuery("page", query?.Page)
                .WithQuery("phone", query?.Phone)
                .WithQuery("email", query?.Email);
            return _transport.SendAsync<IReadOnlyList<ListAllCustomersItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveACustomerData>> RetrieveACustomerAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/customers/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<RetrieveACustomerData>(httpRequest, options, cancellationToken);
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
            var httpRequest = MonoRequest.Patch(path).WithBody(request);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> DeleteACustomerAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/customers/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Delete(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<GetAllCustomerTransactionsItem>>> GetAllCustomerTransactionsAsync(
            string id,
            GetAllCustomerTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/customers/{MonoPath.Segment(id, nameof(id))}/transactions";
            MonoPath.Required(query?.Period, "period", nameof(query));
            MonoPath.Required(query!.Page, "page", nameof(query));
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("period", query?.Period)
                .WithQuery("page", query?.Page)
                .WithQuery("account", query?.Account);
            return _transport.SendAsync<IReadOnlyList<GetAllCustomerTransactionsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<FetchAllLinkedAccountsItem>>> FetchAllLinkedAccountsAsync(
            FetchAllLinkedAccountsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v2/accounts")
                .WithQuery("account_number", query?.AccountNumber)
                .WithQuery("page", query?.Page)
                .WithQuery("name", query?.Name)
                .WithQuery("institution", query?.Institution);
            return _transport.SendAsync<IReadOnlyList<FetchAllLinkedAccountsItem>>(httpRequest, options, cancellationToken);
        }
    }
}
