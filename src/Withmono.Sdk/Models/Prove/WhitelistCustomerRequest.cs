using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The JSON body of Whitelist Customer (<see cref="Withmono.Sdk.Prove.IProveResource.WhitelistCustomerAsync"/>).
    /// </summary>
    public sealed class WhitelistCustomerRequest : MonoModel
    {
        /// <summary>Required. The reference of the customer.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }
    }
}
