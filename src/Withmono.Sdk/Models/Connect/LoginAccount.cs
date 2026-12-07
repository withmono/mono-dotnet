using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One account to choose from in a Login response with multiple accounts.
    /// </summary>
    public sealed class LoginAccount : MonoModel
    {
        /// <summary>The account number. Send it as <c>accountNumber</c> with Commit Session.</summary>
        [JsonProperty("accountNumber")]
        public string? AccountNumber { get; set; }

        /// <summary>The account name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account type, e.g. <c>SAVINGS_ACCOUNT</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The ISO 4217 currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The account status, e.g. <c>active</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The balance exactly as returned by Mono; the docs do not state the unit.</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }
    }
}
