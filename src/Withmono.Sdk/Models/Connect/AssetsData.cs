using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of an Assets response (<see cref="Withmono.Sdk.Connect.IConnectInvestmentsResource.AssetsAsync"/>).
    /// </summary>
    public sealed class AssetsData : MonoModel
    {
        /// <summary>The id of the assets record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The total balances across all assets: an object keyed by currency (e.g. <c>_u_s_d</c>), exactly as returned.</summary>
        [JsonProperty("balances")]
        public JToken? Balances { get; set; }

        /// <summary>The assets.</summary>
        [JsonProperty("assets")]
        public IReadOnlyList<AssetsItem>? Assets { get; set; }
    }
}
