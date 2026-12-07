using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// One payment in a Fetch all Payments response (<see cref="FetchAllPaymentsData"/>).
    /// </summary>
    public sealed class FetchAllPaymentsPayment : MonoModel
    {
        /// <summary>The payment id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The ids of the instruments (e.g. mandates) used.</summary>
        [JsonProperty("instruments")]
        public IReadOnlyList<string>? Instruments { get; set; }

        /// <summary>The payment channel, e.g. <c>mandate</c>.</summary>
        [JsonProperty("channel")]
        public string? Channel { get; set; }

        /// <summary>The fee in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("fee")]
        public decimal? Fee { get; set; }

        /// <summary>Who bears the fee, e.g. <c>business</c>.</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary>The payment type, e.g. <c>onetime-debit</c> or <c>variable-debit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The payment status: <c>pending</c>, <c>processing</c>, <c>failed</c>, <c>successful</c>, <c>active</c>, <c>cancelled</c> or <c>abandoned</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The amount in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The currency.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The description.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>The reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The account that paid.</summary>
        [JsonProperty("account")]
        public FetchAllPaymentsAccount? Account { get; set; }

        /// <summary>The customer that paid.</summary>
        [JsonProperty("customer")]
        public FetchAllPaymentsCustomer? Customer { get; set; }

        /// <summary>Whether the payment has been refunded.</summary>
        [JsonProperty("refunded")]
        public bool? Refunded { get; set; }

        /// <summary>The names of the rules that flagged the payment; an empty array in the documented example.</summary>
        [JsonProperty("flag_rule_names")]
        public JToken? FlagRuleNames { get; set; }

        /// <summary>The reasons the payment was flagged; an empty array in the documented example.</summary>
        [JsonProperty("flag_reasons")]
        public JToken? FlagReasons { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
