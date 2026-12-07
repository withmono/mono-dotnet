using Newtonsoft.Json;

namespace Withmono.Sdk.Models.WhatsAppPayments
{
    /// <summary>
    /// The <c>data</c> of a Check User Status response
    /// (<see cref="Withmono.Sdk.WhatsAppPayments.IWhatsAppPaymentsResource.CheckUserStatusAsync"/>).
    /// </summary>
    public sealed class CheckUserStatusData : MonoModel
    {
        /// <summary>Whether an Owo account is associated with the phone number.</summary>
        [JsonProperty("exists")]
        public bool? Exists { get; set; }

        /// <summary>
        /// The status of the user's Owo account: <c>active</c>, <c>pending_activation</c> (the reference page
        /// spells it <c>pending_activiation</c>) or <c>not_found</c>.
        /// </summary>
        [JsonProperty("status")]
        public string? Status { get; set; }
    }
}
