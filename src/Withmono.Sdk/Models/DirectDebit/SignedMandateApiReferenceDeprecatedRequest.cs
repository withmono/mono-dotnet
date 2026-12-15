using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The body of the deprecated Signed Mandate operation
    /// (<c>SignedMandateApiReferenceDeprecatedAsync</c> on <see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource"/>).
    /// Mono no longer documents this operation, so the properties are the mandate fields shared by the documented
    /// Create a Mandate bodies; send anything else through <see cref="MonoModel.AdditionalProperties"/>.
    /// </summary>
    public sealed class SignedMandateApiReferenceDeprecatedRequest : MonoModel
    {
        /// <summary>The customer id.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        /// <summary>The mandate type. Mono no longer documents the value for signed mandates.</summary>
        [JsonProperty("mandate_type")]
        public string? MandateType { get; set; }

        /// <summary>The type of debit: <c>variable</c> or <c>fixed</c>.</summary>
        [JsonProperty("debit_type")]
        public string? DebitType { get; set; }

        /// <summary>The mandate amount in kobo.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The unique reference of the mandate.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>The start date of the mandate.</summary>
        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        /// <summary>The end date of the mandate.</summary>
        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        /// <summary>Required by Mono. The signed mandate's signature, base64-encoded.</summary>
        [JsonProperty("signature")]
        public string? Signature { get; set; }

        /// <summary>Additional payment information.</summary>
        [JsonProperty("meta")]
        public IDictionary<string, object>? Meta { get; set; }
    }
}
