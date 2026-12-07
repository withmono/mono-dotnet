using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of an Initiate BVN Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupBvnResource.InitiateBvnLookupAsync"/>).
    /// </summary>
    public sealed class InitiateBvnLookupRequest : MonoModel
    {
        /// <summary>Required. The bank verification number (11 digits) to look up.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>Optional. What to retrieve: <c>identity</c> (the default) or <c>bank_accounts</c> (all accounts connected to the BVN).</summary>
        [JsonProperty("scope")]
        public string? Scope { get; set; }
    }
}
