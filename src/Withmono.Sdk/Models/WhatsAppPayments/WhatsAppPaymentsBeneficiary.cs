using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// A beneficiary link between your service and a user's Owo account, as returned by
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.GetAllBeneficiariesAsync"/> and
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.GetBeneficiaryAsync"/>.
    /// </summary>
    public sealed class WhatsAppPaymentsBeneficiary : MonoModel
    {
        /// <summary>The beneficiary id, e.g. <c>ben_TYxCAKx5U6sR</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The beneficiary's nickname.</summary>
        [JsonProperty("nickname")]
        public string? Nickname { get; set; }

        /// <summary>The user's phone number in the 234 format, without the leading +.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The name of the destination account holder.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The destination account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The NIP bank code of the destination account.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }

        /// <summary>The beneficiary type. Documented value: <c>transfer</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }
}
