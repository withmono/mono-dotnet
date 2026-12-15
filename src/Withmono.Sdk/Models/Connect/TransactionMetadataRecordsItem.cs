using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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

        /// <summary>
        /// The app that owns the record. The docs show the app id as a string; Mono's sandbox returns an object
        /// (<c>{}</c>), so either shape may be returned.
        /// </summary>
        [JsonProperty("app")]
        public JToken? App { get; set; }

        /// <summary>When the record was created (ISO 8601).</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>When the record was last updated (ISO 8601).</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
