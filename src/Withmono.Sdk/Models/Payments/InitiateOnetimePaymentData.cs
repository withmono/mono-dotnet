using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The <c>data</c> of an Initiate One-Time Payment response
    /// (<see cref="Withmono.Sdk.Payments.IPaymentsResource.InitiateOnetimePaymentAsync"/>).
    /// </summary>
    public sealed class InitiateOnetimePaymentData : MonoModel
    {
        /// <summary>The payment session id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The payment link to open for the customer.</summary>
        [JsonProperty("mono_url")]
        public string? MonoUrl { get; set; }

        /// <summary>The payment type, e.g. <c>onetime-debit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The payment method, e.g. <c>account</c> or <c>transfer</c>.</summary>
        [JsonProperty("method")]
        public string? Method { get; set; }

        /// <summary>The amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The description.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>The reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The customer id.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        /// <summary>The institution id.</summary>
        [JsonProperty("institution")]
        public string? Institution { get; set; }

        /// <summary>The auth method.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }

        /// <summary>The redirect url.</summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }

        /// <summary>The additional payment information that was sent.</summary>
        [JsonProperty("meta")]
        public JToken? Meta { get; set; }

        /// <summary>Whether the payment was created with a live key. Mono sends <c>live_mode</c>; the docs' example shows <c>liveMode</c>.</summary>
        [JsonProperty("live_mode")]
        public bool? LiveMode { get; set; }

        /// <summary>The split configuration, when one was sent (shown in the split payments guide).</summary>
        [JsonProperty("split")]
        public InitiateOnetimePaymentSplit? Split { get; set; }
    }
}
