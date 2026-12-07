using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>customer.identity</c> of an <see cref="InitiateProveRequest"/>.
    /// </summary>
    public sealed class InitiateProveCustomerIdentity : MonoModel
    {
        /// <summary>The identity type: <c>bvn</c> or <c>nin</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The identity number.</summary>
        [JsonProperty("number")]
        public string? Number { get; set; }
    }
}
