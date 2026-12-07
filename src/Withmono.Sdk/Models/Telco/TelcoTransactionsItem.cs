using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// One telco transaction: an item of the <c>data</c> of a Telco Transactions response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoTransactionsAsync"/>).
    /// </summary>
    public sealed class TelcoTransactionsItem : MonoModel
    {
        /// <summary>The transaction id (<c>_id</c>).</summary>
        [JsonProperty("_id")]
        public string? Id { get; set; }

        /// <summary>The transaction type: <c>debit</c> or <c>credit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The transaction amount, exactly as returned by Mono (the docs do not state the unit; Mono amounts are generally in minor units).</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The narration, e.g. <c>20GB Monthly Plan</c>.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>The balance after the transaction, exactly as returned by Mono (the docs do not state the unit).</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }

        /// <summary>When the transaction happened (ISO 8601), e.g. <c>2022-07-26T16:20:37.000Z</c>.</summary>
        [JsonProperty("date")]
        public string? Date { get; set; }

        /// <summary>The ISO 4217 currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }
    }
}
