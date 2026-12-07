using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The nested, enveloped transactions response of one account (<see cref="GetAllCustomerTransactionsAccountTransactionData"/>).
    /// </summary>
    public sealed class GetAllCustomerTransactionsAccountResult : MonoModel
    {
        /// <summary>The message.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }

        /// <summary>The status of the nested response, e.g. <c>successful</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The page of transactions.</summary>
        [JsonProperty("data")]
        public GetAllCustomerTransactionsAccountPage? Data { get; set; }
    }
}
