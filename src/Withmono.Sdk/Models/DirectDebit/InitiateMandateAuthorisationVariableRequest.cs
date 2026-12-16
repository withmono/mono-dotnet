using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The "Variable Mandate" body of Initiate Mandate Authorisation
    /// (<c>InitiateMandateAuthorisationAsync</c> on <see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource"/>).
    /// </summary>
    public sealed class InitiateMandateAuthorisationVariableRequest : MonoModel
    {
        /// <summary>Required. The total amount to collect over the mandate period, in kobo. Minimum NGN 200 (20000 kobo).</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Required. Initialised to <c>recurring-debit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; } = "recurring-debit";

        /// <summary>Required. Initialised to <c>mandate</c>.</summary>
        [JsonProperty("method")]
        public string? Method { get; set; } = "mandate";

        /// <summary>Required. The mandate type: <c>emandate</c> or <c>sweep</c>.</summary>
        [JsonProperty("mandate_type")]
        public string? MandateType { get; set; }

        /// <summary>Required. The type of debit; initialised to <c>variable</c> for this body.</summary>
        [JsonProperty("debit_type")]
        public string? DebitType { get; set; } = "variable";

        /// <summary>Set to true to enable Partial Sweep. Only applies to <c>sweep</c> mandates with a <c>variable</c> debit type.</summary>
        [JsonProperty("allow_partial_sweep")]
        public bool? AllowPartialSweep { get; set; }

        /// <summary>The customer's account number. With the bank code, skips the bank account selection step.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The bank code from Get Banks.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>Required. E.g. <c>Shipping fee</c>.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>Required. A unique reference (10 to 24 characters).</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Required. The customer the mandate is for.</summary>
        [JsonProperty("customer")]
        public InitiateMandateAuthorisationCustomer? Customer { get; set; }

        /// <summary>A URL (including <c>https://</c>) your user is redirected to after a successful or failed authorisation.</summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }

        /// <summary>Who pays the fee: <c>customer</c> or <c>business</c> (the default).</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary>Mono Sweep only: the maximum number of linked accounts to set up mandates on, excluding the primary account (minimum 3).</summary>
        [JsonProperty("max_linked_accounts")]
        public int? MaxLinkedAccounts { get; set; }

        /// <summary>How the customer authorises the mandate. Pass <c>selfie_verification</c> to authorise by selfie instead of the NGN 50 transfer.</summary>
        [JsonProperty("verification_method")]
        public string? VerificationMethod { get; set; }

        /// <summary>Required. The start date of the mandate, formatted <c>yyyy-MM-dd</c>, e.g. <c>2023-12-15</c>.</summary>
        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        /// <summary>Required. The end date of the mandate, formatted <c>yyyy-MM-dd</c>, e.g. <c>2024-05-25</c>.</summary>
        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        /// <summary>Additional payment information.</summary>
        [JsonProperty("meta")]
        public IDictionary<string, object>? Meta { get; set; }
    }
}
