using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>meta</c> object of account linking and reauthorisation requests and responses.
    /// </summary>
    public sealed class ConnectAuthMeta : MonoModel
    {
        /// <summary>A unique reference (minimum of 10 characters).</summary>
        [JsonProperty("ref")]
        public string? Ref { get; set; }
    }
}
