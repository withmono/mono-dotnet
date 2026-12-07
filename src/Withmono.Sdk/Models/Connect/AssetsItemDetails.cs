using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>details</c> object of an asset.
    /// </summary>
    public sealed class AssetsItemDetails : MonoModel
    {
        /// <summary>The asset's symbol; may be null.</summary>
        [JsonProperty("symbol")]
        public string? Symbol { get; set; }

        /// <summary>The purchase price of the asset, in the unit returned by Mono (never converted); may be null.</summary>
        [JsonProperty("price")]
        public decimal? Price { get; set; }

        /// <summary>The current balance obtained from the asset, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("current_balance")]
        public decimal? CurrentBalance { get; set; }
    }
}
