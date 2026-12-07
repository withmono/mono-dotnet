using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of an Account Identity response (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.AccountIdentityAsync"/>).
    /// </summary>
    public sealed class AccountIdentityData : MonoModel
    {
        /// <summary>The customer's full name.</summary>
        [JsonProperty("full_name")]
        public string? FullName { get; set; }

        /// <summary>The customer's email address (listed in the identity guide; absent from the API reference example).</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The bank verification number.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>The phone number.</summary>
        [JsonProperty("phone")]
        public string? Phone { get; set; }

        /// <summary>The gender, e.g. <c>Male</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The date of birth, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("dob")]
        public string? Dob { get; set; }

        /// <summary>The home address.</summary>
        [JsonProperty("address_line1")]
        public string? AddressLine1 { get; set; }

        /// <summary>The state of origin.</summary>
        [JsonProperty("state_of_origin")]
        public string? StateOfOrigin { get; set; }

        /// <summary>The local government area of origin.</summary>
        [JsonProperty("lga_of_origin")]
        public string? LgaOfOrigin { get; set; }

        /// <summary>The marital status, e.g. <c>Single</c>.</summary>
        [JsonProperty("marital_status")]
        public string? MaritalStatus { get; set; }

        /// <summary>Whether the identity is verified.</summary>
        [JsonProperty("verified")]
        public bool? Verified { get; set; }

        /// <summary>When the identity record was created (ISO 8601).</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>When the identity record was last updated (ISO 8601).</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
