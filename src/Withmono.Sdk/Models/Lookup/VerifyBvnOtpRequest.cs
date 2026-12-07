using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a Verify BVN OTP request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupBvnResource.VerifyBvnOtpAsync"/>).
    /// </summary>
    public sealed class VerifyBvnOtpRequest : MonoModel
    {
        /// <summary>Required. The verification method: <c>phone</c> (primary phone number), <c>phone_1</c> (secondary phone number), <c>alternate_phone</c> (a phone number that is not on file) or <c>email</c>.</summary>
        [JsonProperty("method")]
        public string? Method { get; set; }

        /// <summary>An alternative phone number that is not on file, for the <c>alternate_phone</c> method. The API reference marks it required; the changelog introduces it for <c>alternate_phone</c> only, so the SDK does not enforce it.</summary>
        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }
    }
}
