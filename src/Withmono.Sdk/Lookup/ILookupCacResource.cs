using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Lookup;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Lookup
{
    /// <summary>
    /// CAC lookup: businesses, company profiles, directors, shareholders and related records.
    /// </summary>
    public interface ILookupCacResource
    {
        /// <summary>
        /// Lookup a Business: verifies the existence of a business by name or RC number. The <c>id</c> of each
        /// result is the company id used by the other CAC operations.
        /// <para><c>GET /v3/lookup/cac</c> - https://docs.mono.co/api/cac/business</para>
        /// </summary>
        /// <param name="query">The query parameters; <see cref="LookupABusinessQuery.Search"/> is required by Mono.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<LookupABusinessItem>>> LookupABusinessAsync(
            LookupABusinessQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lookup Change of Name: returns the former and new name of a business.
        /// <para><c>GET /v3/lookup/cac/company/{id}/change-of-name</c></para>
        /// <para>
        /// Deprecated by Mono: the changelog (August 2025) lists this operation as deprecated, so the method is
        /// marked <see cref="ObsoleteAttribute"/>. It has no API reference page, so the response data is untyped.
        /// </para>
        /// </summary>
        /// <param name="id">The company id returned by <see cref="LookupABusinessAsync"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        [Obsolete(LookupCacResource.DeprecatedByMono)]
        Task<MonoResponse<JToken>> LookupChangeOfNameAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lookup the Directors: returns the directors of a company.
        /// <para><c>GET /v3/lookup/cac/company/{id}/directors</c> - https://docs.mono.co/api/cac/directors</para>
        /// </summary>
        /// <param name="id">The company id returned by <see cref="LookupABusinessAsync"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<LookupTheDirectorsItem>>> LookupTheDirectorsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lookup Previous Address: returns the former address of a business.
        /// <para><c>GET /v3/lookup/cac/company/{id}/previous-address</c></para>
        /// <para>
        /// Deprecated by Mono: the changelog (August 2025) lists this operation as deprecated, so the method is
        /// marked <see cref="ObsoleteAttribute"/>. It has no API reference page, so the response data is untyped.
        /// </para>
        /// </summary>
        /// <param name="id">The company id returned by <see cref="LookupABusinessAsync"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        [Obsolete(LookupCacResource.DeprecatedByMono)]
        Task<MonoResponse<JToken>> LookupPreviousAddressAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lookup Company Profile: returns a company's CAC profile, combining the company search, shareholders
        /// and directors information.
        /// <para><c>GET /v3/lookup/cac/profile/{rcnumber}</c> - https://docs.mono.co/api/cac/profile</para>
        /// </summary>
        /// <param name="rcnumber">The RC number of the company.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<LookupCompanyProfileData>> LookupCompanyProfileAsync(
            string rcnumber,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lookup Persons with Significant Control: returns the persons with significant control (PSC) of a company.
        /// <para><c>GET /v3/lookup/cac/company/{id}/psc</c> - https://docs.mono.co/api/cac/psc</para>
        /// </summary>
        /// <param name="id">The company id returned by <see cref="LookupABusinessAsync"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<LookupPersonsWithSignificantControlItem>>> LookupPersonsWithSignificantControlAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lookup a Secretary: returns the company secretary.
        /// <para><c>GET /v3/lookup/cac/company/{id}/secretary</c> - https://docs.mono.co/api/cac/secretary</para>
        /// </summary>
        /// <param name="id">The company id returned by <see cref="LookupABusinessAsync"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<LookupASecretaryItem>>> LookupASecretaryAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Lookup Shareholder Details: returns the shareholder information of a business.
        /// <para><c>GET /v3/lookup/cac/company/{id}</c> - https://docs.mono.co/api/cac/shareholder</para>
        /// </summary>
        /// <param name="id">The company id returned by <see cref="LookupABusinessAsync"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<IReadOnlyList<LookupShareholderDetailsItem>>> LookupShareholderDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// CAC Status Report: retrieves a company's CAC status report as a PDF document.
        /// <para><c>GET /v3/lookup/cac/company/{id}/status-report</c> - https://docs.mono.co/api/cac/status-report</para>
        /// <para>
        /// Mono answers with the PDF file itself (<c>application/pdf</c>), not JSON, so the result is a
        /// <see cref="MonoFileResponse"/> holding the exact bytes; save them with
        /// <see cref="MonoFileResponse.WriteToAsync"/>. Errors (for example the documented 404) are JSON and
        /// throw the usual <see cref="MonoApiException"/> types.
        /// </para>
        /// </summary>
        /// <param name="id">The company id returned by <see cref="LookupABusinessAsync"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoFileResponse> CacStatusReportAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
