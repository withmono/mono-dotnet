using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The statement insights of an Enrichment Records record. Amounts are exactly as returned by Mono; the docs do not state their unit.
    /// </summary>
    public sealed class EnrichmentRecordsInsights : MonoModel
    {
        /// <summary>The account id.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>The date of the earliest transaction linked to the account.</summary>
        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        /// <summary>The date of the latest transaction linked to the account.</summary>
        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        /// <summary>The number of days between the first and the last transaction.</summary>
        [JsonProperty("transaction_length")]
        public int? TransactionLength { get; set; }

        /// <summary>The number of transactions linked to the account.</summary>
        [JsonProperty("transaction_count")]
        public int? TransactionCount { get; set; }

        /// <summary>Total credits minus total debits of all transactions, in the unit returned by Mono.</summary>
        [JsonProperty("balance_after_expense")]
        public decimal? BalanceAfterExpense { get; set; }

        /// <summary>The account summary breakdown (opening/closing/average balance, totals, counts). Elided in the docs' example, so kept as raw JSON.</summary>
        [JsonProperty("account_summary")]
        public JToken? AccountSummary { get; set; }

        /// <summary>The activity insights breakdown (including rare findings). Elided in the docs' example, so kept as raw JSON.</summary>
        [JsonProperty("activity_insights")]
        public JToken? ActivityInsights { get; set; }

        /// <summary>The highest debits and credits.</summary>
        [JsonProperty("transaction_details")]
        public EnrichmentRecordsTransactionDetails? TransactionDetails { get; set; }

        /// <summary>Insights over credit transactions.</summary>
        [JsonProperty("inflow")]
        public EnrichmentRecordsFlow? Inflow { get; set; }

        /// <summary>Insights over debit transactions.</summary>
        [JsonProperty("outflow")]
        public EnrichmentRecordsFlow? Outflow { get; set; }

        /// <summary>The clusters of repeat transactions. Elided in the docs' example, so kept as raw JSON.</summary>
        [JsonProperty("recurring_transactions")]
        public JToken? RecurringTransactions { get; set; }
    }
}
