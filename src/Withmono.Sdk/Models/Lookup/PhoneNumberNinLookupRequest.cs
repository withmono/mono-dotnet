using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of the <c>POST /v3/lookup/phone</c> operation
    /// (<see cref="Withmono.Sdk.Lookup.ILookupPhoneResource.PhoneNumberNinLookupAsync"/>).
    /// </summary>
    public sealed class PhoneNumberNinLookupRequest : MonoModel
    {
        /// <summary>Required. Nigerian phone number linked to the NIN: 11 to 14 digits, optionally starting with <c>+</c>, e.g. <c>07012300000</c>.</summary>
        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }
    }
}
