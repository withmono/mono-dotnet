using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Credit History response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.CreditHistoryAsync"/>).
    /// </summary>
    public sealed class CreditHistoryData : MonoModel
    {
        /// <summary>The credit bureaus the report was built from, e.g. <c>xds</c>, <c>crc</c>.</summary>
        [JsonProperty("providers")]
        public IReadOnlyList<string>? Providers { get; set; }

        /// <summary>The user's profile as held by the credit bureau(s).</summary>
        [JsonProperty("profile")]
        public CreditHistoryProfile? Profile { get; set; }

        /// <summary>The user's loans, grouped by lending institution.</summary>
        [JsonProperty("credit_history")]
        public IReadOnlyList<CreditHistoryInstitution>? CreditHistory { get; set; }
    }
}
