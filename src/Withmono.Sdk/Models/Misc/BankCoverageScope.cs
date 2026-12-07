using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Misc
{
    /// <summary>
    /// An item of the <c>scope</c> of a <see cref="BankCoverageItem"/>.
    /// </summary>
    public sealed class BankCoverageScope : MonoModel
    {
        /// <summary>The display name, e.g. <c>Financial Data</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The scope type: <c>financial_data</c>, <c>onetime-debit</c> or <c>recurring-debit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }
}
