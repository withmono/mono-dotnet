using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// The optional initial fund request (<c>fund_request</c>) of a <see cref="LinkRequest"/>. The reference
    /// page documents it only through its example; the fields mirror the fund request operations.
    /// </summary>
    public sealed class LinkFundRequest : MonoModel
    {
        /// <summary>A unique alphanumeric string (8-32 characters) identifying the fund request.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>A brief description of the payment.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>The payment amount in kobo. It is sent exactly as given.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The type of fund request: <c>onetime</c> or <c>recurring</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The payment schedule, for a <c>recurring</c> fund request.</summary>
        [JsonProperty("schedule")]
        public WhatsAppPaymentsSchedule? Schedule { get; set; }
    }
}
