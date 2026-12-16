using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of Login (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.LoginAsync"/>). The fields an institution expects are listed in the <c>ui.form</c> of the session; add any field other than username and password through <see cref="MonoModel.AdditionalProperties"/>.
    /// </summary>
    public sealed class LoginRequest : MonoModel
    {
        /// <summary>Required. The customer's bank login id, usually an email or account number.</summary>
        [JsonProperty("username")]
        public string? Username { get; set; }

        /// <summary>Required. The password of the customer's bank account.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
    }
}
