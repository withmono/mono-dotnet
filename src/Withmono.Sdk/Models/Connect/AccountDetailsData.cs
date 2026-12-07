using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of an Account Details response (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.AccountDetailsAsync"/>).
    /// </summary>
    public sealed class AccountDetailsData : MonoModel
    {
        /// <summary>The account.</summary>
        [JsonProperty("account")]
        public AccountDetailsAccount? Account { get; set; }

        /// <summary>The customer who owns the account.</summary>
        [JsonProperty("customer")]
        public AccountDetailsCustomer? Customer { get; set; }

        /// <summary>The data status and how the account was linked.</summary>
        [JsonProperty("meta")]
        public AccountDetailsMeta? Meta { get; set; }
    }
}
