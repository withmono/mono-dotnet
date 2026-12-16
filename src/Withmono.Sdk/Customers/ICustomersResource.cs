using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Customers;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Customers
{
    /// <summary>
    /// Customers: create, list, retrieve, update and delete customers, and read their linked accounts and transactions.
    /// </summary>
    public interface ICustomersResource
    {
        /// <summary>
        /// Create a Customer (Individual): creates a unique individual customer.
        /// <para><c>POST /v2/customers</c> - https://docs.mono.co/api/customer/create-a-customer</para>
        /// </summary>
        /// <param name="request">The customer to create. <see cref="CreateACustomerIndividualRequest.Type"/> is already <c>individual</c>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field (email, first_name, last_name, address, phone, identity) is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> when the customer already exists.</exception>
        Task<MonoResponse<CreateACustomerIndividualData>> CreateACustomerIndividualAsync(
            CreateACustomerIndividualRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a Customer (Business): creates a unique business customer.
        /// <para><c>POST /v2/customers</c> - https://docs.mono.co/api/customer/create-a-business-customer</para>
        /// </summary>
        /// <param name="request">The customer to create. <see cref="CreateACustomerBusinessRequest.Type"/> is already <c>business</c>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field (email, business_name, address, phone, identity) is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> when the customer already exists.</exception>
        Task<MonoResponse<CreateACustomerBusinessData>> CreateACustomerBusinessAsync(
            CreateACustomerBusinessRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// List all Customers: returns the customers of the business, one page at a time.
        /// <para><c>GET /v2/customers</c> - https://docs.mono.co/api/customer/list-all-customers</para>
        /// </summary>
        /// <param name="query">Optional paging and filters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The customers; paging is in <see cref="MonoResponse.Pagination"/>.</returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<ListAllCustomersItem>>> ListAllCustomersAsync(
            ListAllCustomersQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a Customer: returns a single customer.
        /// <para><c>GET /v2/customers/{id}</c> - https://docs.mono.co/api/customer/retrieve-a-customer</para>
        /// </summary>
        /// <param name="id">The customer id.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> for an invalid customer id.</exception>
        Task<MonoResponse<RetrieveACustomerData>> RetrieveACustomerAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Update a Customer: updates some information about a single customer.
        /// <para><c>PATCH /v2/customers/{id}</c> - https://docs.mono.co/api/customer/update-a-customer</para>
        /// </summary>
        /// <param name="id">The customer id.</param>
        /// <param name="request">The fields to update; unset properties are not sent.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The envelope; the documented <c>data</c> is null.</returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> UpdateACustomerAsync(
            string id,
            UpdateACustomerRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete a Customer: deletes a single customer.
        /// <para><c>DELETE /v2/customers/{id}</c> - https://docs.mono.co/api/customer/delete-a-customer</para>
        /// </summary>
        /// <param name="id">The customer id.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The envelope; the documented <c>data</c> is null.</returns>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> for an invalid customer id.</exception>
        Task<MonoResponse<JToken>> DeleteACustomerAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get all Customer Transactions: lists the transactions of a customer's linked accounts, grouped by account.
        /// <para><c>GET /v2/customers/{id}/transactions</c> - https://docs.mono.co/api/customer/get-all-customer-transactions</para>
        /// </summary>
        /// <param name="id">The customer id.</param>
        /// <param name="query">
        /// The period and page (both required; the SDK throws <see cref="ArgumentException"/> before sending when
        /// either is null) and an optional account filter.
        /// </param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>
        /// One entry per account. Paging is per account, in
        /// <see cref="GetAllCustomerTransactionsAccountPage.Meta"/>, so <see cref="MonoResponse.Pagination"/> is null.
        /// </returns>
        /// <exception cref="ArgumentException">period or page is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> when no connected account is found for the customer.</exception>
        Task<MonoResponse<IReadOnlyList<GetAllCustomerTransactionsItem>>> GetAllCustomerTransactionsAsync(
            string id,
            GetAllCustomerTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch all linked accounts: returns all accounts linked to the business, one page at a time.
        /// <para><c>GET /v2/accounts</c> - https://docs.mono.co/api/customer/fetch-all-linked-accounts</para>
        /// </summary>
        /// <param name="query">Optional paging and filters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The linked accounts; paging is in <see cref="MonoResponse.Pagination"/>.</returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<FetchAllLinkedAccountsItem>>> FetchAllLinkedAccountsAsync(
            FetchAllLinkedAccountsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
