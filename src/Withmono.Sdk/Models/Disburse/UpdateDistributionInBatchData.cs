using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of an Update Distribution In Batch response: the outcome of validating the submitted recipient accounts.
    /// </summary>
    public sealed class UpdateDistributionInBatchData : MonoModel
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

        /// <summary>Whether the update was applied. Mono's sandbox returns <c>{"success": true, "message": ...}</c> here, not the documented validation shape.</summary>
        [JsonProperty("success")]
        public bool? Success { get; set; }

        /// <summary>Mono's message for the update.</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
    }
}
