using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The personal information of a Mashup Lookup result (<see cref="MashupLookupData.PersonalInformation"/>).
    /// </summary>
    public sealed class MashupLookupPersonalInformation : MonoModel
    {
        /// <summary>The user's title, e.g. <c>Mr</c>.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }

        /// <summary>The user's first name.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>The user's middle name; may be an empty string.</summary>
        [JsonProperty("middle_name")]
        public string? MiddleName { get; set; }

        /// <summary>The user's surname.</summary>
        [JsonProperty("surname")]
        public string? Surname { get; set; }

        /// <summary>The user's gender, e.g. <c>Male</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The user's date of birth, as returned by Mono (the documented example uses <c>YYYY-MM-DD</c>).</summary>
        [JsonProperty("dob")]
        public string? Dob { get; set; }

        /// <summary>The user's birth date, as returned by Mono (the documented example uses <c>YYYY-MM-DD</c>; the docs show it next to <c>dob</c> without explaining the difference).</summary>
        [JsonProperty("birth_date")]
        public string? BirthDate { get; set; }

        /// <summary>The user's country of birth.</summary>
        [JsonProperty("birth_country")]
        public string? BirthCountry { get; set; }

        /// <summary>The user's state of birth.</summary>
        [JsonProperty("birth_state")]
        public string? BirthState { get; set; }

        /// <summary>The user's local government area of birth.</summary>
        [JsonProperty("birth_lga")]
        public string? BirthLga { get; set; }

        /// <summary>The user's marital status, e.g. <c>Single</c>.</summary>
        [JsonProperty("marital_status")]
        public string? MaritalStatus { get; set; }

        /// <summary>The user's email address.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The user's phone number.</summary>
        [JsonProperty("telephone_no")]
        public string? TelephoneNo { get; set; }

        /// <summary>The user's occupation.</summary>
        [JsonProperty("occupation")]
        public string? Occupation { get; set; }

        /// <summary>The user's local government area of origin.</summary>
        [JsonProperty("lga_of_origin")]
        public string? LgaOfOrigin { get; set; }

        /// <summary>The user's state of origin.</summary>
        [JsonProperty("state_of_origin")]
        public string? StateOfOrigin { get; set; }

        /// <summary>Whether the user's BVN is watch-listed.</summary>
        [JsonProperty("watch_listed")]
        public bool? WatchListed { get; set; }
    }
}
