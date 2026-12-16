using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Telco;

namespace Withmono.Sdk.Telco
{
    /// <summary>
    /// Telco data: telecom login, OTP verification, and account details, identity, balances and transactions.
    /// </summary>
    /// <remarks>
    /// The flow is: <see cref="TelcoLoginAsync"/> (sends an OTP and returns a session id), then
    /// <see cref="TelcoOtpVerificationAsync"/> with that session id (returns a temporary code), then
    /// <see cref="TelcoTokenExchangeAsync"/> (returns the permanent telco account id used by the data
    /// operations). Some Telco paths are the same as Connect paths; the Telco operations are separate
    /// methods with their own models because their documented responses differ. Mono documents the Balances,
    /// Details, Identity and Token exchange responses without the standard <c>status</c>/<c>message</c>/<c>data</c>
    /// envelope, but the sandbox returns them inside it, so both are accepted: an enveloped reply is read like
    /// any other (<see cref="MonoResponse{T}.Data"/> from <c>data</c>, <see cref="MonoResponse.Status"/> and
    /// <see cref="MonoResponse.Message"/> set), and any other body is read whole as
    /// <see cref="MonoResponse{T}.Data"/>, with <see cref="MonoResponse.Status"/> null.
    /// </remarks>
    public interface ITelcoResource
    {
        /// <summary>
        /// Balances: returns the balances of a telco account (main balance, airtime, data bundles and bonuses).
        /// <para><c>GET /v2/accounts/{id}/balances</c> - https://docs.mono.co/api/telco-data/balances</para>
        /// </summary>
        /// <param name="id">The telco account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The balances. Read from the envelope's <c>data</c> (as the sandbox returns it) or from a bare JSON array (as documented).</returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<TelcoBalancesItem>>> TelcoBalancesAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Details: returns telco account information such as the provider and the connected phone number.
        /// <para><c>GET /v2/accounts/{id}</c> - https://docs.mono.co/api/telco-data/details</para>
        /// </summary>
        /// <param name="id">The telco account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The account. Read from the envelope's <c>data</c> (as the sandbox returns it) or from the whole body (as documented, without the envelope).</returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<TelcoDetailsData>> TelcoDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Identity: returns the identity information of a connected telco account.
        /// <para><c>GET /v2/accounts/{id}/identity</c> - https://docs.mono.co/api/telco-data/identity</para>
        /// </summary>
        /// <param name="id">The telco account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The identity. Read from the envelope's <c>data</c> (as the sandbox returns it) or from the whole body (as documented, without the envelope).</returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<TelcoIdentityData>> TelcoIdentityAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Login: asks for the user's consent by sending an OTP to the given phone number.
        /// <para><c>POST /v2/telecom/auth</c> - https://docs.mono.co/api/telco-data/login</para>
        /// </summary>
        /// <param name="request">The user's phone number and telco provider.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>
        /// The session id (<see cref="TelcoLoginData.SessionId"/>) to pass to <see cref="TelcoOtpVerificationAsync"/>,
        /// and the form describing the OTP the user must enter.
        /// </returns>
        /// <exception cref="ArgumentException">phone or provider is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> for an unknown phone number.</exception>
        Task<MonoResponse<TelcoLoginData>> TelcoLoginAsync(
            TelcoLoginRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// OTP verification: verifies the OTP sent to the user's telco phone line.
        /// <para><c>POST /v2/telecom/verify</c> - https://docs.mono.co/api/telco-data/otp-verification</para>
        /// </summary>
        /// <param name="sessionId">
        /// The session id returned by <see cref="TelcoLoginAsync"/>, sent as the required <c>x-session-id</c> header.
        /// </param>
        /// <param name="request">The OTP the user received.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The temporary code to pass to <see cref="TelcoTokenExchangeAsync"/>.</returns>
        /// <exception cref="ArgumentException">sessionId is null, empty or whitespace, or otp is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<TelcoOtpVerificationData>> TelcoOtpVerificationAsync(
            string sessionId,
            TelcoOtpVerificationRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Token exchange: exchanges the temporary code for a permanent telco account id.
        /// <para><c>POST /v2/accounts/auth</c> - https://docs.mono.co/api/telco-data/token-exchange</para>
        /// </summary>
        /// <param name="request">The code returned by <see cref="TelcoOtpVerificationAsync"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>The account id. Read from the envelope's <c>data</c> (as the sandbox returns it) or from the whole body (as documented, without the envelope).</returns>
        /// <exception cref="ArgumentException">code is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<TelcoTokenExchangeData>> TelcoTokenExchangeAsync(
            TelcoTokenExchangeRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Transactions: returns the transactions of a telco account.
        /// <para><c>GET /v2/accounts/{id}/transactions</c> - https://docs.mono.co/api/telco-data/transactions</para>
        /// </summary>
        /// <param name="id">The telco account id returned from token exchange.</param>
        /// <param name="query">Optional period, narration, type and paging filters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <returns>
        /// The transactions (the body's <c>data</c>); its <c>paging</c> object is exposed as
        /// <see cref="MonoResponse.Pagination"/>. The documented response has no <c>status</c> or <c>message</c>; the
        /// sandbox returns the standard envelope, and an empty result can come with <c>meta</c> and no <c>data</c>, in
        /// which case <see cref="MonoResponse{T}.Data"/> is null.
        /// </returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<TelcoTransactionsItem>>> TelcoTransactionsAsync(
            string id,
            TelcoTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
