using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The JSON body of Initiate Prove (<see cref="Withmono.Sdk.Prove.IProveResource.InitiateProveAsync"/>).
    /// </summary>
    public sealed class InitiateProveRequest : MonoModel
    {
        /// <summary>Required. The customer to verify.</summary>
        [JsonProperty("customer")]
        public InitiateProveCustomer? Customer { get; set; }

        /// <summary>Required. A unique identifier for the verification session, e.g. <c>test-reference-41</c>.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Required. The KYC level: <c>tier_1</c>, <c>tier_2</c>, <c>tier_3</c> or <c>custom</c>.</summary>
        [JsonProperty("kyc_level")]
        public string? KycLevel { get; set; }

        /// <summary>Required when <see cref="KycLevel"/> is <c>custom</c>: the identity checks to run. Documented values: <c>bvn</c>, <c>nin</c>, <c>address</c>, <c>passport</c>, <c>drivers_license</c>; at least one of <c>bvn</c> or <c>nin</c> must be included. It must not be empty when <see cref="KycLevel"/> is <c>custom</c>; the SDK throws <see cref="System.ArgumentException"/> before sending when it is null or empty there.</summary>
        [JsonProperty("identities")]
        public IList<string>? Identities { get; set; }

        /// <summary>
        /// Required. <c>true</c> to have the customer's bank account details verified and returned after the
        /// verification, <c>false</c> to leave them out. The SDK throws <see cref="System.ArgumentException"/> before
        /// sending when it is null, because Mono rejects a request without it (400 "bank_accounts should not be empty,
        /// bank_accounts must be a boolean value").
        /// </summary>
        [JsonProperty("bank_accounts")]
        public bool? BankAccounts { get; set; }

        /// <summary>The URL to redirect the user to after verification, e.g. <c>https://mono.co</c>.</summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }
    }
}
