namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// Query parameters of Fetch All Shared Customers Details (<see cref="Withmono.Sdk.Prove.IProveResource.FetchAllSharedCustomersDetailsAsync"/>).
    /// </summary>
    public sealed class FetchAllSharedCustomersDetailsQuery
    {
        /// <summary>The page number, e.g. 1, 2 (<c>page</c>).</summary>
        public int? Page { get; set; }

        /// <summary>Set to true to include the customer's liveness check image (<c>include_identity_images</c>). The feature must first be enabled for the account by Mono support.</summary>
        public bool? IncludeIdentityImages { get; set; }
    }
}
