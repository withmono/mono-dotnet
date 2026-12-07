using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// A form the partner must render for the user (the <c>ui</c> or <c>userInput</c> object of a Partners API response).
    /// </summary>
    public sealed class ConnectPartnersForm : MonoModel
    {
        /// <summary>The form title, e.g. <c>Log in to KudaBank</c>.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }

        /// <summary>The input fields to collect. Their <c>name</c> values are the body fields expected by the next call.</summary>
        [JsonProperty("form")]
        public IReadOnlyList<ConnectPartnersFormField>? Form { get; set; }
    }
}
