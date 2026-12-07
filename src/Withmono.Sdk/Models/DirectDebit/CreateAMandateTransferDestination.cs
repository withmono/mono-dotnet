using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// A bank account the customer can transfer the authorisation amount to
    /// (<c>transfer_destinations[]</c> of <see cref="CreateAMandateData"/>).
    /// </summary>
    public sealed class CreateAMandateTransferDestination : MonoModel
    {
        [JsonProperty("bank_name")]
        public string? BankName { get; set; }

        /// <summary>The destination account number (Mono's example returns it as a JSON number; it is read as a string).</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>URL of the bank's icon.</summary>
        [JsonProperty("icon")]
        public string? Icon { get; set; }

        /// <summary>The bank's brand colour, e.g. <c>#081A6F</c>.</summary>
        [JsonProperty("primary_color")]
        public string? PrimaryColor { get; set; }
    }
}
