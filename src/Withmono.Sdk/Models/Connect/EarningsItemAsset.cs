using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>asset</c> object of an earning.
    /// </summary>
    public sealed class EarningsItemAsset : MonoModel
    {
        /// <summary>The asset symbol, e.g. <c>CHGG</c>.</summary>
        [JsonProperty("symbol")]
        public string? Symbol { get; set; }

        /// <summary>The asset name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The sale price, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("sale_price")]
        public decimal? SalePrice { get; set; }

        /// <summary>The quantity sold; may be fractional.</summary>
        [JsonProperty("quantity_sold")]
        public decimal? QuantitySold { get; set; }
    }
}
