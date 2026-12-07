using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The login values of one set of sandbox test credentials. Fields other than username and password are kept in <see cref="MonoModel.AdditionalProperties"/>.
    /// </summary>
    public sealed class RetrieveSandboxCredentialsValues : MonoModel
    {
        /// <summary>The test username.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }

        /// <summary>The test password.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
    }
}
