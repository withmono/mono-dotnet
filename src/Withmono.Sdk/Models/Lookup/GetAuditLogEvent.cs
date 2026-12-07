using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One lifecycle event in a Get Audit Log response.
    /// </summary>
    public sealed class GetAuditLogEvent : MonoModel
    {
        /// <summary>The event name, e.g. <c>mono.events.watchlist.screening_created</c>.</summary>
        [JsonProperty("event")]
        public string? Event { get; set; }

        /// <summary>ISO 8601 timestamp of the event.</summary>
        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }

        [JsonProperty("data")]
        public GetAuditLogEventData? Data { get; set; }
    }
}
