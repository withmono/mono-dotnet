using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk
{
    /// <summary>
    /// Base class for every request and response DTO in the SDK.
    /// </summary>
    /// <remarks>
    /// JSON properties that the DTO does not declare are kept in <see cref="AdditionalProperties"/> instead of
    /// being dropped, so fields Mono adds (or leaves undocumented) stay reachable. On request DTOs, entries
    /// added to <see cref="AdditionalProperties"/> are serialized as extra top-level fields of the JSON body.
    /// </remarks>
    public abstract class MonoModel
    {
        /// <summary>JSON properties not mapped to a declared property, keyed by their JSON name.</summary>
        [JsonExtensionData]
        public IDictionary<string, JToken> AdditionalProperties { get; set; } = new Dictionary<string, JToken>();
    }
}
