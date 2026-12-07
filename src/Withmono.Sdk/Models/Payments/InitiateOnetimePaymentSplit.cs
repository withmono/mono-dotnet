using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The split configuration of a one-time payment, sent in <see cref="InitiateOnetimePaymentRequest"/> and echoed in <see cref="InitiateOnetimePaymentData"/>.
    /// </summary>
    public sealed class InitiateOnetimePaymentSplit : MonoModel
    {
        /// <summary>The split type: <c>percentage</c> or <c>fixed</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>Who bears the fee: <c>sub_accounts</c> or <c>business</c>.</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary>How the payout is distributed across sub-accounts.</summary>
        [JsonProperty("distribution")]
        public IList<InitiateOnetimePaymentSplitDistribution>? Distribution { get; set; }
    }
}
