using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of an Initiate Phone Number NIN Lookup response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupPhoneResource.InitiatePhoneNumberNinLookupAsync"/>).
    /// </summary>
    public sealed class InitiatePhoneNumberNinLookupData : MonoModel
    {
        /// <summary>The reference of this lookup. Send it as &lt;see cref="VerifyPhoneNumberNinOtpRequest.Reference"/&gt; together with the OTP.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The number of seconds after which the OTP expires.</summary>
        [JsonProperty("expires_in_seconds")]
        public int? ExpiresInSeconds { get; set; }
    }
}
