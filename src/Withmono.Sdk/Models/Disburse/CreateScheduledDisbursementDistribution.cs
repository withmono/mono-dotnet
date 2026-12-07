using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// One recipient in the <c>distribution</c> array of a Create Scheduled Disbursement request.
    /// </summary>
    public sealed class CreateScheduledDisbursementDistribution : MonoModel
    {
        /// <summary>Required. A unique reference for the individual distribution.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Optional. The email of the recipient.</summary>
        [JsonProperty("recipient_email")]
        public string? RecipientEmail { get; set; }

        /// <summary>Required. The recipient's bank account details.</summary>
        [JsonProperty("account")]
        public DisburseRecipientAccount? Account { get; set; }

        /// <summary>Required. The amount to be disbursed to this recipient. Sent and returned exactly as Mono documents it; the SDK never converts, scales or rounds it. The Disburse docs do not name the unit.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Optional. A narration for the transfer.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }
    }
}
