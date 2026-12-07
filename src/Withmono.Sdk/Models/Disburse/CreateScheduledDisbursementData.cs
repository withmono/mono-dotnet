using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Create Scheduled Disbursement response.
    /// </summary>
    public sealed class CreateScheduledDisbursementData : MonoModel
    {
        /// <summary>The disbursement batch id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The disbursement reference sent in the request.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The batch status; the documented example shows <c>created</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }
    }
}
