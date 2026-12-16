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

        /// <summary>Required. The account number that receives the split payments. Mono's reference leaves it untagged, but the Split Payments guide requires it.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }
    }
}
