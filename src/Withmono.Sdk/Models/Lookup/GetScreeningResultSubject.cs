using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>result.subject</c> of a detailed individual screening result.
    /// </summary>
    public sealed class GetScreeningResultSubject : MonoModel
    {
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("aliases")]
        public IReadOnlyList<string>? Aliases { get; set; }

        /// <summary>Format <c>yyyy-mm-dd</c> in the documented example.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }

        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>Country codes, with the casing returned by Mono.</summary>
        [JsonProperty("citizenship")]
        public IReadOnlyList<string>? Citizenship { get; set; }

        [JsonProperty("birth_place")]
        public string? BirthPlace { get; set; }

        /// <summary>e.g. <c>pep</c>.</summary>
        [JsonProperty("classification")]
        public string? Classification { get; set; }

        /// <summary>e.g. <c>role.pep</c>, <c>sanction</c>.</summary>
        [JsonProperty("topics")]
        public IReadOnlyList<string>? Topics { get; set; }

        [JsonProperty("notes")]
        public string? Notes { get; set; }
    }
}
