using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of one event in a Get Audit Log response.
    /// </summary>
    public sealed class GetAuditLogEventData : MonoModel
    {
        /// <summary>The event title, e.g. <c>Screening created</c>.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }

        /// <summary>The event description.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The id of the screening attempt the event belongs to. Not in the docs' example; Mono sends it on
        /// attempt events such as <c>mono.events.watchlist.attempt_completed</c>.
        /// </summary>
        [JsonProperty("attempt")]
        public string? Attempt { get; set; }
    }
}
