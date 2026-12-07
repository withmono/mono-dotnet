using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The <c>data</c> of a Fetch all Payments response
    /// (<see cref="Withmono.Sdk.Payments.IPaymentsResource.FetchAllPaymentsAsync"/>).
    /// </summary>
    public sealed class FetchAllPaymentsData : MonoModel
    {
        /// <summary>The payments on this page.</summary>
        [JsonProperty("payments")]
        public IReadOnlyList<FetchAllPaymentsPayment>? Payments { get; set; }
    }
}
