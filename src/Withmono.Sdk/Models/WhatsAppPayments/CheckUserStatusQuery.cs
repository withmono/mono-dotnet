namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// Query parameters of
    /// <see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.CheckUserStatusAsync"/>.
    /// </summary>
    public sealed class CheckUserStatusQuery
    {
        /// <summary>
        /// Required. The user's phone number in the 234 format, without the leading +. The integration guide marks it
        /// required.
        /// </summary>
        public string? Phone { get; set; }
    }
}
