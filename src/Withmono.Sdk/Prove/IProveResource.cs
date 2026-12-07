using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Prove;

namespace Withmono.Sdk.Prove
{
    /// <summary>
    /// Prove: customer identity verification sessions and shared customer data.
    /// </summary>
    public interface IProveResource
    {
        /// <summary>
        /// Blacklist Customer: blacklists a customer from Mono Prove.
        /// <para><c>POST /v1/prove/customers/blacklist</c> - https://docs.mono.co/api/prove/blacklist-customer</para>
        /// </summary>
        /// <param name="request">The customer reference, the reason and the blacklist reason code.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> when the customer is not found.</exception>
        Task<MonoResponse<BlacklistCustomerData>> BlacklistCustomerAsync(
            BlacklistCustomerRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch All Shared Customers Details: lists the details customers have shared through Prove.
        /// <para><c>GET /v1/prove/customers</c> - https://docs.mono.co/api/prove/fetch-all-customer-details</para>
        /// </summary>
        /// <param name="query">Optional paging and liveness-image parameters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The customers; the response's <c>meta</c> is exposed as <see cref="MonoResponse.Pagination"/>.</returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<ProveCustomer>>> FetchAllSharedCustomersDetailsAsync(
            FetchAllSharedCustomersDetailsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch Customer Details: returns the details a customer has shared through Prove.
        /// <para><c>GET /v1/prove/customers/:reference</c> - https://docs.mono.co/api/prove/fetch-customer-details</para>
        /// </summary>
        /// <param name="reference">The reference of the customer.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> when the customer is not found.</exception>
        Task<MonoResponse<ProveCustomer>> FetchCustomerDetailsAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Initiate Prove: starts a Mono Prove session and returns its id and the Mono URL the customer opens
        /// to complete the verification.
        /// <para><c>POST /v1/prove/initiate</c> - https://docs.mono.co/api/prove/initiate</para>
        /// </summary>
        /// <param name="request">The customer, reference, KYC level and other session settings.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> for a reference that is not unique.</exception>
        Task<MonoResponse<InitiateProveData>> InitiateProveAsync(
            InitiateProveRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Revoke Data Access: revokes access to a customer's shared details on Mono Prove.
        /// <para><c>DELETE /v1/prove/customers/:reference</c> - https://docs.mono.co/api/prove/revoke-data-access</para>
        /// </summary>
        /// <param name="reference">The reference of the customer.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> when the customer is not found.</exception>
        Task<MonoResponse<RevokeDataAccessData>> RevokeDataAccessAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Whitelist Customer: whitelists a Mono Prove customer that was previously blacklisted.
        /// <para><c>POST /v1/prove/customers/whitelist</c> - https://docs.mono.co/api/prove/whitelist-customer</para>
        /// </summary>
        /// <param name="request">The customer reference.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> when the customer is not found.</exception>
        Task<MonoResponse<WhitelistCustomerData>> WhitelistCustomerAsync(
            WhitelistCustomerRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
