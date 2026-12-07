using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The <c>data</c> of a Refund response
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.RefundAsync"/>).
    /// </summary>
    public sealed class RefundData : MonoModel
    {
        /// <summary>The payment id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The reference of the refunded payment.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Whether the payment was refunded.</summary>
        [JsonProperty("refunded")]
        public bool? Refunded { get; set; }

        /// <summary>The refunded amount in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("refunded_amount")]
        public decimal? RefundedAmount { get; set; }

        /// <summary>The account the refund was sent to.</summary>
        [JsonProperty("beneficiary")]
        public RefundBeneficiary? Beneficiary { get; set; }
    }
}
