using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// One entry of a split payment distribution (<c>split.distribution[]</c> of <see cref="DebitAccountRequest"/>).
    /// </summary>
    public sealed class DebitAccountSplitDistribution : MonoModel
    {
        /// <summary>The sub-account id the payout is split into.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>A percentage value (between 0.01 and 0.99) or a fixed amount in kobo, depending on the split type.</summary>
        [JsonProperty("value")]
        public decimal? Value { get; set; }

        /// <summary>The cap, in kobo, on this split amount when the split type is <c>percentage</c>.</summary>
        [JsonProperty("max")]
        public decimal? Max { get; set; }
    }
}
