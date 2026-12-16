using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of the <c>POST /v3/lookup/bvn</c> operation
    /// (<see cref="Withmono.Sdk.Lookup.ILookupBvnResource.FetchBvnAsync"/>).
    /// <para>This route is not in Mono's API reference, so its fields are not documented by Mono. Send any other field
    /// Mono expects through <see cref="MonoModel.AdditionalProperties"/>; they are sent as top-level JSON fields.</para>
    /// </summary>
    public sealed class FetchBvnRequest : MonoModel
    {
        /// <summary>The 11-digit BVN to look up. Overrides an <c>AdditionalProperties["bvn"]</c> entry; only one <c>bvn</c> key is sent.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }
    }
}
