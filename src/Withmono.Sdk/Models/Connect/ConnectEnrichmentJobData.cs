using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> returned when an enrichment job is started (Statement Insights, Transaction Categorisation, Transaction Metadata and their upload variants): the job to track with <see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.JobTrackerAsync"/>.
    /// </summary>
    public sealed class ConnectEnrichmentJobData : MonoModel
    {
        /// <summary>The job id. Pass it to Job Tracker or Enrichment Records.</summary>
        [JsonProperty("jobId")]
        public string? JobId { get; set; }

        /// <summary>The job status when the call returned, e.g. <c>processing</c> or <c>successful</c>.</summary>
        [JsonProperty("jobStatus")]
        public string? JobStatus { get; set; }

        /// <summary>
        /// The enriched transactions, when the job finished before the call returned (seen on Mono's sandbox for the
        /// upload operations; not in the API reference). Null while the job is still processing.
        /// </summary>
        [JsonProperty("jobData")]
        public IReadOnlyList<ConnectEnrichmentTransaction>? JobData { get; set; }
    }
}
