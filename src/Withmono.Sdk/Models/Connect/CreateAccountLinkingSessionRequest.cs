using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of Create Account Linking Session (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.CreateAccountLinkingSessionAsync"/>).
    /// </summary>
    public sealed class CreateAccountLinkingSessionRequest : MonoModel
    {
        /// <summary>Required. The customer linking the account.</summary>
        [JsonProperty("customer")]
        public CreateAccountLinkingSessionCustomer? Customer { get; set; }

        /// <summary>Required. The session scope, e.g. <c>financial_data</c>.</summary>
        [JsonProperty("scope")]
        public string? Scope { get; set; }

        /// <summary>The id of the institution, from the bank listing (Bank Coverage) endpoint.</summary>
        [JsonProperty("institution")]
        public string? Institution { get; set; }

        /// <summary>The auth method of the institution: <c>mobile_banking</c> or <c>internet_banking</c>.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }
    }
}
