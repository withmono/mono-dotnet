using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The JSON body of Update Distribution In Batch: the distribution's updated fields, sent at the top level of the
    /// body. Only the properties that are set are sent.
    /// </summary>
    /// <remarks>
    /// The docs show the fields wrapped in a <c>distribution</c> array, but Mono's sandbox rejects that wrapper with
    /// <c>property distribution should not exist</c> and expects the fields directly in the body, which is what the SDK sends.
    /// </remarks>
    public sealed class UpdateDistributionInBatchRequest : MonoModel
    {
        /// <summary>Optional. The recipient's account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>Optional. The recipient's bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>Optional. The email of the recipient.</summary>
        [JsonProperty("recipient_email")]
        public string? RecipientEmail { get; set; }

        /// <summary>Optional. The amount to be disbursed to this recipient. Sent and returned exactly as Mono documents it; the SDK never converts, scales or rounds it. The Disburse docs do not name the unit.</summary>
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
