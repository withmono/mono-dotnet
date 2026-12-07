using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Misc
{
    /// <summary>
    /// A supported institution: an item of the <c>data</c> of a Bank Coverage response (<see cref="Withmono.Sdk.Misc.IMiscResource.BankCoverageAsync"/>).
    /// </summary>
    public sealed class BankCoverageItem : MonoModel
    {
        /// <summary>The institution id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The institution name, e.g. <c>Jaiz Bank</c>.</summary>
        [JsonProperty("institution")]
        public string? Institution { get; set; }

        /// <summary>The banking type, e.g. <c>PERSONAL_BANKING</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The NIP code, e.g. <c>000006</c>.</summary>
        [JsonProperty("nip_code")]
        public string? NipCode { get; set; }

        /// <summary>The bank code, e.g. <c>301</c>.</summary>
        [JsonProperty("bank_code")]
        public string? BankCode { get; set; }

        /// <summary>The country code, e.g. <c>ng</c>.</summary>
        [JsonProperty("country")]
        public string? Country { get; set; }

        /// <summary>The authentication methods the institution supports.</summary>
        [JsonProperty("auth_methods")]
        public IReadOnlyList<BankCoverageAuthMethod>? AuthMethods { get; set; }

        /// <summary>The product scopes the institution supports.</summary>
        [JsonProperty("scope")]
        public IReadOnlyList<BankCoverageScope>? Scope { get; set; }
    }
}
