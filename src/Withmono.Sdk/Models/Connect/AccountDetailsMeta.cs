using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>meta</c> object of an Account Details response.
    /// </summary>
    public sealed class AccountDetailsMeta : MonoModel
    {
        /// <summary>The data status: <c>AVAILABLE</c>, <c>PARTIAL</c>, <c>UNAVAILABLE</c>, <c>FAILED</c> (or <c>PROCESSING</c> while data is still being fetched).</summary>
        [JsonProperty("data_status")]
        public string? DataStatus { get; set; }

        /// <summary>The auth method used: <c>mobile_banking</c> or <c>internet_banking</c>.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }

        /// <summary>What was actually fetched, e.g. <c>identity</c>, <c>balance</c>, <c>transactions</c>.</summary>
        [JsonProperty("retrieved_data")]
        public IReadOnlyList<string>? RetrievedData { get; set; }

        /// <summary>The reference passed when the account was linked.</summary>
        [JsonProperty("ref")]
        public string? Ref { get; set; }
    }
}
