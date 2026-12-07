using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The account a payout was settled to (<see cref="PayoutsItem"/>).
    /// </summary>
    public sealed class PayoutsSettledAccount : MonoModel
    {
        /// <summary>The beneficiary bank.</summary>
        [JsonProperty("beneficiary_bank")]
        public string? BeneficiaryBank { get; set; }

        /// <summary>The beneficiary account name.</summary>
        [JsonProperty("beneficiary_account_name")]
        public string? BeneficiaryAccountName { get; set; }

        /// <summary>The beneficiary account number.</summary>
        [JsonProperty("beneficiary_account_number")]
        public string? BeneficiaryAccountNumber { get; set; }
    }
}
