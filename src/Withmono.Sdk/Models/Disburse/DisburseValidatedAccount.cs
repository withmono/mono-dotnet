using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// An entry of <c>valid_accounts</c> or <c>invalid_accounts</c> in an add/update distribution response. Invalid entries carry fewer fields in the documented examples.
    /// </summary>
    public sealed class DisburseValidatedAccount : MonoModel
    {
        /// <summary>The distribution id (shown on valid accounts only).</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The recipient's bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The recipient's account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The resolved account name (shown on valid accounts only).</summary>
        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        /// <summary>The beneficiary id (shown on valid accounts only).</summary>
        [JsonProperty("beneficiary_id")]
        public string? BeneficiaryId { get; set; }

        /// <summary>The recipient's email.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The distribution reference.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }
    }
}
