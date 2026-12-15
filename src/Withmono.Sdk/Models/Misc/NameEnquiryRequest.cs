using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Misc
{
    /// <summary>
    /// The JSON body of Name enquiry (<see cref="Withmono.Sdk.Misc.IMiscResource.NameEnquiryAsync"/>).
    /// </summary>
    /// <remarks>
    /// <c>POST /v1/misc/verify/account</c> is not in Mono's API reference, so these fields are not documented by
    /// Mono. Send any other field Mono expects through <see cref="MonoModel.AdditionalProperties"/>; each entry is
    /// sent as a top-level field of the JSON body.
    /// </remarks>
    public sealed class NameEnquiryRequest : MonoModel
    {
        /// <summary>The account number to resolve, e.g. <c>0123456789</c>.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The bank code of the account's bank, e.g. <c>058</c>.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }
    }
}
