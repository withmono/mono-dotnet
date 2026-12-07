namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of a Get Customer Accounts request (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.GetCustomerAccountsAsync"/>).
    /// </summary>
    public sealed class GetCustomerAccountsQuery
    {
        /// <summary>
        /// The page to return (<c>page</c>), starting at 1. Not listed among the documented query parameters:
        /// it is taken from the <c>next</c>/<c>previous</c> links of the documented response example
        /// (<c>?page=2</c>).
        /// </summary>
        public int? Page { get; set; }
    }
}
