namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of a Statement Insights Records request (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.StatementInsightsRecordsAsync"/>).
    /// </summary>
    public sealed class StatementInsightsRecordsQuery
    {
        /// <summary>The page number, sent as <c>page</c>; omitted when null.</summary>
        public int? Page { get; set; }
    }
}
