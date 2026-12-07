using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The <c>meta</c> of a <see cref="TelcoDetailsData"/>.
    /// </summary>
    public sealed class TelcoDetailsMeta : MonoModel
    {
        /// <summary>The data status, e.g. <c>AVAILABLE</c>.</summary>
        [JsonProperty("data_status")]
        public string? DataStatus { get; set; }

        /// <summary>The authentication method, e.g. <c>mobile_banking</c>.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }
    }
}
