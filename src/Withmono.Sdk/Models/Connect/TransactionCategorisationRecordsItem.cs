using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One record of a Transaction Categorisation Records response (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.TransactionCategorisationRecordsAsync"/>).
    /// </summary>
    public sealed class TransactionCategorisationRecordsItem : MonoModel
    {
        /// <summary>The categorised transactions of the uploaded file.</summary>
        [JsonProperty("transactions")]
        public IReadOnlyList<TransactionCategorisationRecordsTransaction>? Transactions { get; set; }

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
