using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a Driver's License Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.DriversLicenseLookupAsync"/>).
    /// </summary>
    public sealed class DriversLicenseLookupRequest : MonoModel
    {
        /// <summary>Required. The user's driver's license number.</summary>
        [JsonProperty("license_number")]
        public string? LicenseNumber { get; set; }

        /// <summary>Required. The user's date of birth in <c>YYYY-MM-DD</c> format.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }

        /// <summary>Required. The user's first name.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>Required. The user's last name.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }
    }
}
