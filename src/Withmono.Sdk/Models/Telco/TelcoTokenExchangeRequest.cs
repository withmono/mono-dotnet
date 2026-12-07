using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The JSON body of Telco Token exchange (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoTokenExchangeAsync"/>).
    /// </summary>
    public sealed class TelcoTokenExchangeRequest : MonoModel
    {
        /// <summary>Required. The code returned by <see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoOtpVerificationAsync"/>.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
    }
}
