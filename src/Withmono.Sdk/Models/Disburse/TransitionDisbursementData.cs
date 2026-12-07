using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Transition Disbursement response.
    /// </summary>
    public sealed class TransitionDisbursementData : MonoModel
    {
        /// <summary>The new batch status: <c>processing</c> after <c>trigger</c>, <c>cancelled</c> after <c>cancel</c> in the documented examples.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The disbursement batch id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
    }
}
