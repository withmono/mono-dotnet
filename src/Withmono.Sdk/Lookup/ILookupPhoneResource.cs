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
    /// <see cref="PhoneNumberNinLookupAsync"/> does the lookup in one call. To have the customer confirm with an
    /// OTP, use two calls: <see cref="InitiatePhoneNumberNinLookupAsync"/> sends the OTP and returns
    /// <see cref="InitiatePhoneNumberNinLookupData.Reference"/>, then <see cref="VerifyPhoneNumberNinOtpAsync"/>
    /// hands it in. Lookups are billable, including failed ones.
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
        /// <exception cref="System.ArgumentException"><c>phone_number</c> is null.</exception>
        Task<MonoResponse<InitiatePhoneNumberNinLookupData>> InitiatePhoneNumberNinLookupAsync(
            InitiatePhoneNumberNinLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Phone Number NIN Lookup: looks up the NIN linked to a phone number in one call, without an OTP step.
        /// The response data is returned untyped.
        /// <para><c>POST /v3/lookup/phone</c> - https://docs.mono.co/api/phone</para>
        /// </summary>
        /// <param name="request">The phone number to look up.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        /// <exception cref="System.ArgumentException"><c>phone_number</c> is null.</exception>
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
        /// <exception cref="System.ArgumentException">A required field (<c>reference</c>, <c>otp</c>) is null.</exception>
        Task<MonoResponse<VerifyPhoneNumberNinOtpData>> VerifyPhoneNumberNinOtpAsync(
            VerifyPhoneNumberNinOtpRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
