using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The JSON body of Create Scheduled Disbursement (<c>POST /v3/payments/disburse/disbursements</c>).
    /// </summary>
    public sealed class CreateScheduledDisbursementRequest : MonoModel
    {
        /// <summary>Required. A unique reference for the disbursement, at most 30 characters.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Required. Where the money comes from: <c>mandate</c> or <c>wallet</c>.</summary>
        [JsonProperty("source")]
        public string? Source { get; set; }

        /// <summary>Required. The id of the source account for the disbursement.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>Required. The type of disbursement. Initialised to <c>scheduled</c>, the value this operation documents.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; } = "scheduled";

        /// <summary>Required. The total amount to be disbursed. Sent and returned exactly as Mono documents it; the SDK never converts, scales or rounds it. The Disburse docs do not name the unit.</summary>
        [JsonProperty("total_amount")]
        public decimal? TotalAmount { get; set; }

        /// <summary>Optional. A description of the disbursement.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>Optional. The recipient distribution objects.</summary>
        [JsonProperty("distribution")]
        public IList<CreateScheduledDisbursementDistribution>? Distribution { get; set; }
    }
}
