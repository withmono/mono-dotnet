using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// A fund request, as returned by
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.AllFundRequestsAsync"/> and
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.GetFundingRequestByIdAsync"/>.
    /// </summary>
    public sealed class WhatsAppPaymentsFundRequest : MonoModel
    {
        /// <summary>The fund request id, e.g. <c>frq_MwWhzusjSONz</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The user's phone number, as returned by Mono.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The id of the beneficiary the funds go to, e.g. <c>ben_BdLSbLXdx1IN</c>.</summary>
        [JsonProperty("beneficiary")]
        public string? Beneficiary { get; set; }

        /// <summary>The fund request status. Values shown in the docs: <c>pending</c>, <c>completed</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The reference you supplied when creating the fund request.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The fund request type: <c>onetime</c> or <c>recurring</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The description supplied when creating the fund request.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>The payment amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The payment schedule; only present on <c>recurring</c> fund requests.</summary>
        [JsonProperty("schedule")]
        public WhatsAppPaymentsSchedule? Schedule { get; set; }
    }
}
