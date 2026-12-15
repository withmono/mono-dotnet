namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of a Transaction Metadata Records request (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.TransactionMetadataRecordsAsync"/>).
    /// </summary>
    public sealed class TransactionMetadataRecordsQuery
    {
        /// <summary>The page number, sent as <c>page</c>; omitted when null.</summary>
        public int? Page { get; set; }
    }
}
