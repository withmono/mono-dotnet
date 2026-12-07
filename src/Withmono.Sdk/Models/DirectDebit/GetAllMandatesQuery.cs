namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// Query parameters of Get all Mandates (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.GetAllMandatesAsync"/>).
    /// </summary>
    public sealed class GetAllMandatesQuery
    {
        /// <summary><c>limit</c>: the number of records per page. Documented as required by Mono.</summary>
        public int? Limit { get; set; }

        /// <summary><c>page</c>: the page number to return. Documented as required by Mono.</summary>
        public int? Page { get; set; }
    }
}
