using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>income_summary</c> object of an income record.
    /// </summary>
    public sealed class IncomeRecordsIncomeSummary : MonoModel
    {
        /// <summary>The total income, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("total_income")]
        public decimal? TotalIncome { get; set; }

        /// <summary>The detected employer; may be empty.</summary>
        [JsonProperty("employer")]
        public string? Employer { get; set; }
    }
}
