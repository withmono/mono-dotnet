using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The residence information of a Mashup Lookup result (<see cref="MashupLookupData.ResidenceInformation"/>).
    /// </summary>
    public sealed class MashupLookupResidenceInformation : MonoModel
    {
        /// <summary>The residence address.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>The residence town.</summary>
        [JsonProperty("town")]
        public string? Town { get; set; }

        /// <summary>The residence local government area.</summary>
        [JsonProperty("lga")]
        public string? Lga { get; set; }

        /// <summary>The residence state.</summary>
        [JsonProperty("state")]
        public string? State { get; set; }

        /// <summary>The residence status, e.g. <c>Birth</c>.</summary>
        [JsonProperty("residence_status")]
        public string? ResidenceStatus { get; set; }
    }
}
