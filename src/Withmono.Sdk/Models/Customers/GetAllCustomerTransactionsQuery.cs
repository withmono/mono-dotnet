namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// Query parameters of Get all Customer Transactions
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.GetAllCustomerTransactionsAsync"/>).
    /// </summary>
    public sealed class GetAllCustomerTransactionsQuery
    {
        /// <summary>Required. The time range, e.g. <c>last12months</c> (<c>period</c>).</summary>
        public string? Period { get; set; }

        /// <summary>Required. The page number (<c>page</c>).</summary>
        public int? Page { get; set; }

        /// <summary>The account id to restrict the transactions to (<c>account</c>).</summary>
        public string? Account { get; set; }
    }
}
