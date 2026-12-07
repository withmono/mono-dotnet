using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// The body of an Initiate One Time Fund Request call
    /// (<see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.InitiateOneTimeFundRequestAsync"/>).
    /// </summary>
    public sealed class InitiateOneTimeFundRequestRequest : MonoModel
    {
        /// <summary>Required. The user's phone number in the 234 format, without the leading +.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>Required. A unique alphanumeric string (8-32 characters) you provide to identify this request.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>A brief description of the payment (the integration guide marks it required).</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>Required. The payment amount in kobo. It is sent exactly as given.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Required. The currency code, i.e. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>Required. The type of fund request; initialised to <c>onetime</c> for this operation.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; } = "onetime";
    }
}
