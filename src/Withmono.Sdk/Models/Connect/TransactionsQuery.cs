namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of a Transactions request (<see cref="Withmono.Sdk.Connect.IConnectTransactionsResource.TransactionsAsync"/>).
    /// </summary>
    public sealed class TransactionsQuery
    {
        /// <summary>The beginning date, formatted <c>dd-MM-yyyy</c>, e.g. <c>01-10-2020</c>.</summary>
        public string? Start { get; set; }

        /// <summary>The concluding date, formatted <c>dd-MM-yyyy</c>, e.g. <c>07-10-2020</c>. Must come after <see cref="Start"/> and is required when it is supplied.</summary>
        public string? End { get; set; }

        /// <summary>Filters transactions by narration, e.g. <c>Uber</c>.</summary>
        public string? Narration { get; set; }

        /// <summary>Filters transactions by <c>debit</c> or <c>credit</c>.</summary>
        public string? Type { get; set; }

        /// <summary><c>false</c> to receive all results at once instead of paginated.</summary>
        public bool? Paginate { get; set; }

        /// <summary>Limits the number of transactions returned per call.</summary>
        public int? Limit { get; set; }

        /// <summary>
        /// The page to return (<c>page</c>), starting at 1. Not listed among the documented query parameters:
        /// it is taken from the <c>next</c>/<c>previous</c> links of the documented response examples
        /// (<c>?page=2</c>).
        /// </summary>
        public int? Page { get; set; }
    }
}
