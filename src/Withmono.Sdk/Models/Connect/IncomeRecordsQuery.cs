namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of an Income Records request (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.IncomeRecordsAsync"/>).
    /// </summary>
    public sealed class IncomeRecordsQuery
    {
        /// <summary>The page number; defaults to 1 when omitted.</summary>
        public int? Page { get; set; }
    }
}
