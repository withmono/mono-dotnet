using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The <c>account</c> of a <see cref="TelcoDetailsData"/>.
    /// </summary>
    public sealed class TelcoDetailsAccount : MonoModel
    {
        /// <summary>The account id (<c>id</c>, as the sandbox returns it; the docs show <c>_id</c>).</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The telco provider.</summary>
        [JsonProperty("institution")]
        public TelcoDetailsInstitution? Institution { get; set; }

        /// <summary>The account holder's name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The connected phone number, e.g. <c>+2347012345678</c> (<c>account_number</c>, as the sandbox returns
        /// it; the docs show <c>accountNumber</c>).
        /// </summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The account type, e.g. <c>telecom_account</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The main balance, exactly as returned by Mono (the docs do not state the unit).</summary>
        [JsonProperty("balance")]
        public decimal? Balance { get; set; }

        /// <summary>The ISO 4217 currency code, e.g. <c>NGN</c>.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The BVN. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("bvn")]
        public JToken? Bvn { get; set; }
    }
}
