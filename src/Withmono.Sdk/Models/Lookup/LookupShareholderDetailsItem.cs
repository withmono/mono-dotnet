using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One shareholder in the <c>data</c> array of a Lookup Shareholder Details response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupCacResource.LookupShareholderDetailsAsync"/>).
    /// </summary>
    public sealed class LookupShareholderDetailsItem : MonoModel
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

        /// <summary>The official email address of the business.</summary>
        [JsonProperty("business_email")]
        public string? BusinessEmail { get; set; }

        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        [JsonProperty("gender")]
        public string? Gender { get; set; }

        [JsonProperty("former_nationality")]
        public string? FormerNationality { get; set; }

        [JsonProperty("age")]
        public int? Age { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("occupation")]
        public string? Occupation { get; set; }

        [JsonProperty("former_name")]
        public string? FormerName { get; set; }

        [JsonProperty("corporation_name")]
        public string? CorporationName { get; set; }

        [JsonProperty("rc_number")]
        public string? RcNumber { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("corporation_company")]
        public JToken? CorporationCompany { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("pobox")]
        public JToken? Pobox { get; set; }

        [JsonProperty("accreditationnumber")]
        public string? AccreditationNumber { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("is_lawyer")]
        public JToken? IsLawyer { get; set; }

        [JsonProperty("last_visit")]
        public long? LastVisit { get; set; }

        /// <summary>The identity document type, e.g. <c>International Passport</c>.</summary>
        [JsonProperty("form_type")]
        public string? FormType { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("is_presenter")]
        public JToken? IsPresenter { get; set; }

        [JsonProperty("is_chairman")]
        public bool? IsChairman { get; set; }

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
        [JsonProperty("date_of_termination")]
        public string? DateOfTermination { get; set; }

        /// <summary>ISO 8601 timestamp, as returned by CAC.</summary>
        [JsonProperty("date_of_appointment")]
        public string? DateOfAppointment { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("date_of_change_of_address")]
        public JToken? DateOfChangeOfAddress { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("former_address")]
        public JToken? FormerAddress { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("former_postal")]
        public JToken? FormerPostal { get; set; }

        [JsonProperty("former_surname")]
        public string? FormerSurname { get; set; }

        [JsonProperty("former_first_name")]
        public string? FormerFirstName { get; set; }

        [JsonProperty("former_other_name")]
        public string? FormerOtherName { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("date_of_status_change")]
        public JToken? DateOfStatusChange { get; set; }

        [JsonProperty("identity_number")]
        public string? IdentityNumber { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("identity_issue_state")]
        public JToken? IdentityIssueState { get; set; }

        [JsonProperty("other_directorship_details")]
        public string? OtherDirectorshipDetails { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("portal_user_fk")]
        public JToken? PortalUserFk { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("affiliates_fk")]
        public JToken? AffiliatesFk { get; set; }

        [JsonProperty("process_type_fk")]
        public LookupCacProcessType? ProcessTypeFk { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("company")]
        public JToken? Company { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("same_person_as_fk")]
        public JToken? SamePersonAsFk { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("nature_of_app_or_discharge")]
        public JToken? NatureOfAppOrDischarge { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("is_designated")]
        public JToken? IsDesignated { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("end_of_appointment")]
        public JToken? EndOfAppointment { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("appointed_by")]
        public JToken? AppointedBy { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("date_of_deed_of_discharge")]
        public JToken? DateOfDeedOfDischarge { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("date_of_resolution")]
        public JToken? DateOfResolution { get; set; }

        /// <summary>
        /// The country name, for example <c>NIGERIA</c>. Mono returns a string here, although the API reference example shows an object.
        /// </summary>
        [JsonProperty("country_fk")]
        public string? CountryFk { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("country_of_residence")]
        public JToken? CountryOfResidence { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("is_carried_over_from_name_avai")]
        public JToken? IsCarriedOverFromNameAvai { get; set; }

        [JsonProperty("lga")]
        public string? Lga { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("corporation_registration_date")]
        public JToken? CorporationRegistrationDate { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("is_company_deleted")]
        public JToken? IsCompanyDeleted { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("government_organisation_name")]
        public JToken? GovernmentOrganisationName { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("foreign_organisation_name")]
        public JToken? ForeignOrganisationName { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("company_street_address")]
        public JToken? CompanyStreetAddress { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("company_state")]
        public JToken? CompanyState { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("company_city")]
        public JToken? CompanyCity { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("is_corporate")]
        public JToken? IsCorporate { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("county_of_incorporation_fk")]
        public JToken? CountyOfIncorporationFk { get; set; }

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

        /// <summary>Untyped: the documented examples show null, a number and (on other CAC operations) an address string.</summary>
        [JsonProperty("affiliates_residential_address")]
        public JToken? AffiliatesResidentialAddress { get; set; }

        [JsonProperty("affiliates_psc_information")]
        public long? AffiliatesPscInformation { get; set; }

        /// <summary>An empty array in every documented example, so it is left untyped.</summary>
        [JsonProperty("legal_owners_of_interests")]
        public JToken? LegalOwnersOfInterests { get; set; }

        /// <summary>An empty array in every documented example, so it is left untyped.</summary>
        [JsonProperty("legal_owners_of_voting_rights")]
        public JToken? LegalOwnersOfVotingRights { get; set; }

        /// <summary>An empty array in every documented example, so it is left untyped.</summary>
        [JsonProperty("stock_exchange_soes")]
        public JToken? StockExchangeSoes { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("approved_for_notice_of_psc")]
        public JToken? ApprovedForNoticeOfPsc { get; set; }

        [JsonProperty("company_address2")]
        public string? CompanyAddress2 { get; set; }

        [JsonProperty("full_address2")]
        public string? FullAddress2 { get; set; }

        /// <summary>
        /// The affiliate type, for example <c>DIRECTOR</c>, <c>SECRETARY_COMPANY</c> or <c>SHAREHOLDER</c>.
        /// Mono returns a string here, although the API reference example shows an object.
        /// </summary>
        [JsonProperty("affiliate_type_fk")]
        public string? AffiliateTypeFk { get; set; }
    }
}
