using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>summary</c> of an add/update distribution response.
    /// </summary>
    public sealed class DisburseDistributionSummary : MonoModel
    {
        /// <summary>The number of valid accounts.</summary>
        [JsonProperty("valid")]
        public int? Valid { get; set; }

        /// <summary>The number of invalid accounts.</summary>
        [JsonProperty("invalid")]
        public int? Invalid { get; set; }
    }
}
