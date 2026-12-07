using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Stop Monitoring response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupWatchlistResource.StopMonitoringAsync"/>).
    /// </summary>
    public sealed class StopMonitoringData : MonoModel
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>e.g. <c>success</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("message")]
        public string? Message { get; set; }
    }
}
