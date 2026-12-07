using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Credits response (<see cref="Withmono.Sdk.Connect.IConnectTransactionsResource.CreditsAsync"/>).
    /// </summary>
    public sealed class CreditsData : MonoModel
    {
        /// <summary>The total inflows in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("total")]
        public decimal? Total { get; set; }

        /// <summary>The inflows grouped by month.</summary>
        [JsonProperty("history")]
        public IReadOnlyList<CreditsHistoryItem>? History { get; set; }
    }
}
