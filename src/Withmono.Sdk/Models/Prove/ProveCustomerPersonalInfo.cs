using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>personal_info</c> of a <see cref="ProveCustomer"/>.
    /// </summary>
    public sealed class ProveCustomerPersonalInfo : MonoModel
    {
        /// <summary>The first name.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>The middle name.</summary>
        [JsonProperty("middle_name")]
        public string? MiddleName { get; set; }

        /// <summary>The last name.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        /// <summary>The customer's next of kin.</summary>
        [JsonProperty("next_of_kin")]
        public ProveCustomerNextOfKin? NextOfKin { get; set; }

        /// <summary>The customer's email addresses.</summary>
        [JsonProperty("email_addresses")]
        public IReadOnlyList<string>? EmailAddresses { get; set; }

        /// <summary>The customer's phone numbers, e.g. <c>+2348123456789</c>.</summary>
        [JsonProperty("phone_numbers")]
        public IReadOnlyList<string>? PhoneNumbers { get; set; }

        /// <summary>An alternate phone number. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("alternate_phone_number")]
        public JToken? AlternatePhoneNumber { get; set; }

        /// <summary>The date of birth, e.g. <c>2000-01-01</c>.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }

        /// <summary>The gender, e.g. <c>m</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The state of origin. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("state_of_origin")]
        public JToken? StateOfOrigin { get; set; }

        /// <summary>The state of residence. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("state_of_residence")]
        public JToken? StateOfResidence { get; set; }

        /// <summary>The local government area of origin. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("lga_of_origin")]
        public JToken? LgaOfOrigin { get; set; }

        /// <summary>The local government area of residence. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("lga_of_residence")]
        public JToken? LgaOfResidence { get; set; }

        /// <summary>The city. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("city")]
        public JToken? City { get; set; }

        /// <summary>The nationality, e.g. <c>nigeria</c>.</summary>
        [JsonProperty("nationality")]
        public string? Nationality { get; set; }

        /// <summary>The marital status, e.g. <c>SINGLE</c>.</summary>
        [JsonProperty("marital_status")]
        public string? MaritalStatus { get; set; }

        /// <summary>The first address line. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("address_line_1")]
        public JToken? AddressLine1 { get; set; }

        /// <summary>The second address line. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("address_line_2")]
        public JToken? AddressLine2 { get; set; }
    }
}
