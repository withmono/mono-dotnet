using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a NIN Lookup response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.NinLookupAsync"/>).
    /// Covers the plain response and the two <c>output=pdf</c> variants shown in the docs.
    /// </summary>
    public sealed class NinLookupData : MonoModel
    {
        /// <summary>The PDF generation job; only present when the lookup was requested with <c>output=pdf</c>.</summary>
        [JsonProperty("pdf")]
        public NinLookupPdf? Pdf { get; set; }

        /// <summary>The country of birth.</summary>
        [JsonProperty("birthcountry")]
        public string? BirthCountry { get; set; }

        /// <summary>The date of birth, as returned by Mono (the documented examples use <c>DD-MM-YYYY</c>).</summary>
        [JsonProperty("birthdate")]
        public string? BirthDate { get; set; }

        /// <summary>The local government area of birth.</summary>
        [JsonProperty("birthlga")]
        public string? BirthLga { get; set; }

        /// <summary>The state of birth.</summary>
        [JsonProperty("birthstate")]
        public string? BirthState { get; set; }

        /// <summary>The educational level, e.g. <c>tertiary</c>.</summary>
        [JsonProperty("educationallevel")]
        public string? EducationalLevel { get; set; }

        /// <summary>The email address; may be an empty string.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The employment status, e.g. <c>employed</c>.</summary>
        [JsonProperty("employmentstatus")]
        public string? EmploymentStatus { get; set; }

        /// <summary>The first name.</summary>
        [JsonProperty("firstname")]
        public string? FirstName { get; set; }

        /// <summary>The gender, e.g. <c>m</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The height (JSON name <c>heigth</c>, as documented).</summary>
        [JsonProperty("heigth")]
        public string? Height { get; set; }

        /// <summary>The marital status, e.g. <c>single</c>.</summary>
        [JsonProperty("maritalstatus")]
        public string? MaritalStatus { get; set; }

        /// <summary>The middle name.</summary>
        [JsonProperty("middlename")]
        public string? MiddleName { get; set; }

        /// <summary>The national identification number.</summary>
        [JsonProperty("nin")]
        public string? Nin { get; set; }

        /// <summary>Next of kin: address line 1.</summary>
        [JsonProperty("nok_address1")]
        public string? NokAddress1 { get; set; }

        /// <summary>Next of kin: address line 2.</summary>
        [JsonProperty("nok_address2")]
        public string? NokAddress2 { get; set; }

        /// <summary>Next of kin: first name.</summary>
        [JsonProperty("nok_firstname")]
        public string? NokFirstName { get; set; }

        /// <summary>Next of kin: local government area.</summary>
        [JsonProperty("nok_lga")]
        public string? NokLga { get; set; }

        /// <summary>Next of kin: middle name.</summary>
        [JsonProperty("nok_middlename")]
        public string? NokMiddleName { get; set; }

        /// <summary>Next of kin: postal code.</summary>
        [JsonProperty("nok_postalcode")]
        public string? NokPostalCode { get; set; }

        /// <summary>Next of kin: state.</summary>
        [JsonProperty("nok_state")]
        public string? NokState { get; set; }

        /// <summary>Next of kin: surname.</summary>
        [JsonProperty("nok_surname")]
        public string? NokSurname { get; set; }

        /// <summary>Next of kin: town.</summary>
        [JsonProperty("nok_town")]
        public string? NokTown { get; set; }

        /// <summary>The <c>ospokenlang</c> field, as returned by Mono (not described in the docs).</summary>
        [JsonProperty("ospokenlang")]
        public string? OSpokenLang { get; set; }

        /// <summary>The <c>pfirstname</c> field, as returned by Mono (not described in the docs).</summary>
        [JsonProperty("pfirstname")]
        public string? PFirstName { get; set; }

        /// <summary>The photo, base64-encoded.</summary>
        [JsonProperty("photo")]
        public string? Photo { get; set; }

        /// <summary>The <c>pmiddlename</c> field, as returned by Mono (not described in the docs).</summary>
        [JsonProperty("pmiddlename")]
        public string? PMiddleName { get; set; }

        /// <summary>The profession.</summary>
        [JsonProperty("profession")]
        public string? Profession { get; set; }

        /// <summary>The <c>psurname</c> field, as returned by Mono (not described in the docs).</summary>
        [JsonProperty("psurname")]
        public string? PSurname { get; set; }

        /// <summary>The religion.</summary>
        [JsonProperty("religion")]
        public string? Religion { get; set; }

        /// <summary>The residence address.</summary>
        [JsonProperty("residence_address")]
        public string? ResidenceAddress { get; set; }

        /// <summary>The residence local government area.</summary>
        [JsonProperty("residence_lga")]
        public string? ResidenceLga { get; set; }

        /// <summary>The residence state.</summary>
        [JsonProperty("residence_state")]
        public string? ResidenceState { get; set; }

        /// <summary>The residence town.</summary>
        [JsonProperty("residence_town")]
        public string? ResidenceTown { get; set; }

        /// <summary>The residence status, e.g. <c>birth</c>.</summary>
        [JsonProperty("residencestatus")]
        public string? ResidenceStatus { get; set; }

        /// <summary>The local government area of origin.</summary>
        [JsonProperty("self_origin_lga")]
        public string? SelfOriginLga { get; set; }

        /// <summary>The place of origin.</summary>
        [JsonProperty("self_origin_place")]
        public string? SelfOriginPlace { get; set; }

        /// <summary>The state of origin.</summary>
        [JsonProperty("self_origin_state")]
        public string? SelfOriginState { get; set; }

        /// <summary>The signature, base64-encoded.</summary>
        [JsonProperty("signature")]
        public string? Signature { get; set; }

        /// <summary>The spoken language.</summary>
        [JsonProperty("spoken_language")]
        public string? SpokenLanguage { get; set; }

        /// <summary>The surname.</summary>
        [JsonProperty("surname")]
        public string? Surname { get; set; }

        /// <summary>The phone number.</summary>
        [JsonProperty("telephoneno")]
        public string? TelephoneNo { get; set; }

        /// <summary>The title, e.g. <c>mr</c>.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }

        /// <summary>The <c>userid</c> field, as returned by Mono (not described in the docs).</summary>
        [JsonProperty("userid")]
        public string? UserId { get; set; }

        /// <summary>The virtual NIN; may be an empty string.</summary>
        [JsonProperty("vnin")]
        public string? VNin { get; set; }

        /// <summary>The maiden name. Not in the docs' examples; returned by Mono's sandbox (as <c>null</c>).</summary>
        [JsonProperty("maiden_name")]
        public string? MaidenName { get; set; }

        /// <summary>The <c>nspokenlang</c> field. Not in the docs' examples; returned by Mono's sandbox (as <c>null</c>).</summary>
        [JsonProperty("nspokenlang")]
        public string? NSpokenLang { get; set; }

        /// <summary>The state of origin. Not in the docs' examples; returned by Mono's sandbox.</summary>
        [JsonProperty("state_of_origin")]
        public string? StateOfOrigin { get; set; }

        /// <summary>The local government area of origin. Not in the docs' examples; returned by Mono's sandbox (as <c>null</c>).</summary>
        [JsonProperty("lga_origin")]
        public string? LgaOrigin { get; set; }

        /// <summary>The central id (JSON name <c>central_iD</c>, as documented).</summary>
        [JsonProperty("central_iD")]
        public string? CentralId { get; set; }

        /// <summary>The tracking id.</summary>
        [JsonProperty("tracking_id")]
        public string? TrackingId { get; set; }
    }
}
