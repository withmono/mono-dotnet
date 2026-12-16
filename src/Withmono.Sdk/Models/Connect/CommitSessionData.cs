using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Commit Session response (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.CommitSessionAsync"/>).
    /// </summary>
    public sealed class CommitSessionData : MonoModel
    {
        /// <summary>
        /// The next step, when Mono returns it inside <c>data</c> (the sandbox does): <c>99</c> complete. The
        /// top-level code, when present, is in <see cref="MonoResponse.ResponseCode"/>.
        /// </summary>
        [JsonProperty("responseCode")]
        public int? ResponseCode { get; set; }

        /// <summary>The authorisation code to exchange for an account id (Exchange Token).</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
    }
}
