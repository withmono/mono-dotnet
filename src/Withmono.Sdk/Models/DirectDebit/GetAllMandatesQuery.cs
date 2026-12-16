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

        /// <summary><c>from</c>: only mandates created on or after this date (inclusive), formatted <c>yyyy-MM-dd</c>. Mono applies it to the creation date.</summary>
        public string? From { get; set; }

        /// <summary><c>to</c>: only mandates up to this date (inclusive), formatted <c>yyyy-MM-dd</c>.</summary>
        public string? To { get; set; }
    }
}
