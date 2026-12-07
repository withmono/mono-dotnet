using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Misc
{
    /// <summary>
    /// An item of the <c>auth_methods</c> of a <see cref="BankCoverageItem"/>.
    /// </summary>
    public sealed class BankCoverageAuthMethod : MonoModel
    {
        /// <summary>The authentication method id (<c>_id</c>).</summary>
        [JsonProperty("_id")]
        public string? Id { get; set; }

        /// <summary>The authentication method type, e.g. <c>internet_banking</c>, <c>mobile_banking</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The display name, e.g. <c>Internet Banking</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The connection identifier, e.g. <c>connections.ng.jaiz.retail.web.v1</c>.</summary>
        [JsonProperty("identifier")]
        public string? Identifier { get; set; }
    }
}
