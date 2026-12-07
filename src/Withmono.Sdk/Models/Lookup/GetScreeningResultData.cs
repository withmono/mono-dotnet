using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Get Screening Result response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupWatchlistResource.GetScreeningResultAsync"/>).
    /// While the screening is processing only <see cref="Id"/>, <see cref="Status"/> and <see cref="Message"/> are set.
    /// </summary>
    public sealed class GetScreeningResultData : MonoModel
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary><c>processing</c> or <c>completed</c> in the documented examples.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>Shown while the screening is still processing.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }

        /// <summary><c>individual</c> or <c>entity</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("match_found")]
        public bool? MatchFound { get; set; }

        /// <summary>0 to 100 in the documented examples.</summary>
        [JsonProperty("match_score")]
        public decimal? MatchScore { get; set; }

        /// <summary>e.g. <c>medium</c>, <c>high</c>.</summary>
        [JsonProperty("risk_level")]
        public string? RiskLevel { get; set; }

        [JsonProperty("risk_reason")]
        public string? RiskReason { get; set; }

        [JsonProperty("risk_breakdown")]
        public GetScreeningResultRiskBreakdown? RiskBreakdown { get; set; }

        /// <summary>URL of the PDF report, exactly as returned by Mono.</summary>
        [JsonProperty("report_url")]
        public string? ReportUrl { get; set; }

        [JsonProperty("matched_fields")]
        public IReadOnlyList<GetScreeningResultMatchedField>? MatchedFields { get; set; }

        /// <summary>Present on detailed results only.</summary>
        [JsonProperty("result")]
        public GetScreeningResultDetails? Result { get; set; }
    }
}
