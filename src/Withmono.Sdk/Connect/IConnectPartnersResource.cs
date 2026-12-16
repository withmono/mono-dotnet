using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Connect Partners API: build your own account-linking flow (sessions, login, commit, reauth).
    /// </summary>
    /// <remarks>
    /// Login-style responses report the next step in a <c>responseCode</c> (<c>99</c> complete, <c>101</c>
    /// multiple accounts, <c>102</c> additional input required, <c>400</c> invalid input or connection error).
    /// Where Mono returns it at the top level of the response rather than inside <c>data</c>, it is exposed as
    /// <see cref="MonoResponse.ResponseCode"/> (a string, e.g. <c>"99"</c>), and on errors as
    /// <see cref="MonoApiException.ResponseCode"/>.
    /// In the sandbox, Login and Commit Session return <c>responseCode</c> inside <c>data</c>; read
    /// <see cref="LoginData.ResponseCode"/> / <see cref="CommitSessionData.ResponseCode"/> as well as
    /// <see cref="MonoResponse.ResponseCode"/>.
    /// </remarks>
    public interface IConnectPartnersResource
    {
        /// <summary>
        /// Commit Session: finalises the account linking session when further input is required (OTP, security
        /// answer, account selection).
        /// <para><c>POST /v2/connect/commit</c> - https://docs.mono.co/api/bank-data/partners-api/commit-session</para>
        /// </summary>
        /// <param name="sessionId">The id of the connect session, sent as the required <c>x-session-id</c> header.</param>
        /// <param name="request">The selected account and the requested input.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">accountNumber is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error, e.g. <see cref="MonoValidationException"/> for an invalid OTP.</exception>
        Task<MonoResponse<CommitSessionData>> CommitSessionAsync(
            string sessionId,
            CommitSessionRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Account Linking Session: creates a connect session and returns its id and the login form of
        /// the institution.
        /// <para><c>POST /v2/connect/session</c> - https://docs.mono.co/api/bank-data/partners-api/create-session</para>
        /// </summary>
        /// <param name="request">The customer, scope and institution of the session.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field (customer, scope) is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<CreateAccountLinkingSessionData>> CreateAccountLinkingSessionAsync(
            CreateAccountLinkingSessionRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Login: logs in to the user's bank account using the connect session. If the response code is 99,
        /// <c>data.code</c> is returned directly and CommitSessionAsync is not needed; it is needed only for 101
        /// (pick an account) or 102 (more input, such as an OTP).
        /// <para><c>POST /v2/connect/login</c> - https://docs.mono.co/api/bank-data/partners-api/login</para>
        /// </summary>
        /// <param name="sessionId">The session id returned by Create Account Linking Session, sent as the required <c>x-session-id</c> header.</param>
        /// <param name="request">The credentials for the institution's login form.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field (username, password) is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<LoginData>> LoginAsync(
            string sessionId,
            LoginRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Reauth Login: logs the user in again for connections that require a new login or MFA during
        /// reauthorisation.
        /// <para><c>POST /v2/connect/reauth/login</c> - https://docs.mono.co/api/bank-data/partners-api/reauth-login</para>
        /// </summary>
        /// <param name="sessionId">The session id returned by Reauth Session, sent as the required <c>x-session-id</c> header.</param>
        /// <param name="request">The credentials for the institution.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field (username, password) is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<ReauthLoginData>> ReauthLoginAsync(
            string sessionId,
            ReauthLoginRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Reauth Session: starts the reauthorisation of a previously linked account.
        /// <para><c>POST /v2/connect/reauth/session</c> - https://docs.mono.co/api/bank-data/partners-api/reauth-session</para>
        /// </summary>
        /// <param name="request">The account to reauthorise.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">account is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<ReauthSessionData>> ReauthSessionAsync(
            ReauthSessionRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve Sandbox Credentials: returns the test credentials for a sandbox connect session.
        /// <para><c>GET /v2/connect/sandbox</c> - https://docs.mono.co/api/bank-data/partners-api/sandbox-credentials</para>
        /// </summary>
        /// <remarks>
        /// The reference page header says POST, but the API answers a POST with 404 "Resource does not exist"; GET is
        /// what Mono's sandbox guide shows and what the sandbox accepted. The credentials are in
        /// <see cref="RetrieveSandboxCredentialsData.Credentials"/>; pass their values to LoginAsync.
        /// </remarks>
        /// <param name="sessionId">The id of the connect session, sent as the required <c>x-session-id</c> header.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<RetrieveSandboxCredentialsData>> RetrieveSandboxCredentialsAsync(
            string sessionId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
