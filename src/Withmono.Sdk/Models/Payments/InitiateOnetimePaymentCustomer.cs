using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The customer of a one-time payment (<see cref="InitiateOnetimePaymentRequest"/>).
    /// </summary>
    public sealed class InitiateOnetimePaymentCustomer : MonoModel
    {
        /// <summary>The email.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The phone.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The address.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>The customer's identity.</summary>
        [JsonProperty("identity")]
        public InitiateOnetimePaymentIdentity? Identity { get; set; }

        /// <summary>The name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
    }
}
