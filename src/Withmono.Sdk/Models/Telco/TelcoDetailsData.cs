using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The data of a Telco Details response (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoDetailsAsync"/>): the envelope's <c>data</c>, or the whole body when it has no envelope.
    /// </summary>
    public sealed class TelcoDetailsData : MonoModel
    {
        /// <summary>Data status details of the account.</summary>
        [JsonProperty("meta")]
        public TelcoDetailsMeta? Meta { get; set; }

        /// <summary>The telco account.</summary>
        [JsonProperty("account")]
        public TelcoDetailsAccount? Account { get; set; }

        /// <summary>
        /// The customer linked to the account. Not in the docs; the sandbox returns an empty object, so its shape
        /// is unknown and it is kept as raw JSON.
        /// </summary>
        [JsonProperty("customer")]
        public JToken? Customer { get; set; }
    }
}
