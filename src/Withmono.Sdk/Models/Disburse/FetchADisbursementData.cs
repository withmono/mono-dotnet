using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Fetch a Disbursement response (same shape for scheduled and instant batches).
    /// </summary>
    public sealed class FetchADisbursementData : MonoModel
    {
        /// <summary>The disbursement batch id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The disbursement reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The batch status; documented examples show <c>initiated</c> and <c>completed</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The disbursement description.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>The disbursement type: <c>scheduled</c> or <c>instant</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The total amount of the batch. Sent and returned exactly as Mono documents it; the SDK never converts, scales or rounds it. The Disburse docs do not name the unit.</summary>
        [JsonProperty("total_amount")]
        public decimal? TotalAmount { get; set; }

        /// <summary>The number of distributions in the batch.</summary>
        [JsonProperty("distributions_count")]
        public int? DistributionsCount { get; set; }

        /// <summary>Who approved the batch.</summary>
        [JsonProperty("approved_by")]
        public string? ApprovedBy { get; set; }

        /// <summary>ISO 8601 timestamp, exactly as returned.</summary>
        [JsonProperty("approval_date")]
        public string? ApprovalDate { get; set; }

        /// <summary>The total number of records.</summary>
        [JsonProperty("total_records_count")]
        public int? TotalRecordsCount { get; set; }

        /// <summary>The total amount successfully disbursed. Mono returns this as a JSON string (e.g. <c>"500000"</c>), kept verbatim; never converted.</summary>
        [JsonProperty("total_successful_amount")]
        public string? TotalSuccessfulAmount { get; set; }

        /// <summary>The number of successful transactions.</summary>
        [JsonProperty("successful_transactions_count")]
        public int? SuccessfulTransactionsCount { get; set; }

        /// <summary>The total amount that failed. Mono returns this as a JSON string (e.g. <c>"0"</c>), kept verbatim; never converted.</summary>
        [JsonProperty("total_failed_amount")]
        public string? TotalFailedAmount { get; set; }

        /// <summary>The number of failed transactions.</summary>
        [JsonProperty("failed_transactions_count")]
        public int? FailedTransactionsCount { get; set; }

        /// <summary>ISO 8601 timestamp, exactly as returned.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>ISO 8601 timestamp, exactly as returned.</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
