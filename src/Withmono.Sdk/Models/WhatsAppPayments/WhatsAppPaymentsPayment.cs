using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// A payment made against a fund request, as returned by
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.AllFundRequestPaymentsAsync"/> and
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.GetASpecificPaymentDetailAsync"/>.
    /// </summary>
    public sealed class WhatsAppPaymentsPayment : MonoModel
    {
        /// <summary>The payment id, e.g. <c>tx_vPEHQYDLZkRI</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The payment reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The id of the parent fund request, e.g. <c>frq_cC2qG3bGLjit</c>.</summary>
        [JsonProperty("fund_request")]
        public string? FundRequest { get; set; }

        /// <summary>The payment status. Value shown in the docs: <c>successful</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>A message describing the payment outcome.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }

        /// <summary>The payment amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>When the payment was processed (ISO 8601, as returned by Mono).</summary>
        [JsonProperty("processed_at")]
        public string? ProcessedAt { get; set; }

        /// <summary>
        /// The transfer session id. Only shown in the docs on the single-payment response
        /// (<see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.GetASpecificPaymentDetailAsync"/>).
        /// </summary>
        [JsonProperty("session_id")]
        public string? SessionId { get; set; }
    }
}
