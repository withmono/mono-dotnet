using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The <c>data</c> of a Balance Inquiry response (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.BalanceInquiryAsync"/>).
    /// </summary>
    public sealed class BalanceInquiryData : MonoModel
    {
        /// <summary>The mandate id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>Whether the account holds at least the requested amount. Only returned when an amount was sent.</summary>
        [JsonProperty("has_sufficient_balance")]
        public bool? HasSufficientBalance { get; set; }

        /// <summary>The account balance, exactly as returned by Mono. Only returned when no amount was sent.</summary>
        [JsonProperty("account_balance")]
        public decimal? AccountBalance { get; set; }

        [JsonProperty("account_details")]
        public DirectDebitAccountDetails? AccountDetails { get; set; }
    }
}
