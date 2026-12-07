using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The institution of a Partners API connect session.
    /// </summary>
    public sealed class ConnectPartnersInstitution : MonoModel
    {
        /// <summary>The institution id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The institution identifier, e.g. <c>mono.connections.kudabank</c>.</summary>
        [JsonProperty("identifier")]
        public string? Identifier { get; set; }

        /// <summary>The institution name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The NIBSS bank code, where returned.</summary>
        [JsonProperty("nibssBankCode")]
        public string? NibssBankCode { get; set; }
    }
}
