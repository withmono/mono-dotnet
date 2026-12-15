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

        /// <summary>
        /// The input content type, e.g. <c>password</c> (<c>content_type</c>, as the sandbox returns it; the docs
        /// show <c>contentType</c>).
        /// </summary>
        [JsonProperty("content_type")]
        public string? ContentType { get; set; }

        /// <summary>The minimum input length (<c>min_length</c>, as the sandbox returns it; the docs show <c>minLength</c>).</summary>
        [JsonProperty("min_length")]
        public int? MinLength { get; set; }

        /// <summary>The maximum input length (<c>max_length</c>, as the sandbox returns it; the docs show <c>maxLength</c>).</summary>
        [JsonProperty("max_length")]
        public int? MaxLength { get; set; }
    }
}
