using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>transaction_details</c> of statement insights.
    /// </summary>
    public sealed class EnrichmentRecordsTransactionDetails : MonoModel
    {
        /// <summary>The top highest debits (amount and date). Elided in the docs' example, so kept as raw JSON.</summary>
        [JsonProperty("highest_debits")]
        public JToken? HighestDebits { get; set; }

        /// <summary>The top highest credits (amount and date). Elided in the docs' example, so kept as raw JSON.</summary>
        [JsonProperty("highest_credits")]
        public JToken? HighestCredits { get; set; }
    }
}
