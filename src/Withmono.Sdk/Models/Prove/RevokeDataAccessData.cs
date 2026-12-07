using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>data</c> of a Revoke Data Access response (<see cref="Withmono.Sdk.Prove.IProveResource.RevokeDataAccessAsync"/>).
    /// </summary>
    public sealed class RevokeDataAccessData : MonoModel
    {
        /// <summary>The outcome, e.g. <c>Access to customer details revoked successfully</c>.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
    }
}
