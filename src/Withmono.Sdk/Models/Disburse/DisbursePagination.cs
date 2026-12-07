using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>pagination</c> object inside the <c>data</c> of Disburse list responses.
    /// </summary>
    /// <remarks>The same object is also exposed as <see cref="MonoResponse.Pagination"/>.</remarks>
    public sealed class DisbursePagination : MonoModel
    {
        /// <summary>The total number of records.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }

        /// <summary>The current page.</summary>
        [JsonProperty("page")]
        public int? Page { get; set; }

        /// <summary>The page size.</summary>
        [JsonProperty("limit")]
        public int? Limit { get; set; }

        /// <summary>The number of pages.</summary>
        [JsonProperty("pages")]
        public int? Pages { get; set; }
    }
}
