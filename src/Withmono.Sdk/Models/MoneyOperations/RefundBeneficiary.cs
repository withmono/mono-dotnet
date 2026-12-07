using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The account a refund was sent to (<see cref="RefundData"/>).
    /// </summary>
    public sealed class RefundBeneficiary : MonoModel
    {
        /// <summary>The name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The bank name.</summary>
        [JsonProperty("bank_name")]
        public string? BankName { get; set; }

        /// <summary>The bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }
    }
}
