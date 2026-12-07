using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The <c>data</c> of a Telco OTP verification response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoOtpVerificationAsync"/>).
    /// </summary>
    public sealed class TelcoOtpVerificationData : MonoModel
    {
        /// <summary>The temporary authorisation code to exchange with <see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoTokenExchangeAsync"/>. It expires after 10 minutes.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
    }
}
