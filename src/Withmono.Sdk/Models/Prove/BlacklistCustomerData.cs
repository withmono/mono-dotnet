using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>data</c> of a Blacklist Customer response (<see cref="Withmono.Sdk.Prove.IProveResource.BlacklistCustomerAsync"/>).
    /// </summary>
    public sealed class BlacklistCustomerData : MonoModel
    {
        /// <summary>The outcome, e.g. <c>Customer already blacklisted</c>.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
    }
}
