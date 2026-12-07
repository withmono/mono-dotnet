using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The identification numbers of a Mashup Lookup result (<see cref="MashupLookupData.IdentificationNumbers"/>).
    /// </summary>
    public sealed class MashupLookupIdentificationNumbers : MonoModel
    {
        /// <summary>The user's NIN.</summary>
        [JsonProperty("nin")]
        public string? Nin { get; set; }

        /// <summary>The user's BVN.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }
    }
}
