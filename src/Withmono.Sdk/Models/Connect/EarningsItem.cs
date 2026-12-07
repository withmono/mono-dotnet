using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// An earning in an Earnings response (<see cref="Withmono.Sdk.Connect.IConnectInvestmentsResource.EarningsAsync"/>).
    /// </summary>
    public sealed class EarningsItem : MonoModel
    {
        /// <summary>The id of the earning.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The earning amount, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>The narration of the earning.</summary>
        [JsonProperty("narration")]
        public string? Narration { get; set; }

        /// <summary>When the earning was received (ISO 8601).</summary>
        [JsonProperty("date")]
        public string? Date { get; set; }

        /// <summary>The asset the earning came from.</summary>
        [JsonProperty("asset")]
        public EarningsItemAsset? Asset { get; set; }
    }
}
