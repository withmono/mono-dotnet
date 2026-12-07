using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a House Address Verification response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.HouseAddressVerificationAsync"/>).
    /// </summary>
    public sealed class HouseAddressVerificationData : MonoModel
    {
        /// <summary>Whether the address was verified.</summary>
        [JsonProperty("verified")]
        public bool? Verified { get; set; }

        /// <summary>The address on record for the meter.</summary>
        [JsonProperty("house_address")]
        public string? HouseAddress { get; set; }

        /// <summary>The name of the owner on record for the meter.</summary>
        [JsonProperty("house_owner")]
        public string? HouseOwner { get; set; }

        /// <summary>The match result: <c>0</c> means no match, <c>1</c> means a match was found.</summary>
        [JsonProperty("confidence_level")]
        public int? ConfidenceLevel { get; set; }

        /// <summary>The electricity distribution company code, e.g. <c>IKEJA</c>.</summary>
        [JsonProperty("disco_code")]
        public string? DiscoCode { get; set; }
    }
}
