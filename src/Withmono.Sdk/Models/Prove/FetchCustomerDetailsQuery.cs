namespace Withmono.Sdk.Models.Prove
{
    /// <summary>
    /// Query parameters of Fetch Customer Details (<see cref="Withmono.Sdk.Prove.IProveResource.FetchCustomerDetailsAsync"/>).
    /// </summary>
    public sealed class FetchCustomerDetailsQuery
    {
        /// <summary>
        /// Set to true to include the image taken during the customer's liveness check (<c>include_identity_images</c>).
        /// Mono support must enable this for the account first. Not listed on the API page; see "Liveness Check Image"
        /// in https://docs.mono.co/docs/lookup/prove/integration-guide.
        /// </summary>
        public bool? IncludeIdentityImages { get; set; }
    }
}
