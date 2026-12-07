using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The <c>data</c> of a Retrieve a Customer response
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.RetrieveACustomerAsync"/>).
    /// </summary>
    public sealed class RetrieveACustomerData : MonoModel
    {
        /// <summary>The customer id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The customer's full name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The first name.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>The last name.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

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

        /// <summary>The customer's BVN.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>The customer type: <c>individual</c> or <c>business</c>. Only shown in the docs for business customers.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The business name. Only shown in the docs for business customers.</summary>
        [JsonProperty("business_name")]
        public string? BusinessName { get; set; }
    }
}
