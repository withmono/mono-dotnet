using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The whole body of a Telco Token exchange response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoTokenExchangeAsync"/>); the docs show it without the standard envelope.
    /// </summary>
    public sealed class TelcoTokenExchangeData : MonoModel
    {
        /// <summary>The permanent telco account id, used as the <c>id</c> of the other Telco operations.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
    }
}
