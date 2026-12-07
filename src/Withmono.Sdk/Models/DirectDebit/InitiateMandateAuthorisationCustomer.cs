using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The customer of an Initiate Mandate Authorisation request (<c>customer</c>).
    /// </summary>
    public sealed class InitiateMandateAuthorisationCustomer : MonoModel
    {
        /// <summary>Required. The customer id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
    }
}
