using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The body of Refund
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.RefundAsync"/>).
    /// </summary>
    public sealed class RefundRequest : MonoModel
    {
        /// <summary>Required. The reference of the payment to refund.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Where the refund is deducted from: <c>wallet</c> or <c>payout</c>. Mono defaults to <c>payout</c>.</summary>
        [JsonProperty("source")]
        public string? Source { get; set; }
    }
}
