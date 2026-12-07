using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// One debit in a Fetch All Debits for a Mandate response (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.FetchAllDebitsForAMandateAsync"/>).
    /// </summary>
    public sealed class FetchAllDebitsForAMandateItem : MonoModel
    {
        /// <summary>The debit amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The fee in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("fee")]
        public decimal? Fee { get; set; }

        /// <summary>Who pays the fee: <c>customer</c> or <c>business</c>.</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary>The ISO 4217 currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The debit type, e.g. <c>variable-debit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The debit status, e.g. <c>successful</c>, <c>failed</c> or <c>processing</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The payment channel, e.g. <c>mandate</c>.</summary>
        [JsonProperty("channel")]
        public string? Channel { get; set; }

        /// <summary>The mandate id.</summary>
        [JsonProperty("mandate")]
        public string? Mandate { get; set; }

        /// <summary>The debit reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        [JsonProperty("narration")]
        public string? Narration { get; set; }

        [JsonProperty("live_mode")]
        public bool? LiveMode { get; set; }

        /// <summary>The id of the app that made the debit.</summary>
        [JsonProperty("app")]
        public string? App { get; set; }

        [JsonProperty("refunded")]
        public bool? Refunded { get; set; }

        [JsonProperty("date")]
        public DateTimeOffset? Date { get; set; }

        /// <summary>The beneficiary of the debit; an empty object in every documented example.</summary>
        [JsonProperty("beneficiary")]
        public JToken? Beneficiary { get; set; }
    }
}
