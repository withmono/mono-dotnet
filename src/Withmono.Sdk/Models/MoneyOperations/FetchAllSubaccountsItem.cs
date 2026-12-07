using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// One sub-account in a Fetch all Sub-Accounts response
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.FetchAllSubaccountsAsync"/>).
    /// </summary>
    public sealed class FetchAllSubaccountsItem : MonoModel
    {
        /// <summary>The sub-account id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The sub-account status, e.g. <c>active</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The account name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account category, e.g. <c>sub_account</c>.</summary>
        [JsonProperty("category")]
        public string? Category { get; set; }

        /// <summary>The bank name.</summary>
        [JsonProperty("bank_name")]
        public string? BankName { get; set; }

        /// <summary>The bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The NIBSS (NIP) code of the bank.</summary>
        [JsonProperty("nibss_code")]
        public string? NibssCode { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>An ISO 8601 timestamp, exactly as returned by Mono.</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
