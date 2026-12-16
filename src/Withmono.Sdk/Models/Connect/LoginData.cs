using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Login response (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.LoginAsync"/>). Which properties are set depends on the outcome, reported by <c>responseCode</c>: inside <c>data</c> (<see cref="ResponseCode"/>, as the sandbox returns it) or at the top level (<see cref="MonoResponse.ResponseCode"/>, a string): <c>99</c> login complete (<see cref="Code"/>), <c>101</c> multiple accounts (<see cref="Accounts"/>), <c>102</c> additional input required (<see cref="UserInput"/>).
    /// </summary>
    public sealed class LoginData : MonoModel
    {
        /// <summary>
        /// The next step, when Mono returns it inside <c>data</c> (the sandbox does): <c>99</c> login complete
        /// (<see cref="Code"/>), <c>101</c> pick an account (<see cref="Accounts"/>), <c>102</c> more input
        /// (<see cref="UserInput"/>).
        /// </summary>
        [JsonProperty("responseCode")]
        public int? ResponseCode { get; set; }

        /// <summary>The authorisation code to exchange for an account id (Exchange Token), when the login is complete.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }

        /// <summary>The user's accounts, when one must be selected with Commit Session.</summary>
        [JsonProperty("accounts")]
        public IReadOnlyList<LoginAccount>? Accounts { get; set; }

        /// <summary>The further input (e.g. an OTP) to collect and send with Commit Session.</summary>
        [JsonProperty("userInput")]
        public ConnectPartnersForm? UserInput { get; set; }

        /// <summary>The session details, as shown in the API reference example.</summary>
        [JsonProperty("login")]
        public ConnectPartnersSession? Login { get; set; }

        /// <summary>The login form, as shown in the API reference example.</summary>
        [JsonProperty("ui")]
        public ConnectPartnersForm? Ui { get; set; }
    }
}
