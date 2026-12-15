using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// One balance of a telco account: an item of the Telco Balances response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoBalancesAsync"/>).
    /// </summary>
    public sealed class TelcoBalancesItem : MonoModel
    {
        /// <summary>The balance id (<c>id</c>, as the sandbox returns it; the docs show <c>_id</c>).</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The balance name, e.g. <c>Main Balance</c>, <c>Data Bundle</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The balance type. Documented values: <c>currency</c>, <c>voice</c>, <c>data</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The balance value, exactly as returned by Mono, in the unit given by <see cref="Unit"/>.</summary>
        [JsonProperty("value")]
        public decimal? Value { get; set; }

        /// <summary>The unit of <see cref="Value"/>, e.g. <c>ngn</c>, <c>minutes</c>, <c>gb</c>.</summary>
        [JsonProperty("unit")]
        public string? Unit { get; set; }
    }
}
