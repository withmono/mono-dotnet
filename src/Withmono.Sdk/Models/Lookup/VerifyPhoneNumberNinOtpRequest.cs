using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a Verify Phone Number NIN OTP request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupPhoneResource.VerifyPhoneNumberNinOtpAsync"/>).
    /// </summary>
    public sealed class VerifyPhoneNumberNinOtpRequest : MonoModel
    {
        /// <summary>Required. The reference returned by &lt;see cref="Withmono.Sdk.Lookup.ILookupPhoneResource.InitiatePhoneNumberNinLookupAsync"/&gt; (&lt;see cref="InitiatePhoneNumberNinLookupData.Reference"/&gt;).</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Required. The one-time password the user received.</summary>
        [JsonProperty("otp")]
        public string? Otp { get; set; }
    }
}
