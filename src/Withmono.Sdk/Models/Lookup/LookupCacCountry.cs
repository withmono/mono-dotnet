using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>country_fk</c> object of a CAC affiliate record.
    /// </summary>
    public sealed class LookupCacCountry : MonoModel
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>Country code as returned by CAC, e.g. <c>NGA</c> or <c>NIGERIA</c>.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
    }
}
