using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of an Add Distributions to Batch response: the outcome of validating the submitted recipient accounts.
    /// </summary>
    public sealed class AddDistributionsToBatchData : MonoModel
    {
        /// <summary>The outcome reported inside <c>data</c>, e.g. <c>successful</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>How many submitted accounts were valid and invalid.</summary>
        [JsonProperty("summary")]
        public DisburseDistributionSummary? Summary { get; set; }

        /// <summary>The accounts that passed validation.</summary>
        [JsonProperty("valid_accounts")]
        public IReadOnlyList<DisburseValidatedAccount>? ValidAccounts { get; set; }

        /// <summary>The accounts that failed validation.</summary>
        [JsonProperty("invalid_accounts")]
        public IReadOnlyList<DisburseValidatedAccount>? InvalidAccounts { get; set; }
    }
}
