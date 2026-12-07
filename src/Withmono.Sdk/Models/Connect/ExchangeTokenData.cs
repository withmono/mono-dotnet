using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of an Exchange Token response.
    /// </summary>
    public sealed class ExchangeTokenData : MonoModel
    {
        /// <summary>The account id that identifies the authenticated account.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
    }
}
