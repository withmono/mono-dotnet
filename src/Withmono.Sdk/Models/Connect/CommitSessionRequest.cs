using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of Commit Session (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.CommitSessionAsync"/>). Send the fields requested by the preceding Login response; add any field other than these through <see cref="MonoModel.AdditionalProperties"/>.
    /// </summary>
    public sealed class CommitSessionRequest : MonoModel
    {
        /// <summary>Required. The account number of the selected bank account.</summary>
        [JsonProperty("accountNumber")]
        public string? AccountNumber { get; set; }

        /// <summary>The OTP, when the session expects one.</summary>
        [JsonProperty("otp")]
        public string? Otp { get; set; }

        /// <summary>The answer, when the session expects one (e.g. a security question).</summary>
        [JsonProperty("answer")]
        public string? Answer { get; set; }
    }
}
