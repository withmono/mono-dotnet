using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One identification of a Credit History profile (<see cref="CreditHistoryProfile.Identifications"/>).
    /// </summary>
    public sealed class CreditHistoryIdentification : MonoModel
    {
        /// <summary>The identification type, e.g. <c>BVN</c>, <c>NIN</c>, <c>PENCOM</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The identification number; may be an empty string.</summary>
        [JsonProperty("no")]
        public string? No { get; set; }
    }
}
