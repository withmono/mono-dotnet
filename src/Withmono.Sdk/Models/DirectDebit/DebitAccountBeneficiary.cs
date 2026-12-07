using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The destination account of a direct-to-beneficiary debit (<c>beneficiary</c> of <see cref="DebitAccountRequest"/>).
    /// </summary>
    public sealed class DebitAccountBeneficiary : MonoModel
    {
        /// <summary>The destination bank account number (NUBAN), e.g. <c>0131863463</c>.</summary>
        [JsonProperty("nuban")]
        public string? Nuban { get; set; }

        /// <summary>The NIP code of the destination bank, e.g. <c>000013</c>.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }
    }
}
