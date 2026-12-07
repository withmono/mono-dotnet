using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>average_per_month</c> figures of statement insights, in the unit returned by Mono.
    /// </summary>
    public sealed class EnrichmentRecordsAveragePerMonth : MonoModel
    {
        /// <summary>The monthly average over the last 12 months, in the unit returned by Mono.</summary>
        [JsonProperty("last_12_months")]
        public decimal? Last12Months { get; set; }

        /// <summary>The monthly average since the first transaction, in the unit returned by Mono.</summary>
        [JsonProperty("since_first_transaction")]
        public decimal? SinceFirstTransaction { get; set; }
    }
}
