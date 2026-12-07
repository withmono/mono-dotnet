using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>inflow</c> or <c>outflow</c> section of statement insights.
    /// </summary>
    public sealed class EnrichmentRecordsFlow : MonoModel
    {
        /// <summary>Considers all transactions, repeated or not.</summary>
        [JsonProperty("all_transaction")]
        public EnrichmentRecordsFlowTransactions? AllTransaction { get; set; }

        /// <summary>Considers repeated transactions only.</summary>
        [JsonProperty("repeat_transactions")]
        public EnrichmentRecordsFlowTransactions? RepeatTransactions { get; set; }
    }
}
