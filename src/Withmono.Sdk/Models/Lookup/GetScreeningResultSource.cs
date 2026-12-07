using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>result.source</c> of a detailed screening result: where the match came from.
    /// </summary>
    public sealed class GetScreeningResultSource : MonoModel
    {
        [JsonProperty("datasets")]
        public IReadOnlyList<string>? Datasets { get; set; }

        /// <summary>0 to 100 in the documented examples.</summary>
        [JsonProperty("confidence_score")]
        public decimal? ConfidenceScore { get; set; }

        [JsonProperty("matched_on")]
        public IReadOnlyList<string>? MatchedOn { get; set; }

        /// <summary>ISO 8601 timestamp.</summary>
        [JsonProperty("first_seen")]
        public string? FirstSeen { get; set; }

        /// <summary>ISO 8601 timestamp.</summary>
        [JsonProperty("last_seen")]
        public string? LastSeen { get; set; }
    }
}
