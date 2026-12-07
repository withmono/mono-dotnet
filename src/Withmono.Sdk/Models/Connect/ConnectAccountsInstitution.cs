using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The financial institution of a linked account, as returned by Account Details and Get Customer Accounts.
    /// </summary>
    public sealed class ConnectAccountsInstitution : MonoModel
    {
        /// <summary>The institution id (returned by Get Customer Accounts only).</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The institution name, e.g. <c>GTBank</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The institution's bank code; null for institutions without one.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The banking type, e.g. <c>PERSONAL_BANKING</c>, <c>BUSINESS_BANKING</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }
}
