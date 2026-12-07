using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Poll NIN Job response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.PollNinJobAsync"/>).
    /// </summary>
    public sealed class PollNinJobData : MonoModel
    {
        /// <summary>The PDF generation job id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The job status: <c>processing</c> or <c>completed</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The URL of the generated PDF; only present when the status is <c>completed</c>. The URL expires after 7 days.</summary>
        [JsonProperty("url")]
        public string? Url { get; set; }
    }
}
