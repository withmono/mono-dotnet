using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a Account Number Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.AccountNumberLookupAsync"/>).
    /// </summary>
    public sealed class AccountNumberLookupRequest : MonoModel
    {
        /// <summary>Required. The NIP code of the account's bank, as returned by the Banks Listing (NIP) operation.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }

        /// <summary>Required. The account number to look up.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }
    }
}
