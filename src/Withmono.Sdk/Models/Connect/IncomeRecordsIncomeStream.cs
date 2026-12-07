using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One income stream of an income record.
    /// </summary>
    public sealed class IncomeRecordsIncomeStream : MonoModel
    {
        /// <summary>The income type, e.g. <c>WAGES</c>.</summary>
        [JsonProperty("income_type")]
        public string? IncomeType { get; set; }

        /// <summary>The frequency, e.g. <c>MONTHLY</c>, <c>VARIABLE</c>.</summary>
        [JsonProperty("frequency")]
        public string? Frequency { get; set; }

        /// <summary>The monthly average amount, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("monthly_average")]
        public decimal? MonthlyAverage { get; set; }

        /// <summary>The average income amount, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("average_income_amount")]
        public decimal? AverageIncomeAmount { get; set; }

        /// <summary>The currency; may be empty.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The stability score between 0 and 1.</summary>
        [JsonProperty("stability")]
        public decimal? Stability { get; set; }

        /// <summary>The date of the first income, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("first_income_date")]
        public string? FirstIncomeDate { get; set; }

        /// <summary>The date of the last income, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("last_income_date")]
        public string? LastIncomeDate { get; set; }

        /// <summary>The last income amount, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("last_income_amount")]
        public decimal? LastIncomeAmount { get; set; }

        /// <summary>The narration of the last income.</summary>
        [JsonProperty("last_income_description")]
        public string? LastIncomeDescription { get; set; }

        /// <summary>The number of periods with income.</summary>
        [JsonProperty("periods_with_income")]
        public int? PeriodsWithIncome { get; set; }

        /// <summary>The number of incomes.</summary>
        [JsonProperty("number_of_incomes")]
        public int? NumberOfIncomes { get; set; }

        /// <summary>The number of months covered.</summary>
        [JsonProperty("number_of_months")]
        public int? NumberOfMonths { get; set; }
    }
}
