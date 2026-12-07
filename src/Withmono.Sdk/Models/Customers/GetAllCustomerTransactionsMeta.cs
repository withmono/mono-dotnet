using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// Pagination of one account's transactions (<see cref="GetAllCustomerTransactionsAccountPage"/>).
    /// </summary>
    public sealed class GetAllCustomerTransactionsMeta : MonoModel
    {
        /// <summary>The total number of transactions.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }

        /// <summary>The number of pages.</summary>
        [JsonProperty("pages")]
        public long? Pages { get; set; }

        /// <summary>The URL of the previous page, if any.</summary>
        [JsonProperty("previous")]
        public string? Previous { get; set; }

        /// <summary>The URL of the next page, if any.</summary>
        [JsonProperty("next")]
        public string? Next { get; set; }
    }
}
