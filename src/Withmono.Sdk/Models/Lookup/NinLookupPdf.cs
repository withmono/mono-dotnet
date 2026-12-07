using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The PDF generation job of a NIN Lookup requested with <c>output=pdf</c> (<see cref="NinLookupData.Pdf"/>).
    /// </summary>
    public sealed class NinLookupPdf : MonoModel
    {
        /// <summary>The job id to pass to &lt;see cref="Withmono.Sdk.Lookup.ILookupResource.PollNinJobAsync"/&gt;.</summary>
        [JsonProperty("jobId")]
        public string? JobId { get; set; }

        /// <summary>The job status: <c>processing</c> or <c>completed</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The URL of the generated PDF; only present when the status is <c>completed</c>. The URL expires after 7 days.</summary>
        [JsonProperty("url")]
        public string? Url { get; set; }
    }
}
