using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of an Update Source Account response.
    /// </summary>
    public sealed class UpdateSourceAccountData : MonoModel
    {
        /// <summary>The source account id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The id of the application the account belongs to.</summary>
        [JsonProperty("app")]
        public string? App { get; set; }

        /// <summary>The bank account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The NIBSS bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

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
