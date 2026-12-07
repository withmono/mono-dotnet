using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// The body of a Link request
    /// (<see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.LinkAsync"/>).
    /// </summary>
    public sealed class LinkRequest : MonoModel
    {
        /// <summary>Required. The user's phone number in the 234 format, without the leading +.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The user's BVN; expected when the user's status is <c>not_found</c> or <c>pending_activation</c>.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>Required. The destination account for funds.</summary>
        [JsonProperty("fund_beneficiary")]
        public LinkFundBeneficiary? FundBeneficiary { get; set; }

        /// <summary>Optional. A fund request to be created immediately upon successful linking.</summary>
        [JsonProperty("fund_request")]
        public LinkFundRequest? FundRequest { get; set; }
    }
}
