using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The <c>meta</c> of a <see cref="TelcoDetailsData"/>.
    /// </summary>
    public sealed class TelcoDetailsMeta : MonoModel
    {
        /// <summary>The data status, e.g. <c>AVAILABLE</c>.</summary>
        [JsonProperty("data_status")]
        public string? DataStatus { get; set; }

        /// <summary>The authentication method, e.g. <c>mobile_banking</c>.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }

        /// <summary>
        /// The kinds of data retrieved for the account, e.g. <c>identity</c>, <c>balance</c>. Not in the docs;
        /// returned by the sandbox.
        /// </summary>
        [JsonProperty("retrieved_data")]
        public IReadOnlyList<string>? RetrievedData { get; set; }
    }
}
