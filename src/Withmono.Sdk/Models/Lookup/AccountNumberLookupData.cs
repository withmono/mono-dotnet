using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Account Number Lookup response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.AccountNumberLookupAsync"/>).
    /// </summary>
    public sealed class AccountNumberLookupData : MonoModel
    {
        /// <summary>The account holder's name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account number that was looked up.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The (masked) BVN attached to the account; null when Mono does not return it.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>The bank that holds the account.</summary>
        [JsonProperty("bank")]
        public AccountNumberLookupBank? Bank { get; set; }
    }
}
