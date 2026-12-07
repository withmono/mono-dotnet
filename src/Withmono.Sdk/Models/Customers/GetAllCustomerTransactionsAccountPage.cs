using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// A page of one account's transactions with its own pagination (<see cref="GetAllCustomerTransactionsAccountResult"/>).
    /// </summary>
    public sealed class GetAllCustomerTransactionsAccountPage : MonoModel
    {
        /// <summary>The transactions on this page.</summary>
        [JsonProperty("transactions")]
        public IReadOnlyList<GetAllCustomerTransactionsTransaction>? Transactions { get; set; }

        /// <summary>Pagination of this account's transactions.</summary>
        [JsonProperty("meta")]
        public GetAllCustomerTransactionsMeta? Meta { get; set; }
    }
}
