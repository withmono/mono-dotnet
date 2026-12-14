using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Misc;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Misc
{
    /// <summary>
    /// Miscellaneous: bank coverage and name enquiry.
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

        /// <summary>
        /// Name enquiry: verifies a bank account.
        /// <para><c>POST /v1/misc/verify/account</c></para>
        /// </summary>
        /// <remarks>
        /// The Mono API reference has no page for this operation: only its method and path are known. The
        /// request body fields are therefore supplied through
        /// <see cref="MonoModel.AdditionalProperties"/> of the request, and the response data is returned as
        /// raw JSON (the standard <c>status</c>/<c>message</c>/<c>data</c> envelope is assumed; the whole body
        /// is always available as <see cref="MonoResponse.Json"/>).
        /// </remarks>
        /// <param name="request">The request body; its fields are undocumented, so set them through <see cref="MonoModel.AdditionalProperties"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> NameEnquiryAsync(
            NameEnquiryRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
