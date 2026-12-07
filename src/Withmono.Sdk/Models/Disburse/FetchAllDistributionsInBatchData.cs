using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Fetch All Distributions in Batch response.
    /// </summary>
    public sealed class FetchAllDistributionsInBatchData : MonoModel
    {
        /// <summary>The disbursement batch id.</summary>
        [JsonProperty("batch_id")]
        public string? BatchId { get; set; }

        /// <summary>The distributions on this page.</summary>
        [JsonProperty("distributions")]
        public IReadOnlyList<FetchAllDistributionsInBatchItem>? Distributions { get; set; }

        /// <summary>Paging details.</summary>
        [JsonProperty("pagination")]
        public DisbursePagination? Pagination { get; set; }
    }
}
