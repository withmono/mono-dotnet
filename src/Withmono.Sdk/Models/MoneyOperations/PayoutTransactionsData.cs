using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The <c>data</c> of a Payout Transactions response
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.PayoutTransactionsAsync"/>).
    /// </summary>
    public sealed class PayoutTransactionsData : MonoModel
    {
        /// <summary>The payments that make up the payout.</summary>
        [JsonProperty("payments")]
        public IReadOnlyList<PayoutTransactionsPayment>? Payments { get; set; }
    }
}
