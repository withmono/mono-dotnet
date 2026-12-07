using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Mashup Lookup response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.MashupLookupAsync"/>).
    /// </summary>
    public sealed class MashupLookupData : MonoModel
    {
        /// <summary>The user's personal information.</summary>
        [JsonProperty("personal_information")]
        public MashupLookupPersonalInformation? PersonalInformation { get; set; }

        /// <summary>The user's identification numbers.</summary>
        [JsonProperty("identification_numbers")]
        public MashupLookupIdentificationNumbers? IdentificationNumbers { get; set; }

        /// <summary>The user's residence information.</summary>
        [JsonProperty("residence_information")]
        public MashupLookupResidenceInformation? ResidenceInformation { get; set; }

        /// <summary>The user's biometrics.</summary>
        [JsonProperty("biometrics")]
        public MashupLookupBiometrics? Biometrics { get; set; }
    }
}
