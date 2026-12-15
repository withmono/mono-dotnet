using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Fetch a Single Distribution response.
    /// </summary>
    public sealed class FetchASingleDistributionData : MonoModel
    {
        /// <summary>The distribution id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The id of the batch the distribution belongs to.</summary>
        [JsonProperty("batch_id")]
        public string? BatchId { get; set; }

        /// <summary>The distribution reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The recipient's account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The recipient's bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The amount disbursed to this recipient. Sent and returned exactly as Mono documents it; the SDK never converts, scales or rounds it. The Disburse docs do not name the unit.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The transfer narration.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>The distribution status; the documented example shows <c>completed</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The email of the recipient.</summary>
        [JsonProperty("recipient_email")]
        public string? RecipientEmail { get; set; }

        /// <summary>The NIP session id of the transfer; null until the transfer is processed. Returned by Mono's sandbox but not in the documented example.</summary>
        [JsonProperty("session_id")]
        public string? SessionId { get; set; }
    }
}
