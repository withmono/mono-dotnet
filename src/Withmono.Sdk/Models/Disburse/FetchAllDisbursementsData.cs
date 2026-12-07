using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Fetch All Disbursements response.
    /// </summary>
    public sealed class FetchAllDisbursementsData : MonoModel
    {
        /// <summary>The disbursement batches on this page.</summary>
        [JsonProperty("disbursements")]
        public IReadOnlyList<FetchAllDisbursementsItem>? Disbursements { get; set; }

        /// <summary>Paging details.</summary>
        [JsonProperty("pagination")]
        public DisbursePagination? Pagination { get; set; }
    }
}
