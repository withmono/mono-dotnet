using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Poll PDF Status response (<see cref="Withmono.Sdk.Connect.IConnectStatementsResource.PollPdfStatusAsync"/>).
    /// </summary>
    public sealed class PollPdfStatusData : MonoModel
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
