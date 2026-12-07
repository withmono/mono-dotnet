using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of an Account Reauthorisation response.
    /// </summary>
    public sealed class AccountReauthorisationData : MonoModel
    {
        /// <summary>The Mono Connect URL to send the customer to.</summary>
        [JsonProperty("mono_url")]
        public string? MonoUrl { get; set; }

        /// <summary>The customer id.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        /// <summary>The account id being reauthorised.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>The reference passed in the request.</summary>
        [JsonProperty("meta")]
        public ConnectAuthMeta? Meta { get; set; }

        /// <summary>The scope, <c>reauth</c>.</summary>
        [JsonProperty("scope")]
        public string? Scope { get; set; }

        /// <summary>The institution of the account.</summary>
        [JsonProperty("institution")]
        public ConnectAuthInstitution? Institution { get; set; }

        /// <summary>The redirect URL passed in the request.</summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }

        /// <summary>Whether the link is multi-use.</summary>
        [JsonProperty("is_multi")]
        public bool? IsMulti { get; set; }

        /// <summary>When the link was created (ISO 8601).</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }
    }
}
