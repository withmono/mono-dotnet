using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// A recipient's bank account in a create-disbursement request (<c>distribution[].account</c>).
    /// </summary>
    public sealed class DisburseRecipientAccount : MonoModel
    {
        /// <summary>Required. The recipient's account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>Required. The recipient's bank code.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }
    }
}
