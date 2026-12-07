using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The biometrics of a Mashup Lookup result (<see cref="MashupLookupData.Biometrics"/>).
    /// </summary>
    public sealed class MashupLookupBiometrics : MonoModel
    {
        /// <summary>The user's photo, base64-encoded.</summary>
        [JsonProperty("photo")]
        public string? Photo { get; set; }
    }
}
