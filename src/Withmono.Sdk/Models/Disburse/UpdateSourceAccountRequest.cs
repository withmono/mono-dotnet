using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Disburse
{
    /// <summary>
    /// The JSON body of Update Source Account.
    /// </summary>
    public sealed class UpdateSourceAccountRequest : MonoModel
    {
        /// <summary>Required. The action to perform: <c>enable</c> or <c>disable</c>.</summary>
        [JsonProperty("action")]
        public string? Action { get; set; }
    }
}
