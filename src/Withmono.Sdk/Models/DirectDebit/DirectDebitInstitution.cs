using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The bank a mandate is set on (<c>institution</c> of a mandate).
    /// </summary>
    public sealed class DirectDebitInstitution : MonoModel
    {
        /// <summary>The institution id; only returned in some responses.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The NIP code of the bank.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }

        /// <summary>Whether the bank supports direct debit; only returned in some responses.</summary>
        [JsonProperty("direct_debit")]
        public bool? DirectDebit { get; set; }

        /// <summary>URL of the bank's logo; only returned in some responses.</summary>
        [JsonProperty("logo")]
        public string? Logo { get; set; }
    }
}
