using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>result.entity</c> of a detailed entity screening result.
    /// </summary>
    public sealed class GetScreeningResultEntity : MonoModel
    {
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("aliases")]
        public IReadOnlyList<string>? Aliases { get; set; }

        [JsonProperty("unique_entity_ids")]
        public IReadOnlyList<string>? UniqueEntityIds { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }

        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>Format <c>yyyy-mm-dd</c> in the documented example.</summary>
        [JsonProperty("incorporation_date")]
        public string? IncorporationDate { get; set; }

        /// <summary>e.g. <c>sanction</c>, <c>debarred</c>.</summary>
        [JsonProperty("topics")]
        public IReadOnlyList<string>? Topics { get; set; }

        /// <summary>e.g. <c>LegalEntity</c>.</summary>
        [JsonProperty("classification")]
        public string? Classification { get; set; }
    }
}
