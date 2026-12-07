using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// A transaction in a Transactions response (<see cref="Withmono.Sdk.Connect.IConnectTransactionsResource.TransactionsAsync"/>).
    /// </summary>
    public sealed class TransactionsItem : MonoModel
    {
        /// <summary>The transaction id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The transaction description.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>The amount in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The transaction type: <c>debit</c> or <c>credit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The balance after the transaction in the currency's minor unit (kobo for NGN), exactly as returned by Mono; may be null.</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }

        /// <summary>When the transaction happened (ISO 8601).</summary>
        [JsonProperty("date")]
        public string? Date { get; set; }

        /// <summary>The transaction category, e.g. <c>bank_charges</c>, <c>unknown</c>; may be null.</summary>
        [JsonProperty("category")]
        public string? Category { get; set; }
    }
}
