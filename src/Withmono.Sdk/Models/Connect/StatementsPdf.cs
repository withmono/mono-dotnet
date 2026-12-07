using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The PDF job returned by a Statements request with <c>output=pdf</c>.
    /// </summary>
    public sealed class StatementsPdf : MonoModel
    {
        /// <summary>The PDF job id; pass it to Poll PDF Status.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The job status, e.g. <c>BUILDING</c>, <c>BUILT</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The URL of the PDF statement.</summary>
        [JsonProperty("path")]
        public string? Path { get; set; }
    }
}
