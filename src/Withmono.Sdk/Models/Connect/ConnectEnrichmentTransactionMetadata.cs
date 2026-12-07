using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The metadata Mono derived for one enriched transaction. Mono returns <c>N/A</c> for values it could not derive.
    /// </summary>
    public sealed class ConnectEnrichmentTransactionMetadata : MonoModel
    {
        /// <summary>The transaction category, e.g. <c>transfer</c> or <c>bank_charge</c>.</summary>
        [JsonProperty("category")]
        public string? Category { get; set; }

        /// <summary>The transaction channel.</summary>
        [JsonProperty("channel")]
        public string? Channel { get; set; }

        /// <summary>The payee.</summary>
        [JsonProperty("payee")]
        public string? Payee { get; set; }

        /// <summary>The payment method.</summary>
        [JsonProperty("payment_method")]
        public string? PaymentMethod { get; set; }

        /// <summary>The reference number found in the narration.</summary>
        [JsonProperty("ref_num")]
        public string? RefNum { get; set; }

        /// <summary>The payment processor.</summary>
        [JsonProperty("payment_processor")]
        public string? PaymentProcessor { get; set; }

        /// <summary>The location.</summary>
        [JsonProperty("location")]
        public string? Location { get; set; }

        /// <summary>The reason for the transaction, e.g. <c>vat</c>.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
    }
}
