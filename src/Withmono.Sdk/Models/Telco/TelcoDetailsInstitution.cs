using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The <c>account.institution</c> of a <see cref="TelcoDetailsData"/>.
    /// </summary>
    public sealed class TelcoDetailsInstitution : MonoModel
    {
        /// <summary>The telco provider's name, e.g. <c>Mtn</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The institution type, e.g. <c>PERSONAL_BANKING</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }
}
