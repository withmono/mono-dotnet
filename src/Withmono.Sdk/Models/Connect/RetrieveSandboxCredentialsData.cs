using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Retrieve Sandbox Credentials response (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.RetrieveSandboxCredentialsAsync"/>).
    /// </summary>
    public sealed class RetrieveSandboxCredentialsData : MonoModel
    {
        /// <summary>The test credentials usable with the session's institution.</summary>
        [JsonProperty("credentials")]
        public IReadOnlyList<RetrieveSandboxCredentialsCredential>? Credentials { get; set; }

        /// <summary>Further inputs; an empty array in every documented example, so kept as raw JSON.</summary>
        [JsonProperty("inputs")]
        public JToken? Inputs { get; set; }
    }
}
