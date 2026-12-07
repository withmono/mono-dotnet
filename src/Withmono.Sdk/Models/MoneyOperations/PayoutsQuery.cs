namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// Query parameters of Payouts
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.PayoutsAsync"/>).
    /// </summary>
    public sealed class PayoutsQuery
    {
        /// <summary>Required. The payout status to filter by, e.g. <c>settled</c> (<c>status</c>).</summary>
        public string? Status { get; set; }
    }
}
