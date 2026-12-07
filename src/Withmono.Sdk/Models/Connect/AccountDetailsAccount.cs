using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>account</c> object of an Account Details response.
    /// </summary>
    public sealed class AccountDetailsAccount : MonoModel
    {
        /// <summary>The account id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The account holder's name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The ISO 4217 currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The balance in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }

        /// <summary>The account type, e.g. <c>SAVINGS</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The last 4 digits of the BVN (Nigeria only).</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>The financial institution.</summary>
        [JsonProperty("institution")]
        public ConnectAccountsInstitution? Institution { get; set; }
    }
}
