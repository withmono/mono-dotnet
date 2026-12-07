using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>institution</c> object of an Initiate Account Linking request.
    /// </summary>
    public sealed class InitiateAccountLinkingInstitution : MonoModel
    {
        /// <summary>The id of the institution, from the bank listing endpoint.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The auth method of the institution: <c>mobile_banking</c> or <c>internet_banking</c>.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }
    }
}
