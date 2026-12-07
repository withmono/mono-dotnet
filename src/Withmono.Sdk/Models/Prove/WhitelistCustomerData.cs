using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>data</c> of a Whitelist Customer response (<see cref="Withmono.Sdk.Prove.IProveResource.WhitelistCustomerAsync"/>).
    /// </summary>
    public sealed class WhitelistCustomerData : MonoModel
    {
        /// <summary>The outcome, e.g. <c>Request completed successfully</c>.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
    }
}
