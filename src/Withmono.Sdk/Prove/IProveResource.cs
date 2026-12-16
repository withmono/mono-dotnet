using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Prove;

namespace Withmono.Sdk.Prove
{
    /// <summary>
    /// Prove: customer identity verification. Flow: <see cref="InitiateProveAsync"/> returns <c>data.mono_url</c>;
    /// the customer completes the verification there and Mono sends the <c>mono.prove.data_verification_successful</c>
    /// webhook (an uncompleted session expires after 24 hours); the other operations take the <c>reference</c> passed
    /// to InitiateProveAsync and answer 404 until the customer has completed the verification.
    /// </summary>
    public interface IProveResource
    {
        /// <summary>
        /// Blacklist Customer: blacklists a customer from Mono Prove.
        /// <para><c>POST /v1/prove/customers/blacklist</c> - https://docs.mono.co/api/prove/blacklist-customer</para>
        /// <para>In sandbox this route answered 400 "Invalid request body sent. output must be pdf, output must be a
        /// string, output should not be empty" on 2026-12-15, before and after the hosted flow was completed. This is a
        /// known Mono-side issue; the request matches the API page.</para>
        /// </summary>
        /// <param name="request">The customer reference, the reason and the blacklist reason code.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">reference, reason or code is null.</exception>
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
        /// Answers 404 "Customer not found" until the customer has completed the verification at the <c>mono_url</c>
        /// returned by InitiateProveAsync.
        /// <para><c>GET /v1/prove/customers/:reference</c> - https://docs.mono.co/api/prove/fetch-customer-details</para>
        /// </summary>
        /// <param name="reference">The reference of the customer.</param>
        /// <param name="query">Optional. <c>include_identity_images</c>; see <see cref="FetchCustomerDetailsQuery"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> when the customer is not found.</exception>
        Task<MonoResponse<ProveCustomer>> FetchCustomerDetailsAsync(
            string reference,
            FetchCustomerDetailsQuery? query = null,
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
        /// <exception cref="ArgumentException">customer, reference, kyc_level or bank_accounts is null, or kyc_level is "custom" and identities is null or empty.</exception>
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
        /// <para>In sandbox this route answered 400 "Invalid request body sent. output must be pdf, output must be a
        /// string, output should not be empty" on 2026-12-15, before and after the hosted flow was completed. This is a
        /// known Mono-side issue; the request matches the API page.</para>
        /// </summary>
        /// <param name="request">The customer reference.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">reference is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> when the customer is not found.</exception>
        Task<MonoResponse<WhitelistCustomerData>> WhitelistCustomerAsync(
            WhitelistCustomerRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
