using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// One payout in a Payouts response (<see cref="PayoutsData"/>).
    /// </summary>
    public sealed class PayoutsItem : MonoModel
    {
        /// <summary>The payout id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The id of the business account the payout belongs to.</summary>
        [JsonProperty("business_account")]
        public string? BusinessAccount { get; set; }

        /// <summary>The payout type; Mono's sandbox returns <c>normal</c> (a batched payout) and <c>batch_entry</c> (one entry of a batch).</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The product the payout comes from, e.g. <c>directdebit</c> or <c>directpay</c>; absent on some payouts.</summary>
        [JsonProperty("product")]
        public string? Product { get; set; }

        /// <summary>The payout status, e.g. <c>settled</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The payout amount in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The fee in the same unit as <see cref="Amount"/>; it can carry a fraction, which is kept exactly.</summary>
        [JsonProperty("fee")]
        public decimal? Fee { get; set; }

        /// <summary>The currency code as returned, e.g. <c>ngn</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The payout date, an ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("date")]
        public string? Date { get; set; }

        /// <summary>The id of the settlement bank account.</summary>
        [JsonProperty("bank")]
        public string? Bank { get; set; }

        /// <summary>The message.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }

        /// <summary>The amount refunded, in the same unit as <see cref="Amount"/>.</summary>
        [JsonProperty("refunded_amount")]
        public decimal? RefundedAmount { get; set; }

        /// <summary>The amount due for settlement (the amount less the fee), in the same unit as <see cref="Amount"/>.</summary>
        [JsonProperty("settlement_amount")]
        public decimal? SettlementAmount { get; set; }

        /// <summary>The amount settled, in the same unit as <see cref="Amount"/>; it can carry a fraction, which is kept exactly.</summary>
        [JsonProperty("settled_amount")]
        public decimal? SettledAmount { get; set; }

        /// <summary>The account the payout was settled to.</summary>
        [JsonProperty("settled_account")]
        public PayoutsSettledAccount? SettledAccount { get; set; }

        /// <summary>The payout processor, e.g. <c>providus</c>.</summary>
        [JsonProperty("processor")]
        public string? Processor { get; set; }

        /// <summary>The processor's raw response, a JSON document encoded as a string.</summary>
        [JsonProperty("response")]
        public string? Response { get; set; }

        /// <summary>
        /// How the payout is batched, kept as raw JSON because Mono does not document it. In the sandbox, a <c>normal</c>
        /// payout lists the ids of its entries in <c>entries</c>, and a <c>batch_entry</c> names its parent in <c>batch_payout_id</c>.
        /// </summary>
        [JsonProperty("batch_config")]
        public JToken? BatchConfig { get; set; }

        /// <summary>Payout metadata (e.g. <c>attempts</c>, <c>ready_to_transfer</c>, <c>fee_source</c>), kept as raw JSON.</summary>
        [JsonProperty("meta")]
        public JToken? Meta { get; set; }

        /// <summary>Adjustments applied to the payout, kept as raw JSON because Mono does not document their shape (empty in the sandbox).</summary>
        [JsonProperty("adjustments")]
        public JToken? Adjustments { get; set; }
    }
}
