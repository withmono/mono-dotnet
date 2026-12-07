using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The JSON body of Telco OTP verification (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoOtpVerificationAsync"/>).
    /// </summary>
    public sealed class TelcoOtpVerificationRequest : MonoModel
    {
        /// <summary>Required. The OTP sent to the user's device.</summary>
        [JsonProperty("otp")]
        public string? Otp { get; set; }
    }
}
