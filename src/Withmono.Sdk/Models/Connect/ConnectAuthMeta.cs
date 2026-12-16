using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>meta</c> object of account linking and reauthorisation requests and responses.
    /// </summary>
    public sealed class ConnectAuthMeta : MonoModel
    {
        /// <summary>Your reference. For account linking Mono asks for a unique value of at least 10 characters; the reauthorisation page states no minimum. Not checked by the SDK.</summary>
        [JsonProperty("ref")]
        public string? Ref { get; set; }
    }
}
