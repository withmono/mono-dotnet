using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// One input field of a <see cref="ConnectPartnersForm"/>.
    /// </summary>
    public sealed class ConnectPartnersFormField : MonoModel
    {
        /// <summary>The field id, where returned.</summary>
        [JsonProperty("_id")]
        public string? Id { get; set; }

        /// <summary>The element type, e.g. <c>elements.input</c>, where returned.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The field name, e.g. <c>username</c>, <c>password</c> or <c>otp</c>: the body field to send the value in.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>The content type, e.g. <c>string</c> or <c>password</c>.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }

        /// <summary>The placeholder or hint.</summary>
        [JsonProperty("hint")]
        public string? Hint { get; set; }

        /// <summary>The label, where returned.</summary>
        [JsonProperty("label")]
        public string? Label { get; set; }

        /// <summary>The zero-based position of the field, where returned.</summary>
        [JsonProperty("position")]
        public int? Position { get; set; }

        /// <summary>The maximum input length, where returned.</summary>
        [JsonProperty("maxLength")]
        public int? MaxLength { get; set; }

        /// <summary>When the field definition was created (ISO 8601), where returned.</summary>
        [JsonProperty("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>When the field definition was last updated (ISO 8601), where returned.</summary>
        [JsonProperty("updated_at")]
        public string? UpdatedAt { get; set; }

        /// <summary>The document version (<c>__v</c>), where returned.</summary>
        [JsonProperty("__v")]
        public int? Version { get; set; }
    }
}
