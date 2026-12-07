using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Reauth Login response (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.ReauthLoginAsync"/>).
    /// </summary>
    public sealed class ReauthLoginData : MonoModel
    {
        /// <summary>The reauthorisation code.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }

        /// <summary>Set when Mono returns the response code inside <c>data</c> (as in the reauth guide); the API reference shows it at the top level instead (<see cref="MonoResponse.ResponseCode"/>). The next step: <c>99</c> login complete, <c>101</c> multiple accounts found (account selection required), <c>102</c> additional input required, <c>400</c> invalid input or connection error.</summary>
        [JsonProperty("responseCode")]
        public int? ResponseCode { get; set; }
    }
}
