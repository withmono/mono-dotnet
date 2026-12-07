using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a NIN Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.NinLookupAsync"/>).
    /// </summary>
    public sealed class NinLookupRequest : MonoModel
    {
        /// <summary>Required. The user's national identification number (NIN).</summary>
        [JsonProperty("nin")]
        public string? Nin { get; set; }

        /// <summary>Optional. The user's date of birth in <c>YYYY-MM-DD</c> format, e.g. <c>2000-01-13</c>.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }
    }
}
