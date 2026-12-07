namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The query parameters of Lookup a Business
    /// (<see cref="Withmono.Sdk.Lookup.ILookupCacResource.LookupABusinessAsync"/>).
    /// </summary>
    public sealed class LookupABusinessQuery
    {
        /// <summary>Required. The name or the RC number of the company.</summary>
        public string? Search { get; set; }

        /// <summary>
        /// Set to <c>true</c> for exact name matching: only businesses whose names start with the search term are
        /// returned. When <c>false</c> (Mono's default) any business containing the term is returned.
        /// </summary>
        public bool? Exact { get; set; }
    }
}
