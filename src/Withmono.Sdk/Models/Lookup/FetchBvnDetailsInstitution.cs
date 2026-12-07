using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The financial institution of a bank account connected to a BVN (<see cref="FetchBvnDetailsBankAccount.Institution"/>).
    /// </summary>
    public sealed class FetchBvnDetailsInstitution : MonoModel
    {
        /// <summary>The official name of the financial institution.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The internal branch identifier associated with the account.</summary>
        [JsonProperty("branch")]
        public string? Branch { get; set; }

        /// <summary>The 3 to 5-digit code assigned by the CBN, e.g. <c>058</c>, <c>00711</c>.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The NIBSS Instant Payment identifier, e.g. <c>000013</c>. May be null when the bank is not yet mapped by Mono; fall back to &lt;see cref="BankCode"/&gt; or &lt;see cref="Name"/&gt;.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }
    }
}
