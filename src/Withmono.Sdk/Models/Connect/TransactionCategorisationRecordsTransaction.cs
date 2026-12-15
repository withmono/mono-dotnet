using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One categorised transaction of a Transaction Categorisation Records response.
    /// </summary>
    public sealed class TransactionCategorisationRecordsTransaction : MonoModel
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

        /// <summary>The category assigned by Mono, e.g. <c>transfer</c> or <c>bank_charge</c>.</summary>
        [JsonProperty("category")]
        public string? Category { get; set; }
    }
}
