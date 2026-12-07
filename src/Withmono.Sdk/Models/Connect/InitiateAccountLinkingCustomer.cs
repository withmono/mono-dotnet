using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>customer</c> object of an Initiate Account Linking request.
    /// </summary>
    public sealed class InitiateAccountLinkingCustomer : MonoModel
    {
        /// <summary>Required unless <see cref="Id"/> is supplied. The name of the customer.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>Required unless <see cref="Id"/> is supplied. The email of the customer.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The id of an existing customer. When supplied, name and email are optional.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
    }
}
