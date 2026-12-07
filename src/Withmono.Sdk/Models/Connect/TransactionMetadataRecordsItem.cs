using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One record of a Transaction Metadata Records response (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.TransactionMetadataRecordsAsync"/>).
    /// </summary>
    public sealed class TransactionMetadataRecordsItem : MonoModel
    {
        /// <summary>The transactions of the uploaded file with their metadata.</summary>
        [JsonProperty("transactions")]
        public IReadOnlyList<TransactionMetadataRecordsTransaction>? Transactions { get; set; }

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
