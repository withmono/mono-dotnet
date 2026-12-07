using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Connect investments: assets, earnings and liabilities.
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
        /// <exception cref="MonoApiException">Mono returned an error response.</exception>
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
        /// <exception cref="MonoApiException">Mono returned an error response.</exception>
        Task<MonoResponse<IReadOnlyList<EarningsItem>>> EarningsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Liabilities: returns the liabilities of a connected investment account.
        /// <para><c>GET /v2/accounts/{id}/liabilities</c> - no API reference page is published for this operation</para>
        /// <para>The response shape is not documented, so the data is returned as raw JSON.</para>
        /// </summary>
        /// <param name="id">The account id returned from token exchange.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error response.</exception>
        Task<MonoResponse<JToken>> LiabilitiesAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
