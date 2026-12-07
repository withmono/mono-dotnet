using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// The <c>data</c> of an Initiate One Time Fund Request response
    /// (<see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.InitiateOneTimeFundRequestAsync"/>).
    /// </summary>
    public sealed class InitiateOneTimeFundRequestData : MonoModel
    {
        /// <summary>
        /// The WhatsApp URL to redirect the user to, to authorise the fund request. It is time-sensitive;
        /// redirect promptly.
        /// </summary>
        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }
    }
}
