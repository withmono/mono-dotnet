using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The profile of a Credit History report (<see cref="CreditHistoryData.Profile"/>).
    /// </summary>
    public sealed class CreditHistoryProfile : MonoModel
    {
        /// <summary>The user's full name.</summary>
        [JsonProperty("full_name")]
        public string? FullName { get; set; }

        /// <summary>The user's date of birth, as returned by Mono (the documented example uses <c>DD-MM-YYYY</c>).</summary>
        [JsonProperty("dob")]
        public string? Dob { get; set; }

        /// <summary>The addresses reported for the user.</summary>
        [JsonProperty("address_history")]
        public IReadOnlyList<CreditHistoryAddress>? AddressHistory { get; set; }

        /// <summary>The email addresses reported for the user.</summary>
        [JsonProperty("email_addresses")]
        public IReadOnlyList<string>? EmailAddresses { get; set; }

        /// <summary>The phone numbers reported for the user.</summary>
        [JsonProperty("phone_numbers")]
        public IReadOnlyList<string>? PhoneNumbers { get; set; }

        /// <summary>The user's gender, e.g. <c>male</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The identification numbers reported for the user.</summary>
        [JsonProperty("identifications")]
        public IReadOnlyList<CreditHistoryIdentification>? Identifications { get; set; }
    }
}
