using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The <c>data</c> of a Create a Sub-Account response
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.CreateASubaccountAsync"/>).
    /// </summary>
    public sealed class CreateASubaccountData : MonoModel
    {
        /// <summary>The sub-account id, used in split distributions.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The account name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The nip code.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }

        /// <summary>The bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }
    }
}
