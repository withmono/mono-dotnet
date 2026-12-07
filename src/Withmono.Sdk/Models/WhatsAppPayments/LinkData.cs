using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// The <c>data</c> of a Link response
    /// (<see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.LinkAsync"/>).
    /// </summary>
    public sealed class LinkData : MonoModel
    {
        /// <summary>
        /// The WhatsApp URL to redirect the user to, to complete account linking. It is time-sensitive;
        /// redirect promptly.
        /// </summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }
    }
}
