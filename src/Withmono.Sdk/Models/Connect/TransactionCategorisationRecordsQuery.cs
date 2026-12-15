namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of a Transaction Categorisation Records request (<see cref="Withmono.Sdk.Connect.IConnectEnrichmentResource.TransactionCategorisationRecordsAsync"/>).
    /// </summary>
    public sealed class TransactionCategorisationRecordsQuery
    {
        /// <summary>The page number, sent as <c>page</c>; omitted when null.</summary>
        public int? Page { get; set; }
    }
}
