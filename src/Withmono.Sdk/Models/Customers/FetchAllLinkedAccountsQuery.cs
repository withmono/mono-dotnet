namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// Query parameters of Fetch all linked accounts
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.FetchAllLinkedAccountsAsync"/>).
    /// </summary>
    public sealed class FetchAllLinkedAccountsQuery
    {
        /// <summary>Filters by the user's account number (<c>account_number</c>).</summary>
        public string? AccountNumber { get; set; }

        /// <summary>The page number (<c>page</c>).</summary>
        public int? Page { get; set; }

        /// <summary>Filters by the account name (<c>name</c>).</summary>
        public string? Name { get; set; }

        /// <summary>Filters by the institution id (<c>institution</c>).</summary>
        public string? Institution { get; set; }
    }
}
