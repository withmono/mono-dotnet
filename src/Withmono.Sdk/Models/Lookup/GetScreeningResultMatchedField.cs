using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One entry of <c>matched_fields</c> in a screening result.
    /// </summary>
    public sealed class GetScreeningResultMatchedField : MonoModel
    {
        /// <summary>The submitted field that matched, e.g. <c>name</c>, <c>date_of_birth</c>.</summary>
        [JsonProperty("input_field")]
        public string? InputField { get; set; }

        [JsonProperty("input_value")]
        public string? InputValue { get; set; }

        [JsonProperty("matched_value")]
        public string? MatchedValue { get; set; }

        /// <summary>Confidence of the match, 0 to 100 in the documented examples.</summary>
        [JsonProperty("confidence_score")]
        public decimal? ConfidenceScore { get; set; }
    }
}
