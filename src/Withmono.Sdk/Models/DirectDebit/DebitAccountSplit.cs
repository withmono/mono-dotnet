using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// Split payment configuration (<c>split</c> of <see cref="DebitAccountRequest"/>).
    /// </summary>
    public sealed class DebitAccountSplit : MonoModel
    {
        /// <summary>The split type: <c>percentage</c> or <c>fixed</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>Who bears the fee of the split: <c>sub_accounts</c> or <c>business</c>.</summary>
        [JsonProperty("fee_bearer")]
        public string? FeeBearer { get; set; }

        /// <summary>How the debit is distributed between sub-accounts.</summary>
        [JsonProperty("distribution")]
        public IList<DebitAccountSplitDistribution>? Distribution { get; set; }
    }
}
