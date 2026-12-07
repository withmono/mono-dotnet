using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of an Initiate BVN Lookup response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupBvnResource.InitiateBvnLookupAsync"/>).
    /// </summary>
    public sealed class InitiateBvnLookupData : MonoModel
    {
        /// <summary>The session id of this BVN lookup. Pass it as the <c>sessionId</c> argument (the <c>x-session-id</c> header) of &lt;see cref="Withmono.Sdk.Lookup.ILookupBvnResource.VerifyBvnOtpAsync"/&gt; and &lt;see cref="Withmono.Sdk.Lookup.ILookupBvnResource.FetchBvnDetailsAsync"/&gt;.</summary>
        [JsonProperty("session_id")]
        public string? SessionId { get; set; }

        /// <summary>The BVN that was submitted.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>The verification methods the user can choose from to receive the OTP.</summary>
        [JsonProperty("methods")]
        public IReadOnlyList<InitiateBvnLookupMethod>? Methods { get; set; }
    }
}
