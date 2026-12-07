using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// An item of the <c>identities</c> of a <see cref="ProveCustomer"/>.
    /// </summary>
    public sealed class ProveCustomerIdentity : MonoModel
    {
        /// <summary>The identity type, e.g. <c>nin</c> or <c>bvn</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The identity number.</summary>
        [JsonProperty("number")]
        public string? Number { get; set; }
    }
}
