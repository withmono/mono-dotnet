using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Payments
{
    /// <summary>
    /// The account of a verified payment (<see cref="VerifyPaymentStatusData"/>).
    /// </summary>
    public sealed class VerifyPaymentStatusAccount : MonoModel
    {
        /// <summary>The name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The account number.</summary>
        [JsonProperty("accountNumber")]
        public string? AccountNumber { get; set; }

        /// <summary>The currency.</summary>
        [JsonProperty("currency")]
        public string? Currency { get; set; }

        /// <summary>The account type, e.g. <c>mandate_account</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The institution of the account.</summary>
        [JsonProperty("institution")]
        public VerifyPaymentStatusInstitution? Institution { get; set; }
    }
}
