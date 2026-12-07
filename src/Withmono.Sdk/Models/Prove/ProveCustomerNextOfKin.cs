using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>personal_info.next_of_kin</c> of a <see cref="ProveCustomer"/>.
    /// </summary>
    public sealed class ProveCustomerNextOfKin : MonoModel
    {
        /// <summary>The next of kin's name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The next of kin's email address.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The next of kin's phone number (<c>phoneNumber</c>).</summary>
        [JsonProperty("phoneNumber")]
        public string? PhoneNumber { get; set; }

        /// <summary>The relationship to the customer, e.g. <c>Sister</c>.</summary>
        [JsonProperty("relationship")]
        public string? Relationship { get; set; }

        /// <summary>The next of kin's address.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }
    }
}
