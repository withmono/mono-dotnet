using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The body of Initiate One-Time Payment
    /// (<see cref="Withmono.Sdk.Payments.IPaymentsResource.InitiateOnetimePaymentAsync"/>).
    /// </summary>
    public sealed class InitiateOnetimePaymentRequest : MonoModel
    {
        /// <summary>Required. The amount in kobo; never converted by the SDK. The minimum is NGN 200 (<c>20000</c> kobo).</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Required. The payment type. Initialised to <c>onetime-debit</c>, the fixed value for this operation.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; } = "onetime-debit";

        /// <summary>The payment method: <c>account</c>, <c>transfer</c> or <c>whatsapp</c>. Mono defaults to <c>account</c>.</summary>
        [JsonProperty("method")]
        public string? Method { get; set; }

        /// <summary>The account id of an already connected account. Can replace <see cref="Institution"/>.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>Required. The payment description, e.g. <c>Shipping fee</c>.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>Required. A unique reference (minimum of 10 characters).</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>A URL, including the protocol, the user is redirected to after a successful or failed payment.</summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }

        /// <summary>The customer making the payment.</summary>
        [JsonProperty("customer")]
        public InitiateOnetimePaymentCustomer? Customer { get; set; }

        /// <summary>The institution to preselect on the payment widget.</summary>
        [JsonProperty("institution")]
        public InitiateOnetimePaymentInstitution? Institution { get; set; }

        /// <summary>Additional payment information; any keys are allowed.</summary>
        [JsonProperty("meta")]
        public IDictionary<string, object>? Meta { get; set; }

        /// <summary>The split configuration when the payout is shared with sub-accounts.</summary>
        [JsonProperty("split")]
        public InitiateOnetimePaymentSplit? Split { get; set; }
    }
}
