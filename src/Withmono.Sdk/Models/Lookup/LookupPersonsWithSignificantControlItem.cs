using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One person in the <c>data</c> array of a Lookup Persons with Significant Control response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupCacResource.LookupPersonsWithSignificantControlAsync"/>).
    /// </summary>
    public sealed class LookupPersonsWithSignificantControlItem : MonoModel
    {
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

        /// <summary>The official email address of the business.</summary>
        [JsonProperty("business_email")]
        public string? BusinessEmail { get; set; }

        [JsonProperty("gender")]
        public string? Gender { get; set; }

        [JsonProperty("former_name")]
        public string? FormerName { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("occupation")]
        public string? Occupation { get; set; }

        [JsonProperty("corporation_name")]
        public string? CorporationName { get; set; }

        [JsonProperty("rc_number")]
        public string? RcNumber { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("lga")]
        public string? Lga { get; set; }

        /// <summary>The identity document type, e.g. <c>National ID</c>, <c>Passport</c>.</summary>
        [JsonProperty("form_type")]
        public string? FormType { get; set; }

        [JsonProperty("identity_number")]
        public string? IdentityNumber { get; set; }

        /// <summary>Number of shares allotted (the API spells the field <c>num_shares_alloted</c>).</summary>
        [JsonProperty("num_shares_alloted")]
        public long? NumSharesAlloted { get; set; }

        /// <summary>e.g. <c>ORDINARY</c>, <c>PREFERENCE</c>.</summary>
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

        /// <summary>The address of the business.</summary>
        [JsonProperty("business_address")]
        public string? BusinessAddress { get; set; }

        [JsonProperty("postcode")]
        public string? Postcode { get; set; }

        [JsonProperty("street_number")]
        public string? StreetNumber { get; set; }

        /// <summary>Untyped: an address string here, but null or a number on other CAC operations.</summary>
        [JsonProperty("affiliates_residential_address")]
        public JToken? AffiliatesResidentialAddress { get; set; }

        [JsonProperty("affiliates_psc_information")]
        public long? AffiliatesPscInformation { get; set; }

        /// <summary>
        /// The affiliate type, for example <c>DIRECTOR</c>, <c>SECRETARY_COMPANY</c> or <c>SHAREHOLDER</c>.
        /// Mono returns a string here, although the API reference example shows an object.
        /// </summary>
        [JsonProperty("affiliate_type_fk")]
        public string? AffiliateTypeFk { get; set; }

        /// <summary>
        /// The country name, for example <c>NIGERIA</c>. Mono returns a string here, although the API reference example shows an object.
        /// </summary>
        [JsonProperty("country_fk")]
        public string? CountryFk { get; set; }

        [JsonProperty("is_chairman")]
        public bool? IsChairman { get; set; }
    }
}
