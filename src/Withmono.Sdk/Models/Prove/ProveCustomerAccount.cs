using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// An item of the <c>accounts</c> of a <see cref="ProveCustomer"/>.
    /// </summary>
    public sealed class ProveCustomerAccount : MonoModel
    {
        /// <summary>The account name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }

        /// <summary>The access granted on the account, e.g. <c>view</c>.</summary>
        [JsonProperty("access_type")]
        public IReadOnlyList<string>? AccessType { get; set; }

        /// <summary>The institution holding the account.</summary>
        [JsonProperty("institution")]
        public ProveCustomerAccountInstitution? Institution { get; set; }
    }
}
