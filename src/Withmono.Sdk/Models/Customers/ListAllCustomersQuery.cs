namespace Withmono.Sdk.Models.Customers
{
    /// <summary>
    /// Query parameters of List all Customers
    /// (<see cref="Withmono.Sdk.Customers.ICustomersResource.ListAllCustomersAsync"/>).
    /// </summary>
    public sealed class ListAllCustomersQuery
    {
        /// <summary>The page number (<c>page</c>).</summary>
        public int? Page { get; set; }

        /// <summary>Filters by the customer's phone number, e.g. <c>08011223366</c> (<c>phone</c>).</summary>
        public string? Phone { get; set; }

        /// <summary>Filters by the customer's email address (<c>email</c>).</summary>
        public string? Email { get; set; }
    }
}
