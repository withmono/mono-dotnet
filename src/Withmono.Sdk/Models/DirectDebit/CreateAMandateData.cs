using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The <c>data</c> of a Create a Mandate response (<c>CreateAMandateAsync</c> on
    /// <see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource"/>). Covers both documented variants:
    /// E-Mandate (transfer verification, with <see cref="TransferDestinations"/>) and Biometric Verification
    /// (with <see cref="MonoUrl"/>).
    /// </summary>
    public sealed class CreateAMandateData : MonoModel
    {
        /// <summary>The <c>meta</c> sent with the request.</summary>
        [JsonProperty("meta")]
        public JToken? Meta { get; set; }

        /// <summary>The mandate id, e.g. <c>mmc_...</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The mandate status, e.g. <c>initiated</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary><c>emandate</c> or <c>sweep</c>.</summary>
        [JsonProperty("mandate_type")]
        public string? MandateType { get; set; }

        /// <summary><c>variable</c> or <c>fixed</c>.</summary>
        [JsonProperty("debit_type")]
        public string? DebitType { get; set; }

        [JsonProperty("ready_to_debit")]
        public bool? ReadyToDebit { get; set; }

        /// <summary>The verification link for Biometric Verification (<c>selfie_verification</c>).</summary>
        [JsonProperty("mono_url")]
        public string? MonoUrl { get; set; }

        [JsonProperty("nibss_code")]
        public string? NibssCode { get; set; }

        [JsonProperty("approved")]
        public bool? Approved { get; set; }

        [JsonProperty("reference")]
        public string? Reference { get; set; }

        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The bank name.</summary>
        [JsonProperty("bank")]
        public string? Bank { get; set; }

        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The customer id.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        /// <summary>Who pays the fee: <c>customer</c> or <c>business</c>.</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary><c>transfer_verification</c> or <c>selfie_verification</c>.</summary>
        [JsonProperty("verification_method")]
        public string? VerificationMethod { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("live_mode")]
        public bool? LiveMode { get; set; }

        [JsonProperty("start_date")]
        public DateTimeOffset? StartDate { get; set; }

        [JsonProperty("end_date")]
        public DateTimeOffset? EndDate { get; set; }

        [JsonProperty("date")]
        public DateTimeOffset? Date { get; set; }

        [JsonProperty("initial_debit_date")]
        public DateTimeOffset? InitialDebitDate { get; set; }

        /// <summary>The accounts the customer can transfer the authorisation amount to (transfer verification).</summary>
        [JsonProperty("transfer_destinations")]
        public IReadOnlyList<CreateAMandateTransferDestination>? TransferDestinations { get; set; }

        /// <summary>The mandate amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The initial debit amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("initial_debit_amount")]
        public decimal? InitialDebitAmount { get; set; }
    }
}
