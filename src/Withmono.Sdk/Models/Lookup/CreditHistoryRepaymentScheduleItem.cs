using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One entry of a loan's repayment schedule (<see cref="CreditHistoryLoan.RepaymentSchedule"/>).
    /// </summary>
    public sealed class CreditHistoryRepaymentScheduleItem : MonoModel
    {
        /// <summary>The period of the repayment, as returned by Mono (the documented example uses <c>MM-YYYY</c>).</summary>
        [JsonProperty("date")]
        public string? Date { get; set; }

        /// <summary>The repayment status, e.g. <c>pending</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }
    }
}
