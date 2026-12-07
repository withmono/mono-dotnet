using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of an Exchange Token request (<see cref="Withmono.Sdk.Connect.IConnectAuthResource.ExchangeTokenAsync"/>).
    /// </summary>
    public sealed class ExchangeTokenRequest : MonoModel
    {
        /// <summary>Required. The code returned from Mono Connect after a successful enrolment.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
    }
}
