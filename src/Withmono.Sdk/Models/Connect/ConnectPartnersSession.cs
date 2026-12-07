using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// A Partners API connect session.
    /// </summary>
    public sealed class ConnectPartnersSession : MonoModel
    {
        /// <summary>The session id. Send it as the <c>x-session-id</c> of the following Partners calls.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The session scope, e.g. <c>financial_data</c>.</summary>
        [JsonProperty("scope")]
        public string? Scope { get; set; }

        /// <summary>When the session expires. The API reference shows an ISO 8601 string and the guide a Unix timestamp in milliseconds, so the raw value is kept.</summary>
        [JsonProperty("expiresAt")]
        public JToken? ExpiresAt { get; set; }

        /// <summary>The institution being linked.</summary>
        [JsonProperty("institution")]
        public ConnectPartnersInstitution? Institution { get; set; }
    }
}
