using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>affiliate_type_fk</c> object of a CAC affiliate record: the role the person holds in the company.
    /// </summary>
    public sealed class LookupCacAffiliateType : MonoModel
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        /// <summary>e.g. <c>SHAREHOLDER</c>, <c>PSC</c>, <c>SECRETARY_COMPANY</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }
    }
}
