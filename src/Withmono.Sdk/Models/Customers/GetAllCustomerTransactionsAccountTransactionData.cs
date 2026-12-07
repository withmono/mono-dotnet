using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The outcome of fetching one account's transactions (<see cref="GetAllCustomerTransactionsItem"/>).
    /// </summary>
    public sealed class GetAllCustomerTransactionsAccountTransactionData : MonoModel
    {
        /// <summary>Whether fetching this account's transactions failed.</summary>
        [JsonProperty("errored")]
        public bool? Errored { get; set; }

        /// <summary>The nested transactions response for the account.</summary>
        [JsonProperty("data")]
        public GetAllCustomerTransactionsAccountResult? Data { get; set; }

        /// <summary>The error when <see cref="Errored"/> is true; null in the documented example.</summary>
        [JsonProperty("error")]
        public JToken? Error { get; set; }
    }
}
