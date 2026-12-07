using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Lookup Company Profile response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupCacResource.LookupCompanyProfileAsync"/>).
    /// </summary>
    public sealed class LookupCompanyProfileData : MonoModel
    {
        [JsonProperty("approved_name")]
        public string? ApprovedName { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("nature_of_business_name")]
        public JToken? NatureOfBusinessName { get; set; }

        /// <summary>ISO 8601 timestamp, as returned by CAC.</summary>
        [JsonProperty("registration_date")]
        public string? RegistrationDate { get; set; }

        [JsonProperty("rc_number")]
        public string? RcNumber { get; set; }

        /// <summary>The CAC id of the company.</summary>
        [JsonProperty("id")]
        public long? Id { get; set; }

        /// <summary>e.g. <c>BUSINESS_NAME</c>.</summary>
        [JsonProperty("classification")]
        public string? Classification { get; set; }

        [JsonProperty("classification_id")]
        public int? ClassificationId { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("registration_approved")]
        public bool? RegistrationApproved { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("delisting_status")]
        public JToken? DelistingStatus { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("company_type_name")]
        public JToken? CompanyTypeName { get; set; }

        [JsonProperty("branch_address")]
        public string? BranchAddress { get; set; }

        /// <summary>ISO 8601 timestamp, as returned by CAC.</summary>
        [JsonProperty("business_commencement_date")]
        public string? BusinessCommencementDate { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("head_office_address")]
        public JToken? HeadOfficeAddress { get; set; }

        [JsonProperty("objectives")]
        public string? Objectives { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("lga")]
        public string? Lga { get; set; }

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("address")]
        public string? Address { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }

        [JsonProperty("business_email")]
        public string? BusinessEmail { get; set; }

        [JsonProperty("business_address")]
        public string? BusinessAddress { get; set; }

        /// <summary>The company's tax identification number.</summary>
        [JsonProperty("tax_id")]
        public string? TaxId { get; set; }

        [JsonProperty("directors")]
        public IReadOnlyList<LookupCompanyProfileAffiliate>? Directors { get; set; }

        [JsonProperty("shareholders")]
        public IReadOnlyList<LookupCompanyProfileAffiliate>? Shareholders { get; set; }
    }
}
