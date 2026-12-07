using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of Submit Screening
    /// (<see cref="Withmono.Sdk.Lookup.ILookupWatchlistResource.SubmitScreeningAsync"/>).
    /// </summary>
    public sealed class SubmitScreeningRequest : MonoModel
    {
        /// <summary>Required. <c>individual</c> or <c>entity</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>Required. The full name of the individual or entity.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>Required for an individual. Format <c>yyyy-mm-dd</c>.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }

        /// <summary>Required for an individual.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>Optional identifier for an individual.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>Required for an entity: its registered or primary address.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>Required. Two-letter country code, e.g. <c>ng</c>.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }
    }
}
