using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One bank of a Banks Listing (NIP) response (<see cref="BanksListingNipData.Banks"/>).
    /// </summary>
    public sealed class BanksListingNipBank : MonoModel
    {
        /// <summary>The bank's name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The bank's CBN code; null when Mono does not have it.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The bank's NIBSS Instant Payment code, e.g. <c>000001</c>.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }
    }
}
