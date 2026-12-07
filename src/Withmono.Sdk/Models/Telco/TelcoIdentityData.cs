using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The whole body of a Telco Identity response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoIdentityAsync"/>); the docs show it without the standard envelope.
    /// </summary>
    public sealed class TelcoIdentityData : MonoModel
    {
        /// <summary>The account holder's full name (<c>fullName</c>).</summary>
        [JsonProperty("fullName")]
        public string? FullName { get; set; }

        /// <summary>The phone number, e.g. <c>+2347033445599</c>.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The gender, e.g. <c>male</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The BVN. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("bvn")]
        public JToken? Bvn { get; set; }

        /// <summary>The date of birth, e.g. <c>1997-08-07T00:00:00.000Z</c>.</summary>
        [JsonProperty("dob")]
        public string? Dob { get; set; }

        /// <summary>When the identity record was created (ISO 8601).</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>When the identity record was last updated (ISO 8601).</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
