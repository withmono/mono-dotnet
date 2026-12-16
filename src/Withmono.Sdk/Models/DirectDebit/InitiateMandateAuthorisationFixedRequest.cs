using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The "Fixed Mandate" body of Initiate Mandate Authorisation
    /// (<c>InitiateMandateAuthorisationAsync</c> on <see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource"/>).
    /// </summary>
    public sealed class InitiateMandateAuthorisationFixedRequest : MonoModel
    {
        /// <summary>Required. The exact amount to debit per transaction, in kobo. Minimum NGN 200 (20000 kobo).</summary>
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

        /// <summary>Required. The type of debit; initialised to <c>fixed</c> for this body.</summary>
        [JsonProperty("debit_type")]
        public string? DebitType { get; set; } = "fixed";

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

        /// <summary>Required. The frequency of the debit: <c>daily</c>, <c>weekly</c>, <c>monthly</c> or <c>yearly</c>; for custom
        /// frequencies use <c>days</c>, <c>weeks</c> or <c>months</c> together with <see cref="Interval"/>.</summary>
        [JsonProperty("frequency")]
        public string? Frequency { get; set; }

        /// <summary>Required when <see cref="Frequency"/> is <c>days</c>, <c>weeks</c> or <c>months</c>. A whole number; documented by Mono as a string.</summary>
        [JsonProperty("interval")]
        public string? Interval { get; set; }

        /// <summary>Required. The number of times (1-6) Mono attempts a debit on a particular debit date.</summary>
        [JsonProperty("retrial_frequency")]
        public int? RetrialFrequency { get; set; }

        /// <summary>Required. The first date to debit the mandate account, e.g. <c>2024-01-25</c>. Must be later than the start date.</summary>
        [JsonProperty("initial_debit_date")]
        public string? InitialDebitDate { get; set; }

        /// <summary>Required. The amount of the first debit, in kobo. Mono's page leaves it untagged, but the API rejects a fixed mandate without it.</summary>
        [JsonProperty("initial_debit_amount")]
        public decimal? InitialDebitAmount { get; set; }

        /// <summary>Required. The number of additional consecutive days (1-10) Mono retries a failed debit after the scheduled date.</summary>
        [JsonProperty("grace_period")]
        public int? GracePeriod { get; set; }

        /// <summary>Required. The amount attempted when a debit fails due to insufficient funds, in kobo.</summary>
        [JsonProperty("minimum_due")]
        public decimal? MinimumDue { get; set; }

        /// <summary>Additional payment information.</summary>
        [JsonProperty("meta")]
        public IDictionary<string, object>? Meta { get; set; }
    }
}
