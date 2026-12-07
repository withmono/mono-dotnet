using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The body of Toggle Partial Sweep (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.TogglePartialSweepAsync"/>).
    /// </summary>
    public sealed class TogglePartialSweepRequest : MonoModel
    {
        /// <summary>Required. True to enable Partial Sweep, false to disable it.</summary>
        [JsonProperty("allow_partial_sweep")]
        public bool? AllowPartialSweep { get; set; }
    }
}
