using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One month of inflows in a Credits response.
    /// </summary>
    public sealed class CreditsHistoryItem : MonoModel
    {
        /// <summary>The month, formatted <c>MM-yyyy</c>, e.g. <c>05-2025</c>.</summary>
        [JsonProperty("period")]
        public string? Period { get; set; }

        /// <summary>The total inflows for the month in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }
    }
}
