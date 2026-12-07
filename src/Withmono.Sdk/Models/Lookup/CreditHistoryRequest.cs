using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a Credit History request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.CreditHistoryAsync"/>).
    /// </summary>
    public sealed class CreditHistoryRequest : MonoModel
    {
        /// <summary>Required. The bank verification number (BVN) of the user.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }
    }
}
