using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of an Account Balance response
    /// (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.AccountBalanceAsync"/>).
    /// </summary>
    public sealed class AccountBalanceData : MonoModel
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

        /// <summary>The balance in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }

        /// <summary>The ISO 4217 currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }
    }
}
