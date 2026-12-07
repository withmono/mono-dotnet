using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One bank account connected to a BVN (<see cref="FetchBvnDetailsData.BankAccounts"/>), returned for the <c>bank_accounts</c> scope.
    /// </summary>
    public sealed class FetchBvnDetailsBankAccount : MonoModel
    {
        /// <summary>The account holder's name.</summary>
        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The account type, e.g. <c>SAVINGS</c>.</summary>
        [JsonProperty("account_type")]
        public string? AccountType { get; set; }

        /// <summary>The account designation, e.g. <c>INDIVIDUAL</c>.</summary>
        [JsonProperty("account_designation")]
        public string? AccountDesignation { get; set; }

        /// <summary>The financial institution that holds the account.</summary>
        [JsonProperty("institution")]
        public FetchBvnDetailsInstitution? Institution { get; set; }
    }
}
