using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>institution</c> of a <see cref="ProveCustomerAccount"/>.
    /// </summary>
    public sealed class ProveCustomerAccountInstitution : MonoModel
    {
        /// <summary>The institution name, e.g. <c>FCMB</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The bank code, e.g. <c>214</c>.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The NIP code, e.g. <c>000003</c>.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }
    }
}
