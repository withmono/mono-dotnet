using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>risk_breakdown</c> of a screening result: the matched dataset names grouped by risk level.
    /// </summary>
    public sealed class GetScreeningResultRiskBreakdown : MonoModel
    {
        [JsonProperty("high")]
        public IReadOnlyList<string>? High { get; set; }

        [JsonProperty("medium")]
        public IReadOnlyList<string>? Medium { get; set; }

        [JsonProperty("low")]
        public IReadOnlyList<string>? Low { get; set; }
    }
}
