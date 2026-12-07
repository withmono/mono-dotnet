namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of an Income request (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.IncomeAsync"/>).
    /// </summary>
    public sealed class IncomeQuery
    {
        /// <summary>The number of months to consider, e.g. <c>6</c> for the last 6 months. When omitted, the account's lifetime transactions are considered.</summary>
        public string? Period { get; set; }
    }
}
