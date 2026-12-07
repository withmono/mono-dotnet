using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a House Address Verification request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.HouseAddressVerificationAsync"/>).
    /// </summary>
    public sealed class HouseAddressVerificationRequest : MonoModel
    {
        /// <summary>Required. The electricity meter number at the address.</summary>
        [JsonProperty("meter_number")]
        public string? MeterNumber { get; set; }

        /// <summary>Required. The house address to verify.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>Required. The electricity distribution company code, e.g. <c>ABUJA</c>, <c>EKO</c>, <c>IKEJA</c>, <c>IBADAN</c>, <c>ENUGU</c>, <c>PH</c>, <c>JOS</c>, <c>KADUNA</c>, <c>KANO</c>, <c>BH</c>; see the Mono docs for the full list.</summary>
        [JsonProperty("disco_code")]
        public string? DiscoCode { get; set; }
    }
}
