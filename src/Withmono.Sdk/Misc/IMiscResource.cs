using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Misc;

namespace Withmono.Sdk.Misc
{
    /// <summary>
    /// Miscellaneous: bank coverage.
    /// </summary>
    public interface IMiscResource
    {
        /// <summary>
        /// Bank Coverage: lists Mono's supported institutions with their authentication methods and product scopes.
        /// <para><c>GET /v3/institutions</c> - https://docs.mono.co/api/miscellaneous/bank-coverage</para>
        /// </summary>
        /// <param name="query">Optional type, country, scope and authentication method filters.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<BankCoverageItem>>> BankCoverageAsync(
            BankCoverageQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
