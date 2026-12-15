using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of an Enrichment Records response (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.EnrichmentRecordsAsync"/>):
    /// the job and its enriched transactions. Typed from Mono's sandbox reply; the API reference shows a list of records instead.
    /// </summary>
    public sealed class EnrichmentRecordsData : MonoModel
    {
        /// <summary>The job id.</summary>
        [JsonProperty("jobId")]
        public string? JobId { get; set; }

        /// <summary>The job status, e.g. <c>successful</c> or <c>processing</c>.</summary>
        [JsonProperty("jobStatus")]
        public string? JobStatus { get; set; }

        /// <summary>
        /// The enriched transactions: with <see cref="ConnectEnrichmentTransaction.Category"/> for a categorisation job,
        /// <see cref="ConnectEnrichmentTransaction.Metadata"/> for a metadata job. The shape for a statement insights job
        /// has not been observed; if it is not a list, this stays null and the raw reply is in <see cref="MonoResponse.Json"/>.
        /// </summary>
        [JsonProperty("jobData")]
        public IReadOnlyList<ConnectEnrichmentTransaction>? JobData { get; set; }
    }
}
