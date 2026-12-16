namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of an Enrichment Records request (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.EnrichmentRecordsAsync"/>).
    /// </summary>
    public sealed class EnrichmentRecordsQuery
    {
        /// <summary>The page number, sent as <c>page</c>; omitted when null. Not in the API reference; implied by the response <c>meta</c>.</summary>
        public int? Page { get; set; }
    }
}
