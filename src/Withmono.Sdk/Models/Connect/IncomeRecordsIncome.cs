using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>income</c> object of an income record.
    /// </summary>
    public sealed class IncomeRecordsIncome : MonoModel
    {
        /// <summary>The account id.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>The id of the app the record belongs to.</summary>
        [JsonProperty("app")]
        public string? App { get; set; }

        /// <summary>The business id (returned by the sandbox; not in the API reference).</summary>
        [JsonProperty("business")]
        public string? Business { get; set; }

        /// <summary>The account holder's name.</summary>
        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The income summary.</summary>
        [JsonProperty("income_summary")]
        public IncomeRecordsIncomeSummary? IncomeSummary { get; set; }

        /// <summary>The detected income streams.</summary>
        [JsonProperty("income_streams")]
        public IReadOnlyList<IncomeRecordsIncomeStream>? IncomeStreams { get; set; }

        /// <summary>The source type, e.g. <c>BANK</c>.</summary>
        [JsonProperty("income_source_type")]
        public string? IncomeSourceType { get; set; }

        /// <summary>The date of the first transaction considered, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("first_transaction_date")]
        public string? FirstTransactionDate { get; set; }

        /// <summary>The date of the last transaction considered, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("last_transaction_date")]
        public string? LastTransactionDate { get; set; }

        /// <summary>The period assessed, e.g. <c>7 months</c>.</summary>
        [JsonProperty("period")]
        public string? Period { get; set; }

        /// <summary>The number of income streams.</summary>
        [JsonProperty("number_of_income_streams")]
        public int? NumberOfIncomeStreams { get; set; }

        /// <summary>The total income, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("total_income")]
        public decimal? TotalIncome { get; set; }

        /// <summary>The annual income, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("annual_income")]
        public decimal? AnnualIncome { get; set; }

        /// <summary>The monthly income, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("monthly_income")]
        public decimal? MonthlyIncome { get; set; }

        /// <summary>The aggregated monthly average, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("aggregated_monthly_average")]
        public decimal? AggregatedMonthlyAverage { get; set; }

        /// <summary>The aggregated monthly average of regular income, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("aggregated_monthly_average_regular")]
        public decimal? AggregatedMonthlyAverageRegular { get; set; }

        /// <summary>The aggregated monthly average of irregular income, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("aggregated_monthly_average_irregular")]
        public decimal? AggregatedMonthlyAverageIrregular { get; set; }

        /// <summary>The total regular income, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("total_regular_income_amount")]
        public decimal? TotalRegularIncomeAmount { get; set; }

        /// <summary>The total irregular income, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("total_irregular_income_amount")]
        public decimal? TotalIrregularIncomeAmount { get; set; }
    }
}
