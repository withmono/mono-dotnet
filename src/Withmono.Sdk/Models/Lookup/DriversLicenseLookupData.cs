using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Driver's License Lookup response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.DriversLicenseLookupAsync"/>).
    /// </summary>
    public sealed class DriversLicenseLookupData : MonoModel
    {
        /// <summary>The license holder's gender, e.g. <c>Male</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The license holder's photo, base64-encoded.</summary>
        [JsonProperty("photo")]
        public string? Photo { get; set; }

        /// <summary>The driver's license number.</summary>
        [JsonProperty("license_no")]
        public string? LicenseNo { get; set; }

        /// <summary>The license holder's first name.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>The license holder's last name.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        /// <summary>The license holder's middle name.</summary>
        [JsonProperty("middle_name")]
        public string? MiddleName { get; set; }

        /// <summary>The date the license was issued, as returned by Mono (the documented example uses <c>YYYY-MM-DD</c>).</summary>
        [JsonProperty("issued_date")]
        public string? IssuedDate { get; set; }

        /// <summary>The date the license expires, as returned by Mono (the documented example uses <c>YYYY-MM-DD</c>).</summary>
        [JsonProperty("expiry_date")]
        public string? ExpiryDate { get; set; }

        /// <summary>The state that issued the license (JSON name <c>state_ofIssue</c>, as documented).</summary>
        [JsonProperty("state_ofIssue")]
        public string? StateOfIssue { get; set; }

        /// <summary>The license holder's date of birth, as returned by Mono (the documented example uses <c>YYYY-MM-DD</c>).</summary>
        [JsonProperty("birth_date")]
        public string? BirthDate { get; set; }
    }
}
