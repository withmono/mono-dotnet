using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Start Monitoring response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupWatchlistResource.StartMonitoringAsync"/>).
    /// </summary>
    public sealed class StartMonitoringData : MonoModel
    {
        /// <summary>The monitoring id; pass it to Stop Monitoring.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>e.g. <c>successful</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }
    }
}
