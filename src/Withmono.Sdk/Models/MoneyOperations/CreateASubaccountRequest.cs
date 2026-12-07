using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The body of Create a Sub-Account
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.CreateASubaccountAsync"/>).
    /// </summary>
    public sealed class CreateASubaccountRequest : MonoModel
    {
        /// <summary>Required. The NIP code of the destination bank.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }

        /// <summary>The account number payments will be split to.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }
    }
}
