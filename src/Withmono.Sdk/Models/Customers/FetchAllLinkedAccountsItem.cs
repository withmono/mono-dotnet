using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// One linked account in a Fetch all linked accounts response
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.FetchAllLinkedAccountsAsync"/>).
    /// </summary>
    public sealed class FetchAllLinkedAccountsItem : MonoModel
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

        /// <summary>How the account was linked, e.g. <c>internet_banking</c>.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }

        /// <summary>The data status of the account, e.g. <c>AVAILABLE</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The bvn.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>The account type, e.g. <c>DIGITAL_SAVINGS_ACCOUNT</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The financial institution of the account.</summary>
        [JsonProperty("institution")]
        public FetchAllLinkedAccountsInstitution? Institution { get; set; }

        /// <summary>The customer the account belongs to.</summary>
        [JsonProperty("customer")]
        public FetchAllLinkedAccountsCustomer? Customer { get; set; }
    }
}
