using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of Batch Screening
    /// (<see cref="Withmono.Sdk.Lookup.ILookupWatchlistResource.BatchScreeningAsync"/>).
    /// </summary>
    public sealed class BatchScreeningRequest : MonoModel
    {
        /// <summary>Required. The screenings to submit.</summary>
        [JsonProperty("entries")]
        public IList<BatchScreeningEntry>? Entries { get; set; }
    }
}
