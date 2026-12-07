using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>data</c> of an Initiate Prove response (<see cref="Withmono.Sdk.Prove.IProveResource.InitiateProveAsync"/>).
    /// </summary>
    public sealed class InitiateProveData : MonoModel
    {
        /// <summary>The Prove session id, also used as the request id of the Prove SDK widget.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The id of the customer.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        /// <summary>The URL the customer opens to complete the verification.</summary>
        [JsonProperty("mono_url")]
        public string? MonoUrl { get; set; }

        /// <summary>The reference supplied when the session was initiated.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The URL the customer is redirected to after verification.</summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }

        /// <summary>Whether bank account details are verified.</summary>
        [JsonProperty("bank_accounts")]
        public bool? BankAccounts { get; set; }

        /// <summary>The KYC level: <c>tier_1</c>, <c>tier_2</c>, <c>tier_3</c> or <c>custom</c>.</summary>
        [JsonProperty("kyc_level")]
        public string? KycLevel { get; set; }

        /// <summary>The identity checks configured for a <c>custom</c> KYC level, e.g. <c>bvn</c>, <c>address</c>.</summary>
        [JsonProperty("identities")]
        public IReadOnlyList<string>? Identities { get; set; }

        /// <summary>Whether the customer is currently blacklisted.</summary>
        [JsonProperty("is_blacklisted")]
        public bool? IsBlacklisted { get; set; }

        /// <summary>How many times the customer has been blacklisted.</summary>
        [JsonProperty("blacklist_count")]
        public int? BlacklistCount { get; set; }

        /// <summary>True for a live session, false for sandbox.</summary>
        [JsonProperty("live_mode")]
        public bool? LiveMode { get; set; }
    }
}
