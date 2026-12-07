using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The institution of a verified payment's account (<see cref="VerifyPaymentStatusAccount"/>).
    /// </summary>
    public sealed class VerifyPaymentStatusInstitution : MonoModel
    {
        /// <summary>The name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The bank code.</summary>
        [JsonProperty("bankCode")]
        public string? BankCode { get; set; }

        /// <summary>The institution type, e.g. <c>PERSONAL_BANKING</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }
}
