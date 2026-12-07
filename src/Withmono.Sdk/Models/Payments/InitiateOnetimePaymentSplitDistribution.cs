using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// One sub-account's share of a split payment (<see cref="InitiateOnetimePaymentSplit"/>).
    /// </summary>
    public sealed class InitiateOnetimePaymentSplitDistribution : MonoModel
    {
        /// <summary>The id of the sub-account receiving this share.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>A percentage when the split type is <c>percentage</c>, or a fixed amount in kobo when it is <c>fixed</c>; sent exactly as given.</summary>
        [JsonProperty("value")]
        public decimal? Value { get; set; }

        /// <summary>The cap, in kobo, on this share when the split type is <c>percentage</c>.</summary>
        [JsonProperty("max")]
        public decimal? Max { get; set; }
    }
}
