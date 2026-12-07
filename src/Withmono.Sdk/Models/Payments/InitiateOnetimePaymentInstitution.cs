using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The institution of a one-time payment (<see cref="InitiateOnetimePaymentRequest"/>).
    /// </summary>
    public sealed class InitiateOnetimePaymentInstitution : MonoModel
    {
        /// <summary>The institution id, from the bank listing endpoint.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The auth method of the institution: <c>mobile_banking</c> or <c>internet_banking</c>.</summary>
        [JsonProperty("auth_method")]
        public string? AuthMethod { get; set; }

        /// <summary>The account number, when using pay with account number (PWA) on the widget.</summary>
        [JsonProperty("account_number")]
        public string? AccountNumber { get; set; }
    }
}
