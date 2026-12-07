namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// Query parameters of
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.AllFundRequestPaymentsAsync"/>.
    /// The operation's reference page lists no query parameters; these are the pagination parameters the
    /// WhatsApp Payments integration guide documents for list endpoints.
    /// </summary>
    public sealed class AllFundRequestPaymentsQuery
    {
        /// <summary>The maximum number of items per page (default 15, maximum 100).</summary>
        public int? Limit { get; set; }

        /// <summary>The number of items to skip (default 0).</summary>
        public int? Offset { get; set; }
    }
}
