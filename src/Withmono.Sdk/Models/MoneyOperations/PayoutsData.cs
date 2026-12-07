using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The <c>data</c> of a Payouts response
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.PayoutsAsync"/>).
    /// </summary>
    public sealed class PayoutsData : MonoModel
    {
        /// <summary>The payouts on this page.</summary>
        [JsonProperty("payouts")]
        public IReadOnlyList<PayoutsItem>? Payouts { get; set; }
    }
}
