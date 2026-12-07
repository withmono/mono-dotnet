using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The <c>data</c> of a Retrieve a Mandate via Reference response
    /// (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.RetrieveAMandateViaReferenceAsync"/>).
    /// </summary>
    public sealed class RetrieveAMandateViaReferenceData : MonoModel
    {
        /// <summary>The mandate id, e.g. <c>mmc_...</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The mandate status, e.g. <c>approved</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The mandate amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The amount still available to debit on the mandate, in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }

        /// <summary><c>emandate</c> or <c>sweep</c>.</summary>
        [JsonProperty("mandate_type")]
        public string? MandateType { get; set; }

        /// <summary><c>variable</c> or <c>fixed</c>.</summary>
        [JsonProperty("debit_type")]
        public string? DebitType { get; set; }

        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        [JsonProperty("live_mode")]
        public bool? LiveMode { get; set; }

        [JsonProperty("approved")]
        public bool? Approved { get; set; }

        [JsonProperty("ready_to_debit")]
        public bool? ReadyToDebit { get; set; }

        [JsonProperty("nibss_code")]
        public string? NibssCode { get; set; }

        [JsonProperty("institution")]
        public DirectDebitInstitution? Institution { get; set; }

        /// <summary>The customer id.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        [JsonProperty("narration")]
        public string? Narration { get; set; }

        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }

        /// <summary>Who pays the fee: <c>customer</c> or <c>business</c>.</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        [JsonProperty("start_date")]
        public DateTimeOffset? StartDate { get; set; }

        [JsonProperty("end_date")]
        public DateTimeOffset? EndDate { get; set; }

        [JsonProperty("date")]
        public DateTimeOffset? Date { get; set; }

        /// <summary><c>transfer_verification</c> or <c>selfie_verification</c>.</summary>
        [JsonProperty("verification_method")]
        public string? VerificationMethod { get; set; }

        /// <summary>Whether Partial Sweep is enabled (Mono Sweep mandates).</summary>
        [JsonProperty("allow_partial_sweep")]
        public bool? AllowPartialSweep { get; set; }

        /// <summary>Set only on linked Mono Sweep mandates: the id of the primary mandate.</summary>
        [JsonProperty("primary_mandate")]
        public string? PrimaryMandate { get; set; }

        /// <summary>Mono Sweep: the mandates created on the other bank accounts linked to the customer's BVN.</summary>
        [JsonProperty("linked_mandates")]
        public IReadOnlyList<DirectDebitLinkedMandate>? LinkedMandates { get; set; }
    }
}
