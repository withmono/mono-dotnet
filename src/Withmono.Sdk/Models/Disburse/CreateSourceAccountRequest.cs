using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The JSON body of Create Source Account.
    /// </summary>
    public sealed class CreateSourceAccountRequest : MonoModel
    {
        /// <summary>Required. The id of your application, from the dashboard.</summary>
        [JsonProperty("app")]
        public string? App { get; set; }

        /// <summary>Required. The bank account number to be linked.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>Required. The NIBSS bank code of the bank.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>Required. The email address of a member of your app dashboard.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }
    }
}
