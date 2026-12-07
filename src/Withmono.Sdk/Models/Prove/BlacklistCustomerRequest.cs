using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The JSON body of Blacklist Customer (<see cref="Withmono.Sdk.Prove.IProveResource.BlacklistCustomerAsync"/>).
    /// </summary>
    public sealed class BlacklistCustomerRequest : MonoModel
    {
        /// <summary>Required. The reference of the customer.</summary>
        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>Required. The reason for blacklisting the customer.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }

        /// <summary>Required. The blacklist reason code: <c>101</c> legal violations, <c>102</c> reports from external agencies, <c>103</c> association with blacklisted entities, <c>104</c> use of verified account for fraudulent activity, <c>105</c> fraudulent claims against verified identity.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
    }
}
