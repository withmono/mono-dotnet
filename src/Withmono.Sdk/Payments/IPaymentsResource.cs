using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Payments;

namespace Withmono.Sdk.Payments
{
    /// <summary>
    /// One-time payments (DirectPay): initiate, verify and list payments.
    /// </summary>
    public interface IPaymentsResource
    {
        /// <summary>
        /// Initiate One-Time Payment: creates a payment and returns the payment link to open for the customer.
        /// Verify the payment with <see cref="VerifyPaymentStatusAsync"/> before giving value.
        /// <para><c>POST /v2/payments/initiate</c> - https://docs.mono.co/api/directpay/initiate</para>
        /// </summary>
        /// <param name="request">
        /// The payment to initiate. <see cref="InitiateOnetimePaymentRequest.Type"/> is already <c>onetime-debit</c>;
        /// <see cref="InitiateOnetimePaymentRequest.Amount"/> is in kobo and is sent unchanged.
        /// </param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <remarks>
        /// The SDK sends this request exactly once and never retries it. <c>DirectDebit.InitiateMandateAuthorisationAsync</c>
        /// uses the same route; the <c>type</c> field (<c>onetime-debit</c> here) tells the two apart.
        /// </remarks>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> for a reference that is not unique.</exception>
        Task<MonoResponse<InitiateOnetimePaymentData>> InitiateOnetimePaymentAsync(
            InitiateOnetimePaymentRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Verify Payment Status: returns a payment by the reference passed when it was initiated.
        /// <para><c>GET /v2/payments/verify/{reference}</c> - https://docs.mono.co/api/directpay/verify</para>
        /// </summary>
        /// <param name="reference">The reference passed when initiating the payment.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">
        /// Mono returned an error, e.g. <see cref="MonoNotFoundException"/> for an unknown reference or a payment
        /// that has not been completed end-to-end.
        /// </exception>
        Task<MonoResponse<VerifyPaymentStatusData>> VerifyPaymentStatusAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch all Payments: returns the business's payments, one page at a time.
        /// <para><c>GET /v2/payments/transactions</c> - https://docs.mono.co/api/directpay/fetch-payments</para>
        /// </summary>
        /// <param name="query">Optional paging and filters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>
        /// The payments. Mono returns paging for this operation under <c>meta.paging</c>; it is exposed as
        /// <see cref="MonoResponse.Pagination"/>.
        /// </returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<FetchAllPaymentsData>> FetchAllPaymentsAsync(
            FetchAllPaymentsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
