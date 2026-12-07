using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// One entry of the <c>distribution</c> array of an Add Distributions to Batch request.
    /// </summary>
    public sealed class AddDistributionsToBatchDistribution : MonoModel
    {
        /// <summary>Required. The recipient's account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>Required. The recipient's bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>Optional. The email of the recipient.</summary>
        [JsonProperty("recipient_email")]
        public string? RecipientEmail { get; set; }

        /// <summary>Required. The amount to be disbursed to this recipient. Sent and returned exactly as Mono documents it; the SDK never converts, scales or rounds it. The Disburse docs do not name the unit.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Optional. A narration for the transfer.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>Optional. A unique reference for the individual distribution.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }
    }
}
