using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The whole body of a Telco Details response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoDetailsAsync"/>); the docs show it without the standard envelope.
    /// </summary>
    public sealed class TelcoDetailsData : MonoModel
    {
        /// <summary>Data status details of the account.</summary>
        [JsonProperty("meta")]
        public TelcoDetailsMeta? Meta { get; set; }

        /// <summary>The telco account.</summary>
        [JsonProperty("account")]
        public TelcoDetailsAccount? Account { get; set; }
    }
}
