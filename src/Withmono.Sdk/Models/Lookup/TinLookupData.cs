using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a TIN Lookup response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.TinLookupAsync"/>).
    /// </summary>
    public sealed class TinLookupData : MonoModel
    {
        /// <summary>The taxpayer's name.</summary>
        [JsonProperty("taxpayer_name")]
        public string? TaxpayerName { get; set; }

        /// <summary>The CAC registration number, e.g. <c>RC1234567</c>.</summary>
        [JsonProperty("cac_reg_number")]
        public string? CacRegNumber { get; set; }

        /// <summary>The FIRS TIN, e.g. <c>12345075-0001</c>.</summary>
        [JsonProperty("firstin")]
        public string? FirsTin { get; set; }

        /// <summary>The JTB TIN (JSON name <c>jittin</c>, as documented).</summary>
        [JsonProperty("jittin")]
        public string? JitTin { get; set; }

        /// <summary>The NRS TIN.</summary>
        [JsonProperty("nrs_tin")]
        public string? NrsTin { get; set; }

        /// <summary>The tax office.</summary>
        [JsonProperty("tax_office")]
        public string? TaxOffice { get; set; }

        /// <summary>The taxpayer's phone number.</summary>
        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        /// <summary>The taxpayer's email address.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The taxpayer's address.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>The TIN type, e.g. <c>CORPORATE</c>.</summary>
        [JsonProperty("tin_type")]
        public string? TinType { get; set; }
    }
}
