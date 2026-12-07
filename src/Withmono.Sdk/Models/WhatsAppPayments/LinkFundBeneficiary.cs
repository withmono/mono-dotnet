using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>The destination account for funds (<c>fund_beneficiary</c>) of a <see cref="LinkRequest"/>.</summary>
    public sealed class LinkFundBeneficiary : MonoModel
    {
        /// <summary>Required. The name of the account holder.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>Required. The NIP bank code.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }

        /// <summary>Required. The beneficiary's account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }
    }
}
