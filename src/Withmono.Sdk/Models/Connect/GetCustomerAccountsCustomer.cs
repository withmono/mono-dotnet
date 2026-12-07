using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>customer</c> object of an account returned by Get Customer Accounts.
    /// </summary>
    public sealed class GetCustomerAccountsCustomer : MonoModel
    {
        /// <summary>The customer id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The customer name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
    }
}
