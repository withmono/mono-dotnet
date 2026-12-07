using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of an Account Reauthorisation request (<see cref="Withmono.Sdk.Connect.IConnectAuthResource.AccountReauthorisationAsync"/>).
    /// </summary>
    public sealed class AccountReauthorisationRequest : MonoModel
    {
        /// <summary>Required. The account id returned from token exchange.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }

        /// <summary>Required. Fixed to <c>reauth</c> for reauthorisation; initialised to that value.</summary>
        [JsonProperty("scope")]
        public string? Scope { get; set; } = "reauth";

        /// <summary>Optional reference for the reauthorisation.</summary>
        [JsonProperty("meta")]
        public ConnectAuthMeta? Meta { get; set; }

        /// <summary>Required. A valid URL (including <c>https://</c>) the user is redirected to after a successful or failed reauthorisation.</summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }
    }
}
