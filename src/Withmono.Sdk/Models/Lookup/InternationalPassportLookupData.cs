using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of an International Passport Lookup response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.InternationalPassportLookupAsync"/>).
    /// Covers both response shapes shown in the docs: the current one (<c>passport_number</c>) and the older one
    /// (<c>number</c>, <c>reference_id</c>, <c>mobile</c>).
    /// </summary>
    public sealed class InternationalPassportLookupData : MonoModel
    {
        /// <summary>The passport number.</summary>
        [JsonProperty("passport_number")]
        public string? PassportNumber { get; set; }

        /// <summary>The passport number in the older response shape.</summary>
        [JsonProperty("number")]
        public string? Number { get; set; }

        /// <summary>A reference id; only shown in the older response shape.</summary>
        [JsonProperty("reference_id")]
        public string? ReferenceId { get; set; }

        /// <summary>The date the passport was issued, as returned by Mono (the older documented example uses <c>DD/MM/YYYY</c>).</summary>
        [JsonProperty("issued_date")]
        public string? IssuedDate { get; set; }

        /// <summary>The date the passport expires, as returned by Mono (the older documented example uses <c>DD/MM/YYYY</c>).</summary>
        [JsonProperty("expiry_date")]
        public string? ExpiryDate { get; set; }

        /// <summary>The document type, e.g. <c>Standard E-passport</c>.</summary>
        [JsonProperty("document_type")]
        public string? DocumentType { get; set; }

        /// <summary>The place of issue.</summary>
        [JsonProperty("issued_at")]
        public string? IssuedAt { get; set; }

        /// <summary>The holder's first name.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>The holder's last name.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        /// <summary>The holder's middle name.</summary>
        [JsonProperty("middle_name")]
        public string? MiddleName { get; set; }

        /// <summary>The holder's date of birth, as returned by Mono (the documented examples use <c>DD/MM/YYYY</c>).</summary>
        [JsonProperty("dob")]
        public string? Dob { get; set; }

        /// <summary>The holder's gender, e.g. <c>Male</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The holder's photo (base64 or data URI); may be null.</summary>
        [JsonProperty("photo")]
        public string? Photo { get; set; }

        /// <summary>The holder's signature (base64 or data URI); may be null.</summary>
        [JsonProperty("signature")]
        public string? Signature { get; set; }

        /// <summary>The holder's mobile number; only shown in the older response shape.</summary>
        [JsonProperty("mobile")]
        public string? Mobile { get; set; }
    }
}
