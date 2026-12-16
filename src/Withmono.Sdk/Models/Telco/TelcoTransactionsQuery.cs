namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// Query parameters of Telco Transactions (<see cref="Withmono.Sdk.Telco.ITelcoResource.TelcoTransactionsAsync"/>).
    /// </summary>
    public sealed class TelcoTransactionsQuery
    {
        /// <summary>The start of the period, e.g. <c>01-10-2020</c> (<c>start</c>) (the format is shown only by example; the value is sent as given).</summary>
        public string? Start { get; set; }

        /// <summary>The end of the period, e.g. <c>07-10-2020</c> (<c>end</c>) (the format is shown only by example; the value is sent as given).</summary>
        public string? End { get; set; }

        /// <summary>Filters transactions by narration, e.g. <c>VTU</c> (<c>narration</c>).</summary>
        public string? Narration { get; set; }

        /// <summary>Filters transactions by type: <c>debit</c> or <c>credit</c> (<c>type</c>).</summary>
        public string? Type { get; set; }

        /// <summary>Whether to paginate the result (true) or return all transactions at once (false) (<c>paginate</c>).</summary>
        public bool? Paginate { get; set; }

        /// <summary>The number of transactions returned per call (<c>limit</c>).</summary>
        public int? Limit { get; set; }

        /// <summary>
        /// The page to return (<c>page</c>), starting at 1. Not listed among the documented query parameters:
        /// it is taken from the <c>next</c>/<c>previous</c> links of the documented response examples
        /// (<c>?page=2</c>).
        /// </summary>
        public int? Page { get; set; }
    }
}
