using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Fetch All Source Accounts response.
    /// </summary>
    public sealed class FetchAllSourceAccountsData : MonoModel
    {
        /// <summary>The source accounts on this page.</summary>
        [JsonProperty("accounts")]
        public IReadOnlyList<FetchAllSourceAccountsItem>? Accounts { get; set; }

        /// <summary>Paging details.</summary>
        [JsonProperty("pagination")]
        public DisbursePagination? Pagination { get; set; }
    }
}
