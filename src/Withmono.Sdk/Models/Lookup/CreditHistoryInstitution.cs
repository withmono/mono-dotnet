using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The loans a user holds with one institution in a Credit History report (<see cref="CreditHistoryData.CreditHistory"/>).
    /// </summary>
    public sealed class CreditHistoryInstitution : MonoModel
    {
        /// <summary>The lending institution's name.</summary>
        [JsonProperty("institution")]
        public string? Institution { get; set; }

        /// <summary>The loans reported by the institution.</summary>
        [JsonProperty("history")]
        public IReadOnlyList<CreditHistoryLoan>? History { get; set; }
    }
}
