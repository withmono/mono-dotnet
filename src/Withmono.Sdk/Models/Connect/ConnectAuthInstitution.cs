using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>institution</c> object of account linking and reauthorisation responses (empty when no institution was preselected).
    /// </summary>
    public sealed class ConnectAuthInstitution : MonoModel
    {
        /// <summary>The institution id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The auth method: <c>mobile_banking</c>, <c>internet_banking</c>, or an auth method id as shown in the reauthorisation example.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }
    }
}
