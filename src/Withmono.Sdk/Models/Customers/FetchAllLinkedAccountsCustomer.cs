using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The customer of a linked account (<see cref="FetchAllLinkedAccountsItem"/>).
    /// </summary>
    public sealed class FetchAllLinkedAccountsCustomer : MonoModel
    {
        /// <summary>The customer id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The email.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }
    }
}
