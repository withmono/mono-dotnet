using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One OTP verification method offered by an Initiate BVN Lookup response (<see cref="InitiateBvnLookupData.Methods"/>).
    /// </summary>
    public sealed class InitiateBvnLookupMethod : MonoModel
    {
        /// <summary>The method to send in <see cref="VerifyBvnOtpRequest.Method"/>. Mono returns the methods available for this BVN; examples are <c>phone</c>, <c>phone_1</c>, <c>alternate_phone</c> and <c>email</c>.</summary>
        [JsonProperty("method")]
        public string? Method { get; set; }

        /// <summary>A human-readable hint of where the OTP will be sent.</summary>
        [JsonProperty("hint")]
        public string? Hint { get; set; }
    }
}
