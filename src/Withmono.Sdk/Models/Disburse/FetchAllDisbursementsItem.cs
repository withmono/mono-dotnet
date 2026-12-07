using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// A disbursement batch in a Fetch All Disbursements response.
    /// </summary>
    public sealed class FetchAllDisbursementsItem : MonoModel
    {
        /// <summary>The disbursement batch id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The disbursement reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The source of the disbursement, e.g. <c>mandate</c>.</summary>
        [JsonProperty("source")]
        public string? Source { get; set; }

        /// <summary>The batch status; documented examples show <c>completed</c> and <c>processing</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The total amount of the batch. Sent and returned exactly as Mono documents it; the SDK never converts, scales or rounds it. The Disburse docs do not name the unit.</summary>
        [JsonProperty("total_amount")]
        public decimal? TotalAmount { get; set; }

        /// <summary>The total fee charged for the batch. Sent and returned exactly as Mono documents it; the SDK never converts, scales or rounds it. The Disburse docs do not name the unit.</summary>
        [JsonProperty("total_fee")]
        public decimal? TotalFee { get; set; }

        /// <summary>ISO 8601 timestamp, exactly as returned.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }
    }
}
