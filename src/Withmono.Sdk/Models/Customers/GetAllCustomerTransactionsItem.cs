using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// One account's transactions in a Get all Customer Transactions response
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.GetAllCustomerTransactionsAsync"/>).
    /// </summary>
    public sealed class GetAllCustomerTransactionsItem : MonoModel
    {
        /// <summary>The account id.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>The account name.</summary>
        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        /// <summary>The bank name.</summary>
        [JsonProperty("bank")]
        public string? Bank { get; set; }

        /// <summary>The outcome of fetching this account's transactions.</summary>
        [JsonProperty("account_transaction_data")]
        public GetAllCustomerTransactionsAccountTransactionData? AccountTransactionData { get; set; }
    }
}
