namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// Query parameters of Payout Transactions
    /// (<see cref="Withmono.Sdk.MoneyOperations.IMoneyOperationsResource.PayoutTransactionsAsync"/>).
    /// </summary>
    public sealed class PayoutTransactionsQuery
    {
        /// <summary>Required. The account id of the payout (<c>account</c>).</summary>
        public string? Account { get; set; }
    }
}
