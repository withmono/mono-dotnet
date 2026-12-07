using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// One payment of a payout (<see cref="PayoutTransactionsData"/>).
    /// </summary>
    public sealed class PayoutTransactionsPayment : MonoModel
    {
        /// <summary>The payment id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The payment type, e.g. <c>onetime-debit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The payment status, e.g. <c>successful</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The amount in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The description.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>The currency.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The account that paid.</summary>
        [JsonProperty("account")]
        public PayoutTransactionsAccount? Account { get; set; }

        /// <summary>The customer; null in the documented example.</summary>
        [JsonProperty("customer")]
        public JToken? Customer { get; set; }

        /// <summary>The reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }

        /// <summary>The fee in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("fee")]
        public decimal? Fee { get; set; }
    }
}
