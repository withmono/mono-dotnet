using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The body of Debit Account (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.DebitAccountAsync"/>).
    /// </summary>
    public sealed class DebitAccountRequest : MonoModel
    {
        /// <summary>Required. The amount to debit, in kobo, exactly as documented by Mono (never converted).</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Required. A unique reference for this debit. Maximum of 24 characters.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Required. The narration of this debit. Maximum of 100 characters.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>The account the debited amount is settled into (direct to beneficiary). Omit to settle into your payout account.</summary>
        [JsonProperty("beneficiary")]
        public DebitAccountBeneficiary? Beneficiary { get; set; }

        /// <summary>Who pays the fee: <c>customer</c> or <c>business</c> (the default).</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary>Split payment configuration.</summary>
        [JsonProperty("split")]
        public DebitAccountSplit? Split { get; set; }

        /// <summary>Additional information, e.g. <c>internal_note</c>.</summary>
        [JsonProperty("meta")]
        public IDictionary<string, object>? Meta { get; set; }
    }
}
