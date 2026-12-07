using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One enriched transaction of an Enrichment Records response.
    /// </summary>
    public sealed class EnrichmentRecordsTransaction : MonoModel
    {
        /// <summary>The transaction id (the <c>Id</c> column of an uploaded file).</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The transaction type: <c>debit</c> or <c>credit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The transaction narration.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>The category, for a transaction categorisation job.</summary>
        [JsonProperty("category")]
        public string? Category { get; set; }

        /// <summary>The metadata, for a transaction metadata job.</summary>
        [JsonProperty("metadata")]
        public ConnectEnrichmentTransactionMetadata? Metadata { get; set; }
    }
}
