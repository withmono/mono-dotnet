using Newtonsoft.Json;

namespace Withmono.Sdk.Models.MoneyOperations
{
    /// <summary>
    /// The institution of a payout payment's account (<see cref="PayoutTransactionsAccount"/>).
    /// </summary>
    public sealed class PayoutTransactionsInstitution : MonoModel
    {
        /// <summary>The institution id.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }

        /// <summary>The name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The institution type, e.g. <c>PERSONAL_BANKING</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }
}
