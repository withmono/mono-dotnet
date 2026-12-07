using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// A director or shareholder inside a Lookup Company Profile response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupCacResource.LookupCompanyProfileAsync"/>).
    /// This is a flattened form of the affiliate record: <c>affiliate_type_fk</c> is a plain string here.
    /// </summary>
    public sealed class LookupCompanyProfileAffiliate : MonoModel
    {
        /// <summary>Null in the documented example; a number on the other CAC operations.</summary>
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("surname")]
        public string? Surname { get; set; }

        [JsonProperty("firstname")]
        public string? Firstname { get; set; }

        [JsonProperty("other_name")]
        public string? OtherName { get; set; }

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonProperty("gender")]
        public string? Gender { get; set; }

        [JsonProperty("former_name")]
        public string? FormerName { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("occupation")]
        public string? Occupation { get; set; }

        [JsonProperty("rc_number")]
        public string? RcNumber { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("lga")]
        public string? Lga { get; set; }

        [JsonProperty("form_type")]
        public string? FormType { get; set; }

        [JsonProperty("identity_number")]
        public string? IdentityNumber { get; set; }

        /// <summary>Number of shares allotted (the API spells the field <c>num_shares_alloted</c>).</summary>
        [JsonProperty("num_shares_alloted")]
        public long? NumSharesAlloted { get; set; }

        [JsonProperty("type_of_shares")]
        public string? TypeOfShares { get; set; }

        /// <summary>ISO 8601 timestamp, as returned by CAC.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }

        /// <summary>e.g. <c>ACTIVE</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>ISO 8601 timestamp, as returned by CAC.</summary>
        [JsonProperty("date_of_appointment")]
        public string? DateOfAppointment { get; set; }

        [JsonProperty("nationality")]
        public string? Nationality { get; set; }

        [JsonProperty("address")]
        public string? Address { get; set; }

        [JsonProperty("postcode")]
        public string? Postcode { get; set; }

        [JsonProperty("street_number")]
        public string? StreetNumber { get; set; }

        [JsonProperty("affiliates_residential_address")]
        public string? AffiliatesResidentialAddress { get; set; }

        [JsonProperty("affiliates_psc_information")]
        public long? AffiliatesPscInformation { get; set; }

        /// <summary>The role as a plain string: <c>DIRECTOR</c> or <c>SHAREHOLDER</c>.</summary>
        [JsonProperty("affiliate_type_fk")]
        public string? AffiliateTypeFk { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("country_fk")]
        public JToken? CountryFk { get; set; }

        [JsonProperty("is_chairman")]
        public bool? IsChairman { get; set; }
    }
}
