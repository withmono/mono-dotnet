using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One loan of a Credit History report (<see cref="CreditHistoryInstitution.History"/>).
    /// </summary>
    public sealed class CreditHistoryLoan : MonoModel
    {
        /// <summary>The date the loan was opened, as returned by Mono (the documented example uses <c>DD-MM-YYYY</c>).</summary>
        [JsonProperty("date_opened")]
        public string? DateOpened { get; set; }

        /// <summary>The opening balance, exactly as returned by Mono (the docs do not state the unit).</summary>
        [JsonProperty("opening_balance")]
        public decimal? OpeningBalance { get; set; }

        /// <summary>The ISO 4217 currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The performance status, e.g. <c>performing</c>.</summary>
        [JsonProperty("performance_status")]
        public string? PerformanceStatus { get; set; }

        /// <summary>The loan tenor, exactly as returned by Mono (the docs do not state the unit).</summary>
        [JsonProperty("tenor")]
        public decimal? Tenor { get; set; }

        /// <summary>The date the loan was closed, as returned by Mono (the documented example uses <c>DD-MM-YYYY</c>).</summary>
        [JsonProperty("closed_date")]
        public string? ClosedDate { get; set; }

        /// <summary>The loan status, e.g. <c>open</c>.</summary>
        [JsonProperty("loan_status")]
        public string? LoanStatus { get; set; }

        /// <summary>The repayment frequency, e.g. <c>monthly</c>.</summary>
        [JsonProperty("repayment_frequency")]
        public string? RepaymentFrequency { get; set; }

        /// <summary>The repayment amount, exactly as returned by Mono (the docs do not state the unit).</summary>
        [JsonProperty("repayment_amount")]
        public decimal? RepaymentAmount { get; set; }

        /// <summary>The repayment schedule.</summary>
        [JsonProperty("repayment_schedule")]
        public IReadOnlyList<CreditHistoryRepaymentScheduleItem>? RepaymentSchedule { get; set; }
    }
}
