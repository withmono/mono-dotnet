using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Lookup;

namespace Withmono.Sdk.Lookup
{
    /// <summary>
    /// Lookup: identity and business verification. Account number, address, NIN, TIN, passport, driver's license, mashup and credit history lookups live here; BVN, CAC, phone and watchlist operations are sub-resources.
    /// </summary>
    public interface ILookupResource
    {
        /// <inheritdoc cref="ILookupBvnResource"/>
        ILookupBvnResource Bvn { get; }

        /// <inheritdoc cref="ILookupCacResource"/>
        ILookupCacResource Cac { get; }

        /// <inheritdoc cref="ILookupPhoneResource"/>
        ILookupPhoneResource Phone { get; }

        /// <inheritdoc cref="ILookupWatchlistResource"/>
        ILookupWatchlistResource Watchlist { get; }

        /// <summary>
        /// Account Number Lookup: verifies an account and returns the masked BVN attached to the account number.
        /// <para><c>POST /v3/lookup/account-number</c> - https://docs.mono.co/api/lookup/account-number</para>
        /// </summary>
        Task<MonoResponse<AccountNumberLookupData>> AccountNumberLookupAsync(
            AccountNumberLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// House Address Verification: verifies an address via its meter number and house address.
        /// <para><c>POST /v3/lookup/address</c> - https://docs.mono.co/api/lookup/address</para>
        /// </summary>
        Task<MonoResponse<HouseAddressVerificationData>> HouseAddressVerificationAsync(
            HouseAddressVerificationRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Banks Listing (NIP): returns all banks supported under NIBSS Instant Payment (NIP).
        /// <para><c>GET /v3/lookup/banks</c> - https://docs.mono.co/api/lookup/bank-listing-nip</para>
        /// </summary>
        Task<MonoResponse<BanksListingNipData>> BanksListingNipAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Credit History: retrieves a user's credit history from a credit bureau using their BVN.
        /// <para><c>POST /v3/lookup/credit-history/{provider}</c> - https://docs.mono.co/api/lookup/credit-history</para>
        /// </summary>
        /// <param name="provider">
        /// The credit bureau to query. Documented values: <c>crc</c> (Credit Bureau Limited), <c>xds</c> (First
        /// Central Credit Bureau) and <c>all</c> (both bureaus).
        /// </param>
        /// <param name="request">The request body.</param>
        /// <param name="options">Per-request options.</param>
        /// <param name="cancellationToken">Cancels the request.</param>
        Task<MonoResponse<CreditHistoryData>> CreditHistoryAsync(
            string provider,
            CreditHistoryRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Driver's License Lookup: verifies the driver's license number of an individual.
        /// <para><c>POST /v3/lookup/driver_license</c> - https://docs.mono.co/api/lookup/drivers-license</para>
        /// </summary>
        Task<MonoResponse<DriversLicenseLookupData>> DriversLicenseLookupAsync(
            DriversLicenseLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// International Passport Lookup: verifies an international passport via its number, the holder's last name and date of birth.
        /// <para><c>POST /v3/lookup/passport</c> - https://docs.mono.co/api/lookup/intl-passport</para>
        /// </summary>
        Task<MonoResponse<InternationalPassportLookupData>> InternationalPassportLookupAsync(
            InternationalPassportLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Mashup Lookup: verifies the NIN, BVN and date of birth of a user in one call.
        /// <para><c>POST /v3/lookup/mashup</c> - https://docs.mono.co/api/lookup/mashup</para>
        /// </summary>
        Task<MonoResponse<MashupLookupData>> MashupLookupAsync(
            MashupLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Poll NIN Job: returns the status of a NIN PDF generation job, and the PDF URL once it is completed.
        /// <para><c>GET /v3/lookup/nin/{jobId}/job</c> - https://docs.mono.co/api/lookup/nin/job</para>
        /// </summary>
        /// <param name="jobId">
        /// The job id returned by <see cref="NinLookupAsync"/> in <see cref="NinLookupPdf.JobId"/> when
        /// <c>output=pdf</c> was requested.
        /// </param>
        /// <param name="options">Per-request options.</param>
        /// <param name="cancellationToken">Cancels the request.</param>
        Task<MonoResponse<PollNinJobData>> PollNinJobAsync(
            string jobId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// NIN Lookup: verifies the national identification number of a user. Set
        /// <see cref="NinLookupQuery.Output"/> to <c>pdf</c> to also request a PDF.
        /// <para><c>POST /v3/lookup/nin</c> - https://docs.mono.co/api/lookup/nin</para>
        /// </summary>
        Task<MonoResponse<NinLookupData>> NinLookupAsync(
            NinLookupRequest request,
            NinLookupQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// TIN Lookup: verifies the tax identification number of an entity.
        /// <para><c>POST /v3/lookup/tin</c> - https://docs.mono.co/api/lookup/tin</para>
        /// </summary>
        Task<MonoResponse<TinLookupData>> TinLookupAsync(
            TinLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
