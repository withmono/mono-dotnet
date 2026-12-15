using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of the <c>POST /v3/lookup/phone</c> operation
    /// (<see cref="Withmono.Sdk.Lookup.ILookupPhoneResource.PhoneNumberNinLookupAsync"/>).
    /// <para>This route is not in Mono's API reference, so its fields are not documented by Mono. Send any other field
    /// Mono expects through <see cref="MonoModel.AdditionalProperties"/>; they are sent as top-level JSON fields.</para>
    /// </summary>
    public sealed class PhoneNumberNinLookupRequest : MonoModel
    {
        /// <summary>The phone number to look up, e.g. <c>08012345678</c>.</summary>
        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }
    }
}
