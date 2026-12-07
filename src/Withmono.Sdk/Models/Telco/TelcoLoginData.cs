using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The <c>data</c> of a Telco Login response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoLoginAsync"/>).
    /// </summary>
    public sealed class TelcoLoginData : MonoModel
    {
        /// <summary>The session id to pass as <c>x-session-id</c> to <see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoOtpVerificationAsync"/>.</summary>
        [JsonProperty("session_id")]
        public string? SessionId { get; set; }

        /// <summary>The next step the user must complete.</summary>
        [JsonProperty("result")]
        public TelcoLoginResult? Result { get; set; }
    }
}
