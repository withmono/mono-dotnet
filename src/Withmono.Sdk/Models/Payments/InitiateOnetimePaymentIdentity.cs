using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The identity of the customer of a one-time payment (<see cref="InitiateOnetimePaymentCustomer"/>).
    /// </summary>
    public sealed class InitiateOnetimePaymentIdentity : MonoModel
    {
        /// <summary>The identity type, e.g. <c>bvn</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The identity number.</summary>
        [JsonProperty("number")]
        public string? Number { get; set; }
    }
}
