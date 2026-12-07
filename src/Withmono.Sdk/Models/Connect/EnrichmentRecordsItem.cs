using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One record of an Enrichment Records response (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.EnrichmentRecordsAsync"/>). Which of <see cref="Insights"/> and <see cref="Transactions"/> is set depends on the kind of job.
    /// </summary>
    public sealed class EnrichmentRecordsItem : MonoModel
    {
        /// <summary>The statement insights, for a statement insights job.</summary>
        [JsonProperty("insights")]
        public EnrichmentRecordsInsights? Insights { get; set; }

        /// <summary>The enriched transactions, for a transaction categorisation or transaction metadata job.</summary>
        [JsonProperty("transactions")]
        public IReadOnlyList<EnrichmentRecordsTransaction>? Transactions { get; set; }

        /// <summary>The id of the app that owns the record.</summary>
        [JsonProperty("app")]
        public string? App { get; set; }

        /// <summary>When the record was created (ISO 8601).</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>When the record was last updated (ISO 8601).</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
