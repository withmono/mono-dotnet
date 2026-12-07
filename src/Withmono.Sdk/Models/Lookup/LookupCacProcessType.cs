using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>process_type_fk</c> object of a CAC affiliate record (director, shareholder or secretary).
    /// </summary>
    public sealed class LookupCacProcessType : MonoModel
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        /// <summary>e.g. <c>COMPANY_REGISTRATION</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>Amount exactly as returned by CAC; the docs do not state its unit.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("type")]
        public JToken? Type { get; set; }

        [JsonProperty("product_id")]
        public string? ProductId { get; set; }

        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }
    }
}
