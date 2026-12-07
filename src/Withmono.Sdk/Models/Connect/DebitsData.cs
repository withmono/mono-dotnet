using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Debits response (<see cref="Withmono.Sdk.Connect.IConnectTransactionsResource.DebitsAsync"/>).
    /// </summary>
    public sealed class DebitsData : MonoModel
    {
        /// <summary>The total outflows in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("total")]
        public decimal? Total { get; set; }

        /// <summary>The outflows grouped by month.</summary>
        [JsonProperty("history")]
        public IReadOnlyList<DebitsHistoryItem>? History { get; set; }
    }
}
