using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// The schedule of a recurring fund request, used both when creating one and in fund request responses.
    /// </summary>
    public sealed class WhatsAppPaymentsSchedule : MonoModel
    {
        /// <summary>Required on requests. The frequency of payments: <c>day</c>, <c>week</c>, <c>month</c> or <c>year</c>.</summary>
        [JsonProperty("period")]
        public string? Period { get; set; }

        /// <summary>
        /// Required on requests. The interval of the frequency (a period of <c>month</c> with an interval of 2
        /// means every 2 months). Must be at least 1.
        /// </summary>
        [JsonProperty("interval")]
        public int? Interval { get; set; }

        /// <summary>
        /// Required on requests. The date of the first payment; must be in the future. The docs show both
        /// <c>2026-01-01</c> and ISO 8601 timestamps (<c>2025-07-27T14:13:08.014Z</c>); the value is sent and
        /// returned as-is.
        /// </summary>
        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        /// <summary>
        /// The date the schedule ends, in the same formats as <see cref="StartDate"/>. Must be after the start
        /// date; Mono defaults it to 10 years from the start date.
        /// </summary>
        [JsonProperty("end_date")]
        public string? EndDate { get; set; }
    }
}
