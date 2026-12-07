using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The <c>data</c> of a Debit Account response (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.DebitAccountAsync"/>).
    /// </summary>
    public sealed class DebitAccountData : MonoModel
    {
        /// <summary>True when the debit succeeded; false while it is still processing (Partial Sweep).</summary>
        [JsonProperty("success")]
        public bool? Success { get; set; }

        /// <summary>The debit status, e.g. <c>successful</c> or <c>processing</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The debit event, e.g. <c>successful</c> or <c>processing</c>.</summary>
        [JsonProperty("event")]
        public string? Event { get; set; }

        /// <summary>The debited amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The mandate id.</summary>
        [JsonProperty("mandate")]
        public string? Mandate { get; set; }

        /// <summary>The debit reference.</summary>
        [JsonProperty("reference_number")]
        public string? ReferenceNumber { get; set; }

        [JsonProperty("date")]
        public DateTimeOffset? Date { get; set; }

        [JsonProperty("live_mode")]
        public bool? LiveMode { get; set; }

        /// <summary>The fee in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("fee")]
        public decimal? Fee { get; set; }

        /// <summary>Who pays the fee: <c>customer</c> or <c>business</c>.</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>The session id of the payment transaction; not returned while the debit is processing.</summary>
        [JsonProperty("session_id")]
        public string? SessionId { get; set; }

        /// <summary>The debited account.</summary>
        [JsonProperty("account_details")]
        public DirectDebitAccountDetails? AccountDetails { get; set; }

        /// <summary>The account the amount is settled into.</summary>
        [JsonProperty("beneficiary")]
        public DirectDebitAccountDetails? Beneficiary { get; set; }

        /// <summary>The <c>meta</c> sent with the request.</summary>
        [JsonProperty("meta")]
        public JToken? Meta { get; set; }
    }
}
