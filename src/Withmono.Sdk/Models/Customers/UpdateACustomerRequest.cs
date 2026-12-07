using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The body of Update a Customer
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.UpdateACustomerAsync"/>). Only the properties that are set are sent.
    /// </summary>
    public sealed class UpdateACustomerRequest : MonoModel
    {
        /// <summary>The KYC identity. Type and number must be sent together.</summary>
        [JsonProperty("identity")]
        public CustomersIdentity? Identity { get; set; }

        /// <summary>The current address of the customer.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>The phone number of the customer.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The customer type being updated to: <c>individual</c> or <c>business</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The first name. Required by Mono when changing the type to <c>individual</c>.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>The last name. Required by Mono when changing the type to <c>individual</c>.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        /// <summary>The business name. Required by Mono when changing the type to <c>business</c>.</summary>
        [JsonProperty("business_name")]
        public string? BusinessName { get; set; }
    }
}
