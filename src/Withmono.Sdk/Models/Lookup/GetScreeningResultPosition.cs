using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One entry of <c>result.positions</c> in a detailed individual screening result.
    /// </summary>
    public sealed class GetScreeningResultPosition : MonoModel
    {
        [JsonProperty("title")]
        public string? Title { get; set; }

        /// <summary>A year (e.g. <c>2020</c>) in the documented example.</summary>
        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        /// <summary>A year (e.g. <c>2024</c>) in the documented example.</summary>
        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        /// <summary>e.g. <c>ended</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }
    }
}
