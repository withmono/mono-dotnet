using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The JSON body of Transition Disbursement.
    /// </summary>
    public sealed class TransitionDisbursementRequest : MonoModel
    {
        /// <summary>Required. The action to perform: <c>trigger</c> or <c>cancel</c>.</summary>
        [JsonProperty("action")]
        public string? Action { get; set; }
    }
}
