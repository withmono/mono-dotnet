using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The body of Create a Customer (Individual)
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.CreateACustomerIndividualAsync"/>).
    /// </summary>
    public sealed class CreateACustomerIndividualRequest : MonoModel
    {
        /// <summary>Required. The KYC identity (type and number).</summary>
        [JsonProperty("identity")]
        public CustomersIdentity? Identity { get; set; }

        /// <summary>Required. The unique email of the customer.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The customer type. Initialised to <c>individual</c>, the fixed value for this operation.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; } = "individual";

        /// <summary>Required. The first name of the user.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>Required. The last name of the user.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        /// <summary>Required. The current address (maximum of 100 characters).</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>Required. The phone number.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>Optional. The customer's date of birth, <c>YYYY-MM-DD</c>. Sent only when set; the format is not checked.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }
    }
}
