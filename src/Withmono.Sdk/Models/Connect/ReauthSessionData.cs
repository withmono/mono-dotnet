using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Reauth Session response (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.ReauthSessionAsync"/>).
    /// </summary>
    public sealed class ReauthSessionData : MonoModel
    {
        /// <summary>The next step: <c>99</c> login complete, <c>101</c> multiple accounts found (account selection required), <c>102</c> additional input required, <c>400</c> invalid input or connection error.</summary>
        [JsonProperty("responseCode")]
        public int? ResponseCode { get; set; }

        /// <summary>The reauthorisation code, when no further input is required.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }

        /// <summary>The further input (e.g. an OTP) to collect, when required.</summary>
        [JsonProperty("userInput")]
        public ConnectPartnersForm? UserInput { get; set; }

        /// <summary>The reauth session, when further input is required. Its id is the <c>x-session-id</c> of Reauth Login.</summary>
        [JsonProperty("session")]
        public ConnectPartnersSession? Session { get; set; }
    }
}
