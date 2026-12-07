using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Create Account Linking Session response (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.CreateAccountLinkingSessionAsync"/>).
    /// </summary>
    public sealed class CreateAccountLinkingSessionData : MonoModel
    {
        /// <summary>The created session.</summary>
        [JsonProperty("session")]
        public ConnectPartnersSession? Session { get; set; }

        /// <summary>The login form to render for the institution.</summary>
        [JsonProperty("ui")]
        public ConnectPartnersForm? Ui { get; set; }
    }
}
