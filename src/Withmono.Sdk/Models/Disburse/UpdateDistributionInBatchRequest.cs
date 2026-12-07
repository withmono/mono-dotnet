using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The JSON body of Update Distribution In Batch.
    /// </summary>
    public sealed class UpdateDistributionInBatchRequest : MonoModel
    {
        /// <summary>Required. An array containing the distribution object with the updated details.</summary>
        [JsonProperty("distribution")]
        public IList<UpdateDistributionInBatchDistribution>? Distribution { get; set; }
    }
}
