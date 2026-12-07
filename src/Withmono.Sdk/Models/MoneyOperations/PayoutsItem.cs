using Newtonsoft.Json;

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
    }
}
