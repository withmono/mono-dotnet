using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// One transaction of a customer's account (<see cref="GetAllCustomerTransactionsAccountPage"/>).
    /// </summary>
    public sealed class GetAllCustomerTransactionsTransaction : MonoModel
    {
        /// <summary>The transaction id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The transaction type: <c>credit</c> or <c>debit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The amount in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The narration.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>The transaction date, an ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("date")]
        public string? Date { get; set; }

        /// <summary>The balance after the transaction, in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }

        /// <summary>The transaction category; null in the documented example.</summary>
        [JsonProperty("category")]
        public JToken? Category { get; set; }
    }
}
