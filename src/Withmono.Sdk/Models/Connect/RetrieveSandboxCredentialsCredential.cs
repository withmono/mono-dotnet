using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One set of sandbox test credentials.
    /// </summary>
    public sealed class RetrieveSandboxCredentialsCredential : MonoModel
    {
        /// <summary>Whether logging in with these credentials returns multiple accounts.</summary>
        [JsonProperty("hasMultipleAccounts")]
        public bool? HasMultipleAccounts { get; set; }

        /// <summary>The values to log in with.</summary>
        [JsonProperty("values")]
        public RetrieveSandboxCredentialsValues? Values { get; set; }
    }
}
