using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Connect authorisation: account linking, reauthorisation and token exchange.
    /// </summary>
    public interface IConnectAuthResource
    {
        /// <summary>
        /// Exchange Token: exchanges the code returned by Mono Connect for the account id of the authenticated account.
        /// <para><c>POST /v2/accounts/auth</c> - https://docs.mono.co/api/bank-data/authorisation/exchange-token</para>
        /// </summary>
        /// <param name="request">The code to exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">code is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<ExchangeTokenData>> ExchangeTokenAsync(
            ExchangeTokenRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Initiate Account Linking: creates a Mono Connect URL for a customer to link an account.
        /// <para><c>POST /v2/accounts/initiate</c> - https://docs.mono.co/api/bank-data/authorisation/initiate-account-linking</para>
        /// </summary>
        /// <param name="request">The customer, scope (<c>auth</c>) and redirect URL.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field (customer, scope, redirect_url) is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<InitiateAccountLinkingData>> InitiateAccountLinkingAsync(
            InitiateAccountLinkingRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Account Reauthorisation: creates a Mono Connect URL to reauthorise a previously linked account.
        /// <para><c>POST /v2/accounts/initiate</c> - https://docs.mono.co/api/bank-data/authorisation/initiate-account-reauth</para>
        /// </summary>
        /// <param name="request">The account, scope (<c>reauth</c>) and redirect URL.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="ArgumentException">A required field (account, redirect_url) is null.</exception>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<AccountReauthorisationData>> AccountReauthorisationAsync(
            AccountReauthorisationRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
