using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Connect investments: assets and earnings.
    /// </summary>
    public interface IConnectInvestmentsResource
    {
        /// <summary>
        /// Assets: returns the assets held in a connected investment account.
        /// <para><c>GET /v2/accounts/{id}/assets</c> - https://docs.mono.co/api/bank-data/investment/assets</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<AssetsData>> AssetsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Earnings: returns the earnings of a connected investment account.
        /// <para><c>GET /v2/accounts/{id}/earnings</c> - https://docs.mono.co/api/bank-data/investment/earnings</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<EarningsItem>>> EarningsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
