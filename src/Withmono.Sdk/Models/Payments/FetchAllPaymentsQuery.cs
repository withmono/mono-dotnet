namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// Query parameters of Fetch all Payments
    /// (<see cref="Withmono.Sdk.Payments.IPaymentsResource.FetchAllPaymentsAsync"/>).
    /// </summary>
    public sealed class FetchAllPaymentsQuery
    {
        /// <summary>The number of payment records per page (<c>limit</c>).</summary>
        public int? Limit { get; set; }

        /// <summary>The page number. Mono defaults to 1 (<c>page</c>).</summary>
        public int? Page { get; set; }

        /// <summary>Start of a date range, used with <see cref="End"/>. Format <c>dd-mm-yyyy</c>, e.g. <c>01-01-2022</c> (<c>start</c>).</summary>
        public string? Start { get; set; }

        /// <summary>End of a date range, used with <see cref="Start"/>. Format <c>dd-mm-yyyy</c>, e.g. <c>10-01-2022</c> (<c>end</c>).</summary>
        public string? End { get; set; }

        /// <summary>Filters by status: <c>pending</c>, <c>processing</c>, <c>failed</c>, <c>successful</c>, <c>active</c>, <c>cancelled</c> or <c>abandoned</c> (<c>status</c>).</summary>
        public string? Status { get; set; }

        /// <summary>Filters by the account id that made the payments (<c>account</c>).</summary>
        public string? Account { get; set; }

        /// <summary>Filters by the customer id that made the payments (<c>customer</c>).</summary>
        public string? Customer { get; set; }
    }
}
