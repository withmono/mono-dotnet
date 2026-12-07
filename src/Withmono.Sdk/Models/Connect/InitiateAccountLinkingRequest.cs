using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of an Initiate Account Linking request (<see cref="Withmono.Sdk.Connect.IConnectAuthResource.InitiateAccountLinkingAsync"/>).
    /// </summary>
    public sealed class InitiateAccountLinkingRequest : MonoModel
    {
        /// <summary>Required. The customer linking the account.</summary>
        [JsonProperty("customer")]
        public InitiateAccountLinkingCustomer? Customer { get; set; }

        /// <summary>Optional reference for the linking.</summary>
        [JsonProperty("meta")]
        public ConnectAuthMeta? Meta { get; set; }

        /// <summary>Required. Fixed to <c>auth</c> for account linking; initialised to that value.</summary>
        [JsonProperty("scope")]
        public string? Scope { get; set; } = "auth";

        /// <summary>Optional institution to preselect.</summary>
        [JsonProperty("institution")]
        public InitiateAccountLinkingInstitution? Institution { get; set; }

        /// <summary>Required. A valid URL (including <c>https://</c>) the user is redirected to after a successful or failed linking.</summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }
    }
}
