using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The bank of an Account Number Lookup result (<see cref="AccountNumberLookupData.Bank"/>).
    /// </summary>
    public sealed class AccountNumberLookupBank : MonoModel
    {
        /// <summary>The bank's name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The bank's NIP code, e.g. <c>000015</c>.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
    }
}
