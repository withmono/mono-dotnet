using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>customer</c> object of an Account Details response.
    /// </summary>
    public sealed class AccountDetailsCustomer : MonoModel
    {
        /// <summary>The customer id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
    }
}
