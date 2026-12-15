using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of an Income Records response (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.IncomeRecordsAsync"/>):
    /// the account's income record. Mono's sandbox returns a single object here, although the API reference shows a list.
    /// </summary>
    public sealed class IncomeRecordsData : MonoModel
    {
        /// <summary>The income analysis.</summary>
        [JsonProperty("income")]
        public IncomeRecordsIncome? Income { get; set; }

        /// <summary>The id of the app the record belongs to.</summary>
        [JsonProperty("app")]
        public string? App { get; set; }

        /// <summary>When the record was created (ISO 8601).</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>When the record was last updated (ISO 8601).</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }
    }
}
