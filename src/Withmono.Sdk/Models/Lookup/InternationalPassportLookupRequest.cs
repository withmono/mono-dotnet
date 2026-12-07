using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of an International Passport Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.InternationalPassportLookupAsync"/>).
    /// </summary>
    public sealed class InternationalPassportLookupRequest : MonoModel
    {
        /// <summary>Required. The passport number.</summary>
        [JsonProperty("passport_number")]
        public string? PassportNumber { get; set; }

        /// <summary>Required. The last name as it appears on the passport.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        /// <summary>Required. The holder's date of birth in <c>YYYY-MM-DD</c> format, e.g. <c>1996-05-06</c>.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }
    }
}
