using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// A customer's shared Prove details: the <c>data</c> of Fetch Customer Details
    /// (<see cref="Withmono.Sdk.Prove.IProveResource.FetchCustomerDetailsAsync"/>) and each item of Fetch All Shared Customers Details
    /// (<see cref="Withmono.Sdk.Prove.IProveResource.FetchAllSharedCustomersDetailsAsync"/>).
    /// </summary>
    public sealed class ProveCustomer : MonoModel
    {
        /// <summary>The Prove session id, e.g. <c>PRVJM0POABY04</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The status of the shared data, e.g. <c>active</c>.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }

        /// <summary>The reference supplied when the Prove session was initiated.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The data access the customer granted.</summary>
        [JsonProperty("data_access")]
        public ProveCustomerDataAccess? DataAccess { get; set; }

        /// <summary>The customer's personal information.</summary>
        [JsonProperty("personal_info")]
        public ProveCustomerPersonalInfo? PersonalInfo { get; set; }

        /// <summary>The customer's verified identities.</summary>
        [JsonProperty("identities")]
        public IReadOnlyList<ProveCustomerIdentity>? Identities { get; set; }

        /// <summary>The customer's shared bank accounts.</summary>
        [JsonProperty("accounts")]
        public IReadOnlyList<ProveCustomerAccount>? Accounts { get; set; }

        /// <summary>Whether the customer is currently blacklisted.</summary>
        [JsonProperty("is_blacklisted")]
        public bool? IsBlacklisted { get; set; }

        /// <summary>How many times the customer has been blacklisted.</summary>
        [JsonProperty("blacklist_count")]
        public int? BlacklistCount { get; set; }
    }
}
