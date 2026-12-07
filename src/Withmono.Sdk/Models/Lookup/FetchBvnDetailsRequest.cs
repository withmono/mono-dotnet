using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a Fetch BVN Details request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupBvnResource.FetchBvnDetailsAsync"/>).
    /// </summary>
    public sealed class FetchBvnDetailsRequest : MonoModel
    {
        /// <summary>Required. The OTP the user received after &lt;see cref="Withmono.Sdk.Lookup.ILookupBvnResource.VerifyBvnOtpAsync"/&gt;.</summary>
        [JsonProperty("otp")]
        public string? Otp { get; set; }
    }
}
