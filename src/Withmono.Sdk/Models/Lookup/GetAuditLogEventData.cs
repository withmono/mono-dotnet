using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of one event in a Get Audit Log response.
    /// </summary>
    public sealed class GetAuditLogEventData : MonoModel
    {
        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }
    }
}
