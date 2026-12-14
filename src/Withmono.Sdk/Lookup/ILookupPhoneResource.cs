using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Lookup;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Lookup
{
    /// <summary>
    /// Phone number NIN lookup.
    /// </summary>
    /// <remarks>
    /// The documented flow has two steps: <see cref="InitiatePhoneNumberNinLookupAsync"/> sends an OTP to the
    /// phone number and returns <see cref="InitiatePhoneNumberNinLookupData.Reference"/>, which is sent with the
    /// OTP in the body of <see cref="VerifyPhoneNumberNinOtpAsync"/> to retrieve the NIN details. Both steps are
    /// billable, including failed lookups.
    /// </remarks>
    public interface ILookupPhoneResource
    {
        /// <summary>
        /// Initiate Phone Number NIN Lookup: sends an OTP to the phone number and returns the reference to use
        /// with <see cref="VerifyPhoneNumberNinOtpAsync"/>.
        /// <para><c>POST /v3/lookup/phone/initiate</c> - https://docs.mono.co/api/phone/initiate</para>
        /// </summary>
        /// <param name="request">The phone number to send the OTP to.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<InitiatePhoneNumberNinLookupData>> InitiatePhoneNumberNinLookupAsync(
            InitiatePhoneNumberNinLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Phone Number NIN Lookup on the bare <c>/v3/lookup/phone</c> route. Mono lists this operation but
        /// publishes no API reference page for it: the request fields and the response shape are undocumented, so
        /// the body is whatever is put in <see cref="MonoModel.AdditionalProperties"/> of the request and the
        /// response data is returned untyped. The documented flow is
        /// <see cref="InitiatePhoneNumberNinLookupAsync"/> followed by <see cref="VerifyPhoneNumberNinOtpAsync"/>.
        /// <para><c>POST /v3/lookup/phone</c> - no API reference page</para>
        /// </summary>
        /// <param name="request">The request body; its fields are undocumented, so set them through <see cref="MonoModel.AdditionalProperties"/>.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> PhoneNumberNinLookupAsync(
            PhoneNumberNinLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Verify Phone Number NIN OTP: verifies the OTP sent to the user and returns the NIN linked to the phone
        /// number with the NIN holder's identity details.
        /// <para><c>POST /v3/lookup/phone/verify</c> - https://docs.mono.co/api/phone/verify</para>
        /// </summary>
        /// <param name="request">The reference returned by <see cref="InitiatePhoneNumberNinLookupAsync"/> and the OTP the user received.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<VerifyPhoneNumberNinOtpData>> VerifyPhoneNumberNinOtpAsync(
            VerifyPhoneNumberNinOtpRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
