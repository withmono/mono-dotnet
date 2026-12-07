using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// The KYC identity of a customer, sent when creating or updating a customer.
    /// </summary>
    public sealed class CustomersIdentity : MonoModel
    {
        /// <summary>The identity type, e.g. <c>bvn</c> (no white space allowed).</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The identity number, e.g. the BVN of the user or of one of the business's shareholders.</summary>
        [JsonProperty("number")]
        public string? Number { get; set; }
    }
}
