using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The body of Create a Customer (Business)
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.CreateACustomerBusinessAsync"/>).
    /// </summary>
    public sealed class CreateACustomerBusinessRequest : MonoModel
    {
        /// <summary>Required. The KYC identity (type and number).</summary>
        [JsonProperty("identity")]
        public CustomersIdentity? Identity { get; set; }

        /// <summary>Required. The unique email of the customer.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>Required. The customer type. Initialised to <c>business</c>, the fixed value for this operation.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; } = "business";

        /// <summary>Required. The business name.</summary>
        [JsonProperty("business_name")]
        public string? BusinessName { get; set; }

        /// <summary>Required. The current address (maximum of 100 characters).</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>Required. The phone number.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }
    }
}
