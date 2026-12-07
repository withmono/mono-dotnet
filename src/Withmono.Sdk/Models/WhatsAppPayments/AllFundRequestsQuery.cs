namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// Query parameters of
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.AllFundRequestsAsync"/>.
    /// </summary>
    public sealed class AllFundRequestsQuery
    {
        /// <summary>The maximum number of fund requests per page (the guide gives a default of 15 and a maximum of 100).</summary>
        public int? Limit { get; set; }

        /// <summary>Only return fund requests of this phone number (234 format, without the leading +).</summary>
        public string? Phone { get; set; }

        /// <summary>The number of items to skip (default 0). Documented in the WhatsApp Payments integration guide.</summary>
        public int? Offset { get; set; }
    }
}
