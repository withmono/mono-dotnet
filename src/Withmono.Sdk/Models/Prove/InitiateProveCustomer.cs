using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>customer</c> of an <see cref="InitiateProveRequest"/>.
    /// </summary>
    public sealed class InitiateProveCustomer : MonoModel
    {
        /// <summary>Required. The customer's name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>Required. The customer's phone number; it must be the one linked to their BVN.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The customer's email address.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The customer's address.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>An identity number of the customer.</summary>
        [JsonProperty("identity")]
        public InitiateProveCustomerIdentity? Identity { get; set; }
    }
}
