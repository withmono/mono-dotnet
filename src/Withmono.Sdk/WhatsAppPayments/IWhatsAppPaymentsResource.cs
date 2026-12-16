using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.WhatsAppPayments;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.WhatsAppPayments
{
    /// <summary>
    /// WhatsApp Payments (Owo): beneficiaries, fund requests, payments and user status.
    /// </summary>
    /// <remarks>
    /// List operations page by offset and return a top-level <c>pagination</c> object
    /// (<c>offset</c>, <c>limit</c>, <c>has_more</c>), exposed as <see cref="MonoResponse.Pagination"/>
    /// (<see cref="MonoPagination.Offset"/>, <see cref="MonoPagination.Limit"/>,
    /// <see cref="MonoPagination.HasMore"/>). Amounts are in kobo. The SDK never retries these operations.
    /// </remarks>
    public interface IWhatsAppPaymentsResource
    {
        /// <summary>
        /// Get All Beneficiaries: retrieves a paginated list of all beneficiaries linked to your partner account.
        /// <para><c>GET /owo/v1/beneficiaries</c> - https://docs.mono.co/api/whatsapp-payment/beneficiary/get-all-beneficiaries</para>
        /// </summary>
        /// <param name="query">Optional filter and pagination parameters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsBeneficiary>>> GetAllBeneficiariesAsync(
            GetAllBeneficiariesQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Beneficiary: retrieves the details of a specific linked beneficiary.
        /// <para><c>GET /owo/v1/beneficiaries/{id}</c> - https://docs.mono.co/api/whatsapp-payment/beneficiary/get-beneficiary</para>
        /// </summary>
        /// <param name="id">The unique id of the beneficiary link.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> for an unknown beneficiary.</exception>
        Task<MonoResponse<WhatsAppPaymentsBeneficiary>> GetBeneficiaryAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Link: starts linking your service to a user's account by sending the user an authorisation request on
        /// WhatsApp, optionally with an initial fund request created upon successful linking. Redirect the user
        /// to the returned <see cref="LinkData.RedirectUrl"/>; the outcome arrives by webhook.
        /// <para><c>POST /owo/v1/beneficiaries/link</c> - https://docs.mono.co/api/whatsapp-payment/beneficiary/link</para>
        /// </summary>
        /// <param name="request">The user's phone number, destination account and optional initial fund request.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">phone or fund_beneficiary is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<LinkData>> LinkAsync(
            LinkRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Unlink: removes the beneficiary link between your service and a user's account, which also cancels
        /// any active recurring payment schedules associated with the link.
        /// <para><c>POST /owo/v1/beneficiaries/unlink</c> - https://docs.mono.co/api/whatsapp-payment/beneficiary/unlink</para>
        /// </summary>
        /// <remarks>
        /// The documented response has no <c>data</c>; unlinking is asynchronous and the response's
        /// <see cref="MonoResponse.Status"/> is <c>processing</c>.
        /// </remarks>
        /// <param name="request">The id of the beneficiary to unlink.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">id is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> UnlinkAsync(
            UnlinkRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// All Fund Requests: retrieves a paginated list of all fund requests initiated by your partner account.
        /// <para><c>GET /owo/v1/fund-requests</c> - https://docs.mono.co/api/whatsapp-payment/fund-request/get-all</para>
        /// </summary>
        /// <param name="query">Optional filter and pagination parameters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsFundRequest>>> AllFundRequestsAsync(
            AllFundRequestsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Funding Request By ID: retrieves the details of a single fund request.
        /// <para><c>GET /owo/v1/fund-requests/{id}</c> - https://docs.mono.co/api/whatsapp-payment/fund-request/get-request</para>
        /// </summary>
        /// <param name="id">The unique id of the fund request.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoNotFoundException"/> for an unknown fund request.</exception>
        Task<MonoResponse<WhatsAppPaymentsFundRequest>> GetFundingRequestByIdAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Initiate One Time Fund Request: starts a WhatsApp authorisation flow to create a one-time fund request
        /// for a linked user. Redirect the user to the returned
        /// <see cref="InitiateOneTimeFundRequestData.RedirectUrl"/>; the outcome arrives by webhook.
        /// <para><c>POST /owo/v1/fund-requests</c> - https://docs.mono.co/api/whatsapp-payment/fund-request/one-time</para>
        /// </summary>
        /// <param name="request">The fund request details. The amount is in kobo.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">phone, reference, amount, currency or description is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<InitiateOneTimeFundRequestData>> InitiateOneTimeFundRequestAsync(
            InitiateOneTimeFundRequestRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Initiate Recurring Fund Request: starts a WhatsApp authorisation flow to create a recurring fund
        /// request for a linked user. Redirect the user to the returned
        /// <see cref="InitiateRecurringFundRequestData.RedirectUrl"/>; the outcome arrives by webhook.
        /// <para><c>POST /owo/v1/fund-requests</c> - https://docs.mono.co/api/whatsapp-payment/fund-request/recurring</para>
        /// </summary>
        /// <param name="request">The fund request details and schedule. The amount is in kobo.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">phone, reference, amount, currency, schedule or description is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<InitiateRecurringFundRequestData>> InitiateRecurringFundRequestAsync(
            InitiateRecurringFundRequestRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// All Fund Request Payments: retrieves a paginated list of all payments associated with a fund request.
        /// <para><c>GET /owo/v1/fund-requests/{fund_request_id}/payments</c> - https://docs.mono.co/api/whatsapp-payment/fund-request-payments/get-all-payments</para>
        /// </summary>
        /// <param name="fundRequestId">The unique id of the parent fund request.</param>
        /// <param name="query">Optional pagination parameters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsPayment>>> AllFundRequestPaymentsAsync(
            string fundRequestId,
            AllFundRequestPaymentsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get a specific payment detail: retrieves a single payment record by its unique id.
        /// <para><c>GET /owo/v1/fund-requests/{fund_request_id}/payments/{payment_id}</c> - https://docs.mono.co/api/whatsapp-payment/fund-request-payments/get-payment</para>
        /// </summary>
        /// <param name="fundRequestId">The unique id of the parent fund request.</param>
        /// <param name="paymentId">The unique id of the payment.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<WhatsAppPaymentsPayment>> GetASpecificPaymentDetailAsync(
            string fundRequestId,
            string paymentId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Check User Status: checks whether a phone number is associated with an Owo account and returns the
        /// account's current status. Call it before initiating any other action for a user. A status of
        /// <c>not_found</c> or <c>pending_activation</c> means <see cref="LinkAsync"/> expects <c>bvn</c>.
        /// <para><c>GET /owo/v1/users/status</c> - https://docs.mono.co/api/whatsapp-payment/user</para>
        /// </summary>
        /// <param name="query">Required. The phone number to check (<c>phone</c>).</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">query is null, or query.Phone is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<CheckUserStatusData>> CheckUserStatusAsync(
            CheckUserStatusQuery query,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
