using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// A bank account as returned by Direct Debit balance inquiries and debits
    /// (<c>account_details</c>, <c>beneficiary</c>).
    /// </summary>
    public sealed class DirectDebitAccountDetails : MonoModel
    {
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        [JsonProperty("bank_name")]
        public string? BankName { get; set; }
    }
}
