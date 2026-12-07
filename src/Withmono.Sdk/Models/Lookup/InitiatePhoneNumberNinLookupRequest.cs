using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of an Initiate Phone Number NIN Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupPhoneResource.InitiatePhoneNumberNinLookupAsync"/>).
    /// </summary>
    public sealed class InitiatePhoneNumberNinLookupRequest : MonoModel
    {
        /// <summary>Required. The Nigerian phone number linked to the user's NIN: 11 digits (<c>07012300000</c>), or international with or without a plus (<c>+2347012300000</c>, <c>2347012300000</c>).</summary>
        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }
    }
}
