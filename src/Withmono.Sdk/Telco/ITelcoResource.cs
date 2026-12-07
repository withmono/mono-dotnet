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
    /// methods with their own models because their documented responses differ. Mono documents several
    /// Telco responses without the standard <c>status</c>/<c>message</c>/<c>data</c> envelope; for those,
    /// <see cref="MonoResponse{T}.Data"/> is the whole body and <see cref="MonoResponse.Status"/> is null.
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
        /// <returns>The balances. The documented response is a bare JSON array without the standard envelope.</returns>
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
        /// <returns>The account. The documented response has no standard envelope, so the data is the whole body.</returns>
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
        /// <returns>The identity. The documented response has no standard envelope, so the data is the whole body.</returns>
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
        /// <returns>The account id. The documented response has no standard envelope, so the data is the whole body.</returns>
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
        /// <see cref="MonoResponse.Pagination"/>. The documented response has no <c>status</c> or <c>message</c>.
        /// </returns>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<TelcoTransactionsItem>>> TelcoTransactionsAsync(
            string id,
            TelcoTransactionsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
