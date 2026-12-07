using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The "Variable Mandate" body of Create a Mandate
    /// (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.CreateAMandateAsync(CreateAMandateVariableRequest, RequestOptions, System.Threading.CancellationToken)"/>).
    /// </summary>
    public sealed class CreateAMandateVariableRequest : MonoModel
    {
        /// <summary>Required. The customer id.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        /// <summary>Required. The mandate type: <c>emandate</c> or <c>sweep</c>.</summary>
        [JsonProperty("mandate_type")]
        public string? MandateType { get; set; }

        /// <summary>Required. The type of debit; initialised to <c>variable</c> for this body.</summary>
        [JsonProperty("debit_type")]
        public string? DebitType { get; set; } = "variable";

        /// <summary>Required. The total amount to be debited during the lifecycle of the mandate, in kobo, exactly as documented by Mono (never converted).</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Required. The unique reference of the mandate. Maximum of 24 characters.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Who pays the fee: <c>customer</c> or <c>business</c> (the default).</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary>Required. The customer's account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>Required. The bank code from Get Banks.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>Required. The description of the mandate.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>Required. The start date of the mandate, as a string in the format Mono documents for this body (e.g. <c>20-12-2025</c>).</summary>
        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        /// <summary>Required. The end date of the mandate, as a string in the format Mono documents for this body (e.g. <c>20-12-2025</c>).</summary>
        [JsonProperty("end_date")]
        public string? EndDate { get; set; }

        /// <summary>Additional payment information.</summary>
        [JsonProperty("meta")]
        public IDictionary<string, object>? Meta { get; set; }

        /// <summary><c>transfer_verification</c> (the default: the response carries <c>transfer_destinations</c>) or
        /// <c>selfie_verification</c> (Biometric Verification: the response carries a <c>mono_url</c>).</summary>
        [JsonProperty("verification_method")]
        public string? VerificationMethod { get; set; }
    }
}
