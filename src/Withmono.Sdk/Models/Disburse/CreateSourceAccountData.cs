using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The <c>data</c> of a Create Source Account response.
    /// </summary>
    public sealed class CreateSourceAccountData : MonoModel
    {
        /// <summary>The source account id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The URL where the account owner authorises the mandate.</summary>
        [JsonProperty("mandate_activation_url")]
        public string? MandateActivationUrl { get; set; }
    }
}
