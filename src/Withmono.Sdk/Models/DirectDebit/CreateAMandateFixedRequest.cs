using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The "Fixed Mandate" body of Create a Mandate
    /// (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.CreateAMandateAsync(CreateAMandateFixedRequest, RequestOptions, System.Threading.CancellationToken)"/>).
    /// </summary>
    public sealed class CreateAMandateFixedRequest : MonoModel
    {
        /// <summary>Required. The customer id.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        /// <summary>Required. The mandate type: <c>emandate</c> or <c>sweep</c>.</summary>
        [JsonProperty("mandate_type")]
        public string? MandateType { get; set; }

        /// <summary>Required. The type of debit; initialised to <c>fixed</c> for this body.</summary>
        [JsonProperty("debit_type")]
        public string? DebitType { get; set; } = "fixed";

        /// <summary>Required. The exact amount to be debited per transaction, in kobo, exactly as documented by Mono (never converted).</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Required. The unique reference of the mandate. Maximum of 24 characters.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Who pays the fee: <c>customer</c> or <c>business</c> (the default).</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary>Required unless <see cref="Account"/> is set. The customer's account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>Required unless <see cref="Account"/> is set. The bank code from Get Banks.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>Required. The description of the mandate.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>Required. The start date of the mandate, as a string in the format Mono documents for this body (e.g. <c>2023-12-15</c>).</summary>
        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        /// <summary>Required. The end date of the mandate, as a string in the format Mono documents for this body (e.g. <c>2024-05-25</c>).</summary>
        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        /// <summary>Required. The frequency of the debit: <c>daily</c>, <c>weekly</c>, <c>monthly</c> or <c>yearly</c>; for custom
        /// frequencies use <c>days</c>, <c>weeks</c> or <c>months</c> together with <see cref="Interval"/>.</summary>
        [JsonProperty("frequency")]
        public string? Frequency { get; set; }

        /// <summary>A whole number (e.g. <c>1</c>, <c>5</c>); only required when the frequency is <c>days</c>, <c>weeks</c> or <c>months</c>.
        /// Documented by Mono as a string.</summary>
        [JsonProperty("interval")]
        public string? Interval { get; set; }

        /// <summary>Required. The number of times (1-6) Mono attempts a debit on a particular debit date.</summary>
        [JsonProperty("retrial_frequency")]
        public int? RetrialFrequency { get; set; }

        /// <summary>The first date to debit the mandate account, e.g. <c>2024-01-25</c>. Must be later than the start date.
        /// Optional. When left out, Mono uses <c>start_date</c> (sandbox, 2026-12-16).</summary>
        [JsonProperty("initial_debit_date")]
        public string? InitialDebitDate { get; set; }

        /// <summary>The initial amount to debit on the initial debit date, in kobo.</summary>
        [JsonProperty("initial_debit_amount")]
        public decimal? InitialDebitAmount { get; set; }

        /// <summary>Required. The number of additional consecutive days (1-10) Mono retries a failed debit after the scheduled date.</summary>
        [JsonProperty("grace_period")]
        public int? GracePeriod { get; set; }

        /// <summary>Required. The amount attempted when a debit fails due to insufficient funds, in kobo.</summary>
        [JsonProperty("minimum_due")]
        public decimal? MinimumDue { get; set; }

        /// <summary>The account id linked through Mono Connect. When set, the account number and bank code are not required.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>Additional payment information.</summary>
        [JsonProperty("meta")]
        public IDictionary<string, object>? Meta { get; set; }
    }
}
