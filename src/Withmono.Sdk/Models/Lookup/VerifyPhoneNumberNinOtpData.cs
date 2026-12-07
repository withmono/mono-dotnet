using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Verify Phone Number NIN OTP response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupPhoneResource.VerifyPhoneNumberNinOtpAsync"/>).
    /// </summary>
    public sealed class VerifyPhoneNumberNinOtpData : MonoModel
    {
        /// <summary>The NIN linked to the phone number.</summary>
        [JsonProperty("nin")]
        public string? Nin { get; set; }

        /// <summary>The NIN holder's first name.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>The NIN holder's last name.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        /// <summary>The NIN holder's middle name.</summary>
        [JsonProperty("middle_name")]
        public string? MiddleName { get; set; }

        /// <summary>The NIN holder's date of birth, as returned by Mono (the documented example uses <c>DD-MM-YYYY</c>).</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }

        /// <summary>The NIN holder's gender, e.g. <c>m</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The phone number, e.g. <c>2348123456789</c>.</summary>
        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        /// <summary>The first line of the NIN holder's residence address.</summary>
        [JsonProperty("residence_address_line1")]
        public string? ResidenceAddressLine1 { get; set; }

        /// <summary>The NIN holder's photo, base64-encoded.</summary>
        [JsonProperty("photo")]
        public string? Photo { get; set; }

        /// <summary>The NIN holder's signature, base64-encoded.</summary>
        [JsonProperty("signature")]
        public string? Signature { get; set; }
    }
}
