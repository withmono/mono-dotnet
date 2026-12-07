using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Job Tracker response (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.JobTrackerAsync"/>).
    /// </summary>
    public sealed class JobTrackerData : MonoModel
    {
        /// <summary>The job id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The current job status, e.g. <c>processing</c>.</summary>
        [JsonProperty("job_status")]
        public string? JobStatus { get; set; }

        /// <summary>The internal job name, e.g. <c>jobs.enrichment.statement_insights</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The job type, e.g. <c>statement_insights</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The id of the account the job runs for.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }
    }
}
