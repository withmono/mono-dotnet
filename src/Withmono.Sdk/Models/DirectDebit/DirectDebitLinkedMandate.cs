using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// A mandate created on another bank account linked to the customer's BVN
    /// (<c>linked_mandates</c> of a Mono Sweep mandate).
    /// </summary>
    public sealed class DirectDebitLinkedMandate : MonoModel
    {
        /// <summary>The linked mandate id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The mandate status, e.g. <c>approved</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("ready_to_debit")]
        public bool? ReadyToDebit { get; set; }

        [JsonProperty("account_name")]
        public string? AccountName { get; set; }

        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        [JsonProperty("institution")]
        public DirectDebitInstitution? Institution { get; set; }
    }
}
