using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a TIN Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.TinLookupAsync"/>).
    /// </summary>
    public sealed class TinLookupRequest : MonoModel
    {
        /// <summary>Required. The tax identification number, or the CAC RC number when &lt;see cref="Channel"/&gt; is the CAC channel.</summary>
        [JsonProperty("number")]
        public string? Number { get; set; }

        /// <summary>Required. The lookup channel: <c>TIN</c> or <c>CAC</c> (the integration guide writes them in lower case: <c>tin</c>, <c>cac</c>).</summary>
        [JsonProperty("channel")]
        public string? Channel { get; set; }
    }
}
