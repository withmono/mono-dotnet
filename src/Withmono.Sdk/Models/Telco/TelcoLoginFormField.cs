using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Telco
{
    /// <summary>
    /// An item of the <c>result.form</c> of a <see cref="TelcoLoginData"/>.
    /// </summary>
    public sealed class TelcoLoginFormField : MonoModel
    {
        /// <summary>The element type, e.g. <c>elements.input</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The input name, e.g. <c>otp</c>.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The input hint, e.g. <c>Enter OTP</c>.</summary>
        [JsonProperty("hint")]
        public string? Hint { get; set; }

        /// <summary>The input content type, e.g. <c>password</c> (<c>contentType</c>).</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }

        /// <summary>The minimum input length (<c>minLength</c>).</summary>
        [JsonProperty("minLength")]
        public int? MinLength { get; set; }

        /// <summary>The maximum input length (<c>maxLength</c>).</summary>
        [JsonProperty("maxLength")]
        public int? MaxLength { get; set; }
    }
}
