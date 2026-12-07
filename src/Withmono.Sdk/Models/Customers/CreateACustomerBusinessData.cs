using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The <c>data</c> of a Create a Customer (Business) response
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.CreateACustomerBusinessAsync"/>).
    /// </summary>
    public sealed class CreateACustomerBusinessData : MonoModel
    {
        /// <summary>The customer id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The customer type: <c>business</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The business name.</summary>
        [JsonProperty("business_name")]
        public string? BusinessName { get; set; }

        /// <summary>The email.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The phone.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The address.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>The identity number supplied for the customer.</summary>
        [JsonProperty("identification_no")]
        public string? IdentificationNo { get; set; }

        /// <summary>The identity type, e.g. <c>bvn</c>.</summary>
        [JsonProperty("identification_type")]
        public string? IdentificationType { get; set; }

        /// <summary>The BVN supplied for the business.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }
    }
}
