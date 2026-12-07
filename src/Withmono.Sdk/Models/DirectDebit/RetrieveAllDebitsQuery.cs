namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// Query parameters of Retrieve All Debits (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.RetrieveAllDebitsAsync"/>).
    /// </summary>
    public sealed class RetrieveAllDebitsQuery
    {
        /// <summary><c>status</c>: filter debits by status, e.g. <c>successful</c>, <c>failed</c>, <c>processing</c>.</summary>
        public string? Status { get; set; }

        /// <summary><c>start_date</c>: filter debits from this date, formatted <c>yyyy-MM-dd</c>, e.g. <c>2026-06-01</c>.</summary>
        public string? StartDate { get; set; }

        /// <summary><c>end_date</c>: filter debits up to this date, formatted <c>yyyy-MM-dd</c>, e.g. <c>2026-08-09</c>.</summary>
        public string? EndDate { get; set; }
    }
}
