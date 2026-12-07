using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of Reauth Login (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.ReauthLoginAsync"/>). Add any field other than username and password through <see cref="MonoModel.AdditionalProperties"/>.
    /// </summary>
    public sealed class ReauthLoginRequest : MonoModel
    {
        /// <summary>Required. The username or account number of the customer's bank account.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }

        /// <summary>Required. The password of the customer's bank account.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
    }
}
