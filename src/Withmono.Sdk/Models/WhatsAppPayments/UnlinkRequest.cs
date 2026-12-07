using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// The body of an Unlink request
    /// (<see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.UnlinkAsync"/>).
    /// </summary>
    public sealed class UnlinkRequest : MonoModel
    {
        /// <summary>Required. The unique id of the beneficiary to unlink, e.g. <c>ben_b0TSrl7gucHg</c>.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
    }
}
