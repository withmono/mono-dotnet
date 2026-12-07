using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a Mashup Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.MashupLookupAsync"/>).
    /// </summary>
    public sealed class MashupLookupRequest : MonoModel
    {
        /// <summary>Required. The user's NIN.</summary>
        [JsonProperty("nin")]
        public string? Nin { get; set; }

        /// <summary>Required. The user's BVN.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>Required. The user's date of birth in <c>YYYY-MM-DD</c> format, e.g. <c>1960-10-01</c>.</summary>
        [JsonProperty("date_of_birth")]
        public string? DateOfBirth { get; set; }
    }
}
