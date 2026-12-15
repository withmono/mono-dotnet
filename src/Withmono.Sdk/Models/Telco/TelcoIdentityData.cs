using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The data of a Telco Identity response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoIdentityAsync"/>): the envelope's <c>data</c>, or the whole body when it has no envelope.
    /// Field names follow the sandbox, which differs from the docs (e.g. <c>full_name</c>, not <c>fullName</c>).
    /// </summary>
    public sealed class TelcoIdentityData : MonoModel
    {
        /// <summary>The account holder's full name (<c>full_name</c>, as the sandbox returns it; the docs show <c>fullName</c>).</summary>
        [JsonProperty("full_name")]
        public string? FullName { get; set; }

        /// <summary>The email address. Not in the docs; returned by the sandbox.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The phone number, e.g. <c>+2347033445599</c> or <c>08012345678</c>.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The NIN. Not in the docs and null in the sandbox, so it is kept as raw JSON.</summary>
        [JsonProperty("nin")]
        public JToken? Nin { get; set; }

        /// <summary>The gender, e.g. <c>male</c> or <c>Male</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The BVN. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("bvn")]
        public JToken? Bvn { get; set; }

        /// <summary>Whether the identity is verified. Not in the docs; returned by the sandbox.</summary>
        [JsonProperty("verified")]
        public bool? Verified { get; set; }

        /// <summary>The date of birth, e.g. <c>1997-08-07T00:00:00.000Z</c> or <c>1997-08-07</c>.</summary>
        [JsonProperty("dob")]
        public string? Dob { get; set; }

        /// <summary>The marital status, e.g. <c>Single</c>. Not in the docs; returned by the sandbox.</summary>
        [JsonProperty("marital_status")]
        public string? MaritalStatus { get; set; }

        /// <summary>The first address line. Not in the docs; returned by the sandbox.</summary>
        [JsonProperty("address_line1")]
        public string? AddressLine1 { get; set; }

        /// <summary>The second address line. Not in the docs; returned by the sandbox (null there).</summary>
        [JsonProperty("address_line2")]
        public string? AddressLine2 { get; set; }

        /// <summary>When the identity record was created (ISO 8601).</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>When the identity record was last updated (ISO 8601).</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
