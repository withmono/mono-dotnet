using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The JSON body of Telco Login (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoLoginAsync"/>).
    /// </summary>
    public sealed class TelcoLoginRequest : MonoModel
    {
        /// <summary>Required. The user's phone number.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>Required. The user's telco provider. Documented values: <c>airtel</c>, <c>mtn</c>.</summary>
        [JsonProperty("provider")]
        public string? Provider { get; set; }
    }
}
