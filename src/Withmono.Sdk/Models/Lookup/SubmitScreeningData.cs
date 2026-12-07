using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Submit Screening response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupWatchlistResource.SubmitScreeningAsync"/>).
    /// </summary>
    public sealed class SubmitScreeningData : MonoModel
    {
        /// <summary>The screening id, e.g. <c>aml_scr_...</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>e.g. <c>processing</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }
    }
}
