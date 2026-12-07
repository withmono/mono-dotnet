using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Averages and monthly sums for one group of transactions in statement insights.
    /// </summary>
    public sealed class EnrichmentRecordsFlowTransactions : MonoModel
    {
        /// <summary>The average amount per month.</summary>
        [JsonProperty("average_per_month")]
        public EnrichmentRecordsAveragePerMonth? AveragePerMonth { get; set; }

        /// <summary>The sum of all amounts for each of the last 12 months. Elided in the docs' example, so kept as raw JSON.</summary>
        [JsonProperty("monthly_sum")]
        public JToken? MonthlySum { get; set; }
    }
}
