using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Fetch Source Account response.
    /// </summary>
    public sealed class FetchSourceAccountData : MonoModel
    {
        /// <summary>The source account id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The id of the business the account belongs to. Returned by Mono's sandbox but not in the documented example.</summary>
        [JsonProperty("business")]
        public string? Business { get; set; }

        /// <summary>The id of the application the account belongs to.</summary>
        [JsonProperty("app")]
        public string? App { get; set; }

        /// <summary>The account holder's name.</summary>
        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        /// <summary>The bank account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The NIBSS bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>Whether the account's mandate is ready to be debited.</summary>
        [JsonProperty("ready_to_debit")]
        public bool? ReadyToDebit { get; set; }

        /// <summary>The ids of the mandates attached to the account. Returned by Mono's sandbox (empty there) but not in the documented example.</summary>
        [JsonProperty("mandate_ids")]
        public IReadOnlyList<string>? MandateIds { get; set; }

        /// <summary>The account status; the documented examples show <c>enabled</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>ISO 8601 timestamp, exactly as returned.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>ISO 8601 timestamp, exactly as returned.</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
