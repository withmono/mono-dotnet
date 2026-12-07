using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The account of a payout payment (<see cref="PayoutTransactionsPayment"/>).
    /// </summary>
    public sealed class PayoutTransactionsAccount : MonoModel
    {
        /// <summary>The account id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The institution of the account.</summary>
        [JsonProperty("institution")]
        public PayoutTransactionsInstitution? Institution { get; set; }

        /// <summary>The name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The currency.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
