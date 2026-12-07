using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// An asset in an Assets response.
    /// </summary>
    public sealed class AssetsItem : MonoModel
    {
        /// <summary>The name of the asset.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The type of asset, e.g. <c>Stocks</c>, <c>Mixed</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The total cost incurred on purchasing the asset, in the unit returned by Mono (never converted); may be null.</summary>
        [JsonProperty("cost")]
        public decimal? Cost { get; set; }

        /// <summary>The unrealized amount gained, in the unit returned by Mono (never converted).</summary>
        [JsonProperty("return")]
        public decimal? Return { get; set; }

        /// <summary>The quantity of the asset owned; may be null.</summary>
        [JsonProperty("quantity")]
        public decimal? Quantity { get; set; }

        /// <summary>The currency of the market the asset is listed in, e.g. <c>USD</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>Symbol, price and current balance.</summary>
        [JsonProperty("details")]
        public AssetsItemDetails? Details { get; set; }
    }
}
