using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// The <c>result</c> of a <see cref="TelcoLoginData"/>.
    /// </summary>
    public sealed class TelcoLoginResult : MonoModel
    {
        /// <summary>The prompt to show the user, e.g. <c>Please enter the OTP sent to your phone</c>.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }

        /// <summary>The inputs the user must provide.</summary>
        [JsonProperty("form")]
        public IReadOnlyList<TelcoLoginFormField>? Form { get; set; }
    }
}
