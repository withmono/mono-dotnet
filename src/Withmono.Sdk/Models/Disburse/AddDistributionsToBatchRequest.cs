using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The JSON body of Add Distributions to Batch.
    /// </summary>
    public sealed class AddDistributionsToBatchRequest : MonoModel
    {
        /// <summary>Required. The recipient distribution objects to add to the batch.</summary>
        [JsonProperty("distribution")]
        public IList<AddDistributionsToBatchDistribution>? Distribution { get; set; }
    }
}
