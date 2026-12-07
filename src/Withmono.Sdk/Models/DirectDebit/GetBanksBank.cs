using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// One bank in a Get Banks response (<c>banks[]</c> of <see cref="GetBanksData"/>).
    /// </summary>
    public sealed class GetBanksBank : MonoModel
    {
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The NIP code of the bank.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }

        /// <summary>Whether the bank supports direct debit.</summary>
        [JsonProperty("direct_debit")]
        public bool? DirectDebit { get; set; }
    }
}
