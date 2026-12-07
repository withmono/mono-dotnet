using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One business in the <c>data</c> array of a Lookup a Business response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupCacResource.LookupABusinessAsync"/>).
    /// </summary>
    public sealed class LookupABusinessItem : MonoModel
    {
        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("nature_of_business_name")]
        public JToken? NatureOfBusinessName { get; set; }

        [JsonProperty("classification_id")]
        public int? ClassificationId { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("delisting_status")]
        public JToken? DelistingStatus { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("company_type_name")]
        public JToken? CompanyTypeName { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        /// <summary>The CAC id of the company. Pass it (as a string) as the <c>id</c> of the company operations.</summary>
        [JsonProperty("id")]
        public long? Id { get; set; }

        /// <summary>e.g. <c>BUSINESS_NAME</c>.</summary>
        [JsonProperty("classification")]
        public string? Classification { get; set; }

        /// <summary>ISO 8601 timestamp, as returned by CAC.</summary>
        [JsonProperty("business_commencement_date")]
        public string? BusinessCommencementDate { get; set; }

        [JsonProperty("approved_name")]
        public string? ApprovedName { get; set; }

        [JsonProperty("branch_address")]
        public string? BranchAddress { get; set; }

        [JsonProperty("registration_approved")]
        public bool? RegistrationApproved { get; set; }

        /// <summary>Null in every documented example, so it is left untyped.</summary>
        [JsonProperty("head_office_address")]
        public JToken? HeadOfficeAddress { get; set; }

        [JsonProperty("objectives")]
        public string? Objectives { get; set; }

        /// <summary>ISO 8601 timestamp, as returned by CAC.</summary>
        [JsonProperty("registration_date")]
        public string? RegistrationDate { get; set; }

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("address")]
        public string? Address { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("lga")]
        public string? Lga { get; set; }

        [JsonProperty("rc_number")]
        public string? RcNumber { get; set; }

        [JsonProperty("state")]
        public string? State { get; set; }
    }
}
