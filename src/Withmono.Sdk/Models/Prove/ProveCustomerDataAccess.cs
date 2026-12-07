using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// The <c>data_access</c> of a <see cref="ProveCustomer"/>.
    /// </summary>
    public sealed class ProveCustomerDataAccess : MonoModel
    {
        /// <summary>When the data was last accessed. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("last_access_date")]
        public JToken? LastAccessDate { get; set; }

        /// <summary>The start of a time-limited access. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("start_date")]
        public JToken? StartDate { get; set; }

        /// <summary>The end of a time-limited access. Null in every documented example, so it is kept as raw JSON.</summary>
        [JsonProperty("end_date")]
        public JToken? EndDate { get; set; }

        /// <summary>The access type, e.g. <c>permanent</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }
}
