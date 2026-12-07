using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Get Audit Log response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupWatchlistResource.GetAuditLogAsync"/>).
    /// </summary>
    public sealed class GetAuditLogData : MonoModel
    {
        [JsonProperty("events")]
        public IReadOnlyList<GetAuditLogEvent>? Events { get; set; }
    }
}
