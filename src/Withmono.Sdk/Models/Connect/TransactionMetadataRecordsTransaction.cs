using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One transaction of a Transaction Metadata Records response.
    /// </summary>
    public sealed class TransactionMetadataRecordsTransaction : MonoModel
    {
        /// <summary>The transaction id (the <c>Id</c> column of the uploaded file); absent in Mono's sandbox replies.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The transaction type: <c>debit</c> or <c>credit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The transaction narration.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>The metadata derived by Mono.</summary>
        [JsonProperty("metadata")]
        public ConnectEnrichmentTransactionMetadata? Metadata { get; set; }
    }
}
