using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// An account in a Get Customer Accounts response (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.GetCustomerAccountsAsync"/>).
    /// </summary>
    public sealed class GetCustomerAccountsItem : MonoModel
    {
        /// <summary>The account id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The account holder's name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The ISO 4217 currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The balance in the currency's minor unit (kobo for NGN), exactly as returned by Mono.</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }

        /// <summary>The auth method used: <c>mobile_banking</c> or <c>internet_banking</c>.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }

        /// <summary>The data status, e.g. <c>AVAILABLE</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The BVN as returned (may be <c>N/A</c>).</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>The account type, e.g. <c>SAVINGS ACCOUNT</c>, <c>WALLET_ACCOUNT</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The financial institution.</summary>
        [JsonProperty("institution")]
        public ConnectAccountsInstitution? Institution { get; set; }

        /// <summary>The customer who owns the account.</summary>
        [JsonProperty("customer")]
        public GetCustomerAccountsCustomer? Customer { get; set; }
    }
}
