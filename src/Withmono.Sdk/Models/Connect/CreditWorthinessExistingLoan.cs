using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// A custom credit history record in the <c>existing_loans</c> array of a Credit Worthiness request.
    /// </summary>
    public sealed class CreditWorthinessExistingLoan : MonoModel
    {
        /// <summary>The loan tenor, e.g. <c>10</c>.</summary>
        [JsonProperty("tenor")]
        public int? Tenor { get; set; }

        /// <summary>The date the loan was opened, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("date_opened")]
        public string? DateOpened { get; set; }

        /// <summary>The date the loan was closed, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("closed_date")]
        public string? ClosedDate { get; set; }

        /// <summary>The lending institution's name.</summary>
        [JsonProperty("institution")]
        public string? Institution { get; set; }

        /// <summary>The loan currency, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The repayment amount in kobo.</summary>
        [JsonProperty("repayment_amount")]
        public decimal? RepaymentAmount { get; set; }

        /// <summary>The opening balance in kobo.</summary>
        [JsonProperty("opening_balance")]
        public decimal? OpeningBalance { get; set; }

        /// <summary>Repayment history: objects keyed by month (<c>MM-yyyy</c>) with values such as <c>paid</c> or <c>failed</c>.</summary>
        [JsonProperty("repayment_schedule")]
        public IList<IDictionary<string, string>>? RepaymentSchedule { get; set; }
    }
}
