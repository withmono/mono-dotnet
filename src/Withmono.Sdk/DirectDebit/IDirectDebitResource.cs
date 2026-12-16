using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.DirectDebit;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.DirectDebit
{
    /// <summary>
    /// Direct Debit: mandates, balance inquiries and debits.
    /// </summary>
    /// <remarks>
    /// These operations move money. The SDK never retries them: one method call is exactly one HTTP request.
    /// Amounts are sent and returned in the unit Mono documents (kobo) and are never converted.
    /// Failures carry Mono's <c>response_code</c> in <see cref="MonoApiException.ResponseCode"/>
    /// (bank/NIBSS codes are listed at https://docs.mono.co/docs/errors).
    /// </remarks>
    public interface IDirectDebitResource
    {
        /// <summary>
        /// Balance Inquiry: retrieves the balance of an account with a mandate, or checks that it holds a given amount.
        /// <para><c>GET /v3/payments/mandates/{id}/balance-inquiry</c> - https://docs.mono.co/api/direct-debit/account/balance-inquiry</para>
        /// </summary>
        /// <param name="id">The mandate id.</param>
        /// <param name="query">
        /// Optional. Set <see cref="BalanceInquiryQuery.Amount"/> for a sufficient-funds check; leave it out for the
        /// current balance. Mono bills the two checks differently.
        /// </param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<BalanceInquiryData>> BalanceInquiryAsync(
            string id,
            BalanceInquiryQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Debit Account: debits an account with a set mandate. Never retried by the SDK.
        /// <para><c>POST /v3/payments/mandates/{id}/debit</c> - https://docs.mono.co/api/direct-debit/account/debit-account</para>
        /// </summary>
        /// <remarks>
        /// For a mandate with Partial Sweep enabled the response is a <c>processing</c> state
        /// (<see cref="DebitAccountData.Success"/> is false) and the final outcome arrives by webhook.
        /// </remarks>
        /// <param name="id">The mandate id.</param>
        /// <param name="request">The debit: amount (kobo), reference and narration are required.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoRateLimitException">
        /// HTTP 429: the mandate is locked out for the rest of the day after repeated failed debit attempts.
        /// </exception>
        /// <exception cref="MonoApiException">
        /// Mono returned an error, e.g. <see cref="MonoValidationException"/> for a debit on a fixed mandate
        /// or a reference longer than 24 characters.
        /// </exception>
        Task<MonoResponse<DebitAccountData>> DebitAccountAsync(
            string id,
            DebitAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve All Debits: retrieves debits across all your mandates, optionally filtered by status and date range.
        /// <para><c>GET /v3/payments/mandates/debits</c> - https://docs.mono.co/api/direct-debit/account/fetch-all-debits</para>
        /// </summary>
        /// <param name="query">Optional filters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<RetrieveAllDebitsItem>>> RetrieveAllDebitsAsync(
            RetrieveAllDebitsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a Debit: retrieves information about a single debit on a mandate.
        /// <para><c>GET /v3/payments/mandates/{id}/debits/{reference}</c> - https://docs.mono.co/api/direct-debit/account/retrieve-a-debit</para>
        /// </summary>
        /// <param name="id">The mandate id.</param>
        /// <param name="reference">The debit reference.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<RetrieveADebitData>> RetrieveADebitAsync(
            string id,
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch All Debits for a Mandate: retrieves information about all debits on a single mandate.
        /// <para><c>GET /v3/payments/mandates/{id}/debits</c> - https://docs.mono.co/api/direct-debit/account/retrieve-all-debits</para>
        /// </summary>
        /// <param name="id">The mandate id.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<FetchAllDebitsForAMandateItem>>> FetchAllDebitsForAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Cancel a Mandate: cancels an active mandate. A cancelled mandate is deleted and cannot be used again.
        /// <para><c>PATCH /v3/payments/mandates/{id}/cancel</c> - https://docs.mono.co/api/direct-debit/mandate/cancel-mandate</para>
        /// </summary>
        /// <remarks>
        /// The response has no <c>data</c>; read <see cref="MonoResponse.Message"/> and
        /// <see cref="MonoResponse.ResponseCode"/>. Its envelope uses <c>"status": "success"</c>.
        /// </remarks>
        /// <param name="id">The mandate id.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. response code <c>50</c> for an unknown mandate.</exception>
        Task<MonoResponse<JToken>> CancelAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a Mandate (variable mandate body): creates a mandate with your own authorisation experience.
        /// Never retried by the SDK.
        /// <para><c>POST /v3/payments/mandates</c> - https://docs.mono.co/api/direct-debit/mandate/create-a-mandate</para>
        /// </summary>
        /// <remarks>
        /// Some fields depend on <c>debit_type</c>: <c>variable</c> needs <c>account_number</c> and <c>bank_code</c>;
        /// <c>fixed</c> needs <c>frequency</c>, <c>retrial_frequency</c>, <c>grace_period</c> and <c>minimum_due</c>, plus
        /// <c>interval</c> when <c>frequency</c> is <c>days</c>, <c>weeks</c> or <c>months</c>, and either <c>account</c> or
        /// both <c>account_number</c> and <c>bank_code</c>. A field set through <c>AdditionalProperties</c> counts as given.
        /// </remarks>
        /// <param name="request">The variable mandate to create.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> when the customer does not exist.</exception>
        Task<MonoResponse<CreateAMandateData>> CreateAMandateAsync(
            CreateAMandateVariableRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a Mandate (fixed mandate body): creates a mandate with your own authorisation experience.
        /// Never retried by the SDK.
        /// <para><c>POST /v3/payments/mandates</c> - https://docs.mono.co/api/direct-debit/mandate/create-a-mandate</para>
        /// </summary>
        /// <remarks>
        /// Some fields depend on <c>debit_type</c>: <c>variable</c> needs <c>account_number</c> and <c>bank_code</c>;
        /// <c>fixed</c> needs <c>frequency</c>, <c>retrial_frequency</c>, <c>grace_period</c> and <c>minimum_due</c>, plus
        /// <c>interval</c> when <c>frequency</c> is <c>days</c>, <c>weeks</c> or <c>months</c>, and either <c>account</c> or
        /// both <c>account_number</c> and <c>bank_code</c>. A field set through <c>AdditionalProperties</c> counts as given.
        /// </remarks>
        /// <param name="request">The fixed mandate to create.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> when the customer does not exist.</exception>
        Task<MonoResponse<CreateAMandateData>> CreateAMandateAsync(
            CreateAMandateFixedRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get all Mandates: retrieves all mandates created by your business.
        /// <para><c>GET /v3/payments/mandates</c> - https://docs.mono.co/api/direct-debit/mandate/get-all-mandates</para>
        /// </summary>
        /// <param name="query">Paging (<c>limit</c> and <c>page</c>, both required) and the optional <c>from</c>/<c>to</c> date filters (<c>yyyy-MM-dd</c>).</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<GetAllMandatesItem>>> GetAllMandatesAsync(
            GetAllMandatesQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Get Banks: retrieves all available banks and whether each supports direct debit.
        /// <para><c>GET /v3/banks/list</c> - https://docs.mono.co/api/direct-debit/mandate/get-banks</para>
        /// </summary>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<GetBanksData>> GetBanksAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Initiate Mandate Authorisation (variable mandate body): returns a link for your customer to authorise
        /// the mandate. Never retried by the SDK.
        /// <para><c>POST /v2/payments/initiate</c> - https://docs.mono.co/api/direct-debit/mandate/initiate-mandate-authorisation</para>
        /// </summary>
        /// <param name="request">The variable mandate to initiate.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">
        /// Mono returned an error, e.g. <see cref="MonoValidationException"/>; the per-field errors are in the
        /// <c>data</c> array of <see cref="MonoApiException.Json"/>.
        /// </exception>
        Task<MonoResponse<InitiateMandateAuthorisationData>> InitiateMandateAuthorisationAsync(
            InitiateMandateAuthorisationVariableRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Initiate Mandate Authorisation (fixed mandate body): returns a link for your customer to authorise
        /// the mandate. Never retried by the SDK.
        /// <para><c>POST /v2/payments/initiate</c> - https://docs.mono.co/api/direct-debit/mandate/initiate-mandate-authorisation</para>
        /// </summary>
        /// <remarks>
        /// A fixed mandate also needs <c>frequency</c>, <c>retrial_frequency</c>, <c>initial_debit_date</c>,
        /// <c>initial_debit_amount</c>, <c>grace_period</c> and <c>minimum_due</c>, plus <c>interval</c> when
        /// <c>frequency</c> is <c>days</c>, <c>weeks</c> or <c>months</c>. A field set through <c>AdditionalProperties</c>
        /// counts as given.
        /// </remarks>
        /// <param name="request">The fixed mandate to initiate.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">
        /// Mono returned an error, e.g. <see cref="MonoValidationException"/>; the per-field errors are in the
        /// <c>data</c> array of <see cref="MonoApiException.Json"/>.
        /// </exception>
        Task<MonoResponse<InitiateMandateAuthorisationData>> InitiateMandateAuthorisationAsync(
            InitiateMandateAuthorisationFixedRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Pause a Mandate: pauses an active mandate. A paused mandate cannot be used for debits or balance
        /// inquiries until it is reinstated.
        /// <para><c>PATCH /v3/payments/mandates/{id}/pause</c> - https://docs.mono.co/api/direct-debit/mandate/pause-mandate</para>
        /// </summary>
        /// <remarks>
        /// The response has no <c>data</c>; read <see cref="MonoResponse.Message"/> and
        /// <see cref="MonoResponse.ResponseCode"/>. Its envelope uses <c>"status": "success"</c>, and Mono's example
        /// names the timestamp field <c>timestamps</c>; <see cref="MonoResponse.Timestamp"/> reads that spelling too.
        /// </remarks>
        /// <param name="id">The mandate id.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. when the mandate is already paused.</exception>
        Task<MonoResponse<JToken>> PauseAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Reinstate a Mandate: reinstates a paused mandate.
        /// <para><c>PATCH /v3/payments/mandates/{id}/reinstate</c> - https://docs.mono.co/api/direct-debit/mandate/reinstate-mandate</para>
        /// </summary>
        /// <remarks>
        /// The response has no <c>data</c>; read <see cref="MonoResponse.Message"/> and
        /// <see cref="MonoResponse.ResponseCode"/>. Its envelope uses <c>"status": "success"</c>.
        /// </remarks>
        /// <param name="id">The mandate id.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. when the mandate is already active.</exception>
        Task<MonoResponse<JToken>> ReinstateAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a Mandate: retrieves information about a mandate. For Mono Sweep mandates the response also
        /// carries the linked mandates.
        /// <para><c>GET /v3/payments/mandates/{id}</c> - https://docs.mono.co/api/direct-debit/mandate/retrieve-a-mandate</para>
        /// </summary>
        /// <param name="id">The mandate id. The docs say a mandate reference also works here.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<RetrieveAMandateData>> RetrieveAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a Mandate via Reference: retrieves information about a mandate using the unique reference
        /// passed when the mandate was created.
        /// <para><c>GET /v3/payments/mandates/{id}</c> (the reference is sent in place of the id) - https://docs.mono.co/api/direct-debit/mandate/retrieve-a-mandate-via-reference</para>
        /// </summary>
        /// <param name="reference">The mandate reference.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<RetrieveAMandateViaReferenceData>> RetrieveAMandateViaReferenceAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve Biometric Verification Data: returns the selfie check details and facial image stored for a mandate.
        /// <para><c>GET /v3/mandates/{id}/verification_data</c> - https://docs.mono.co/api/direct-debit/mandate/retrieve-biometric-verification-data</para>
        /// </summary>
        /// <remarks>
        /// Only works for mandates created with <c>verification_method</c> set to <c>selfie_verification</c>. Mono support
        /// (support@mono.co) must enable this for your account first. The <c>data</c> object holds the check's result and
        /// <c>image</c>, the customer's face as base64: treat it as sensitive and keep it out of logs. Mono documents no
        /// fixed shape for <c>data</c>, so it is returned as raw JSON. Unlike the other mandate routes, the path has no
        /// <c>/payments</c> segment.
        /// </remarks>
        /// <param name="id">The mandate id.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> RetrieveBiometricVerificationDataAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Toggle Partial Sweep: enables or disables Partial Sweep for an existing Mono Sweep mandate.
        /// <para><c>PATCH /v3/payments/mandates/{id}/partial-sweep/toggle</c> - https://docs.mono.co/api/direct-debit/mandate/toggle-partial-sweep</para>
        /// </summary>
        /// <remarks>
        /// The response has no <c>data</c>; read <see cref="MonoResponse.Message"/> and
        /// <see cref="MonoResponse.ResponseCode"/>. Its envelope uses <c>"status": "success"</c>.
        /// </remarks>
        /// <param name="id">The mandate id.</param>
        /// <param name="request">Whether to allow partial sweep.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field is null (or a conditional rule is not met); nothing is sent.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. for a mandate that is not a variable sweep mandate.</exception>
        Task<MonoResponse<JToken>> TogglePartialSweepAsync(
            string id,
            TogglePartialSweepRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
