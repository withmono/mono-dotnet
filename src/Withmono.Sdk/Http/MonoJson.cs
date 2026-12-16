using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Withmono.Sdk.Http
{
    /// <summary>The single place where the SDK reads and writes JSON.</summary>
    internal static class MonoJson
    {
        private static readonly JsonSerializerSettings RequestSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            DateParseHandling = DateParseHandling.None,
            Culture = CultureInfo.InvariantCulture,
            Converters = { new PlainDecimalConverter() },
        };

        // Declare it after RequestSettings: static fields are initialised in source order.
        private static readonly JsonSerializer RequestSerializer = JsonSerializer.Create(RequestSettings);

        private static readonly IContractResolver ResponseContractResolver = new NullTokenContractResolver();

        // response_code wins over the Partners API's camelCase responseCode when both are present.
        private static readonly string[] ResponseCodeKeys = { "response_code", "responseCode" };

        /// <summary>
        /// Serializes a request body, omitting null properties. Whole decimals are written without a fraction
        /// (<c>20000</c>, not <c>20000.0</c>) so minor-unit amounts reach Mono as integers.
        /// An AdditionalProperties entry with the same name as a declared property replaces it, so each key is
        /// written once (the extra value wins, as options["body"] does in the Python SDK).
        /// </summary>
        public static string Serialize(object value) =>
            JToken.FromObject(value, RequestSerializer).ToString(Formatting.None);

        /// <summary>
        /// Parses JSON without rewriting it: date-looking strings stay strings and decimals keep their digits.
        /// </summary>
        /// <exception cref="JsonException">The text is not a single valid JSON value.</exception>
        public static JToken Parse(string json)
        {
            try
            {
                return Parse(json, FloatParseHandling.Decimal);
            }
            catch (JsonException)
            {
                // A number outside the decimal range; fall back to double rather than failing.
                return Parse(json, FloatParseHandling.Double);
            }
        }

        /// <summary>Like <see cref="Parse(string)"/>, but returns null for empty or invalid JSON.</summary>
        public static JToken? TryParse(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return Parse(json!);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        /// <summary>
        /// Converts a token to <typeparamref name="T"/> tolerantly: unknown properties are ignored, a missing or
        /// null token yields <c>default</c>, and a value that does not fit its target is left at its default
        /// with a note added to <paramref name="warnings"/> instead of throwing. An explicit JSON <c>null</c>
        /// leaves a <see cref="JToken"/>-typed property at C# <c>null</c> (not a <see cref="JTokenType.Null"/>
        /// token); extension data (<see cref="MonoModel.AdditionalProperties"/>) still mirrors the wire.
        /// </summary>
        public static T? ToObject<T>(JToken? token, ICollection<string>? warnings = null)
        {
            if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
            {
                return default;
            }

            if (token is T alreadyTyped)
            {
                return alreadyTyped;
            }

            try
            {
                return token.ToObject<T>(CreateTolerantSerializer(warnings));
            }
            catch (Exception ex) when (ex is JsonException || ex is InvalidCastException || ex is FormatException
                                       || ex is ArgumentException || ex is OverflowException)
            {
                // The error handler did not catch it (e.g. the token is the wrong shape for T itself).
                warnings?.Add(ex.Message);
                return default;
            }
        }

        /// <summary>Reads a string-ish value: strings as-is, other scalars as their JSON text, null otherwise.</summary>
        public static string? AsString(JToken? token)
        {
            if (token == null)
            {
                return null;
            }

            switch (token.Type)
            {
                case JTokenType.Null:
                case JTokenType.Undefined:
                    return null;
                case JTokenType.String:
                    return (string?)token;
                case JTokenType.Object:
                case JTokenType.Array:
                    return token.ToString(Formatting.None);
                default:
                    return Convert.ToString(((JValue)token).Value, CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Reads a whole number written as a JSON number or a string (<c>10</c>, <c>"10"</c>, <c>10.0</c>,
        /// <c>1e3</c>); null when absent, fractional, out of range or not a number.
        /// </summary>
        public static long? AsLong(JToken? token)
        {
            var text = AsString(token);
            if (text == null)
            {
                return null;
            }

            if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer))
            {
                return integer;
            }

            var isWholeDecimal = decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
                                 && number == decimal.Truncate(number);
            return isWholeDecimal && number >= long.MinValue && number <= long.MaxValue
                ? (long)number
                : (long?)null;
        }

        /// <summary>Reads a boolean: JSON booleans, or the strings <c>true</c>/<c>false</c>; null otherwise.</summary>
        public static bool? AsBool(JToken? token)
        {
            if (token == null)
            {
                return null;
            }

            if (token.Type == JTokenType.Boolean)
            {
                return (bool)token;
            }

            return token.Type == JTokenType.String && bool.TryParse(((string?)token)?.Trim(), out var parsed)
                ? parsed
                : (bool?)null;
        }

        /// <summary>
        /// Reads a date string; a value without an offset is taken as UTC. Null when absent, not a string, or
        /// not a date.
        /// </summary>
        public static DateTimeOffset? AsDateTimeOffset(JToken? token)
        {
            var text = token != null && token.Type == JTokenType.String ? (string?)token : null;
            if (text == null)
            {
                return null;
            }

            const DateTimeStyles AsUtc = DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal;
            return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, AsUtc, out var value)
                ? value
                : (DateTimeOffset?)null;
        }

        /// <summary>
        /// The top-level response code of a body: <c>response_code</c>, or the camelCase <c>responseCode</c>
        /// the Partners API uses. Only non-null scalar values count.
        /// </summary>
        public static JToken? ResponseCodeToken(JObject body)
        {
            foreach (var key in ResponseCodeKeys)
            {
                if (body[key] is JValue value && value.Type != JTokenType.Null && value.Type != JTokenType.Undefined)
                {
                    return value;
                }
            }

            return null;
        }

        /// <summary>
        /// Settings for reading responses: unknown members are ignored and conversion errors are recorded in
        /// <paramref name="warnings"/> (once each) and skipped, leaving the member at its default.
        /// </summary>
        private static JsonSerializer CreateTolerantSerializer(ICollection<string>? warnings)
        {
            return JsonSerializer.Create(new JsonSerializerSettings
            {
                DateParseHandling = DateParseHandling.None,
                MissingMemberHandling = MissingMemberHandling.Ignore,
                ContractResolver = ResponseContractResolver,
                Culture = CultureInfo.InvariantCulture,
                Error = (sender, args) =>
                {
                    args.ErrorContext.Handled = true;
                    var note = args.ErrorContext.Error.Message;
                    if (warnings != null && !warnings.Contains(note))
                    {
                        warnings.Add(note);
                    }
                },
            });
        }

        private static JToken Parse(string json, FloatParseHandling floatHandling)
        {
            using (var reader = new JsonTextReader(new StringReader(json)))
            {
                reader.DateParseHandling = DateParseHandling.None;
                reader.FloatParseHandling = floatHandling;
                var token = JToken.ReadFrom(reader);

                // ReadFrom stops after the first value; anything but comments after it means the body is invalid.
                while (reader.Read())
                {
                    if (reader.TokenType != JsonToken.Comment)
                    {
                        throw new JsonReaderException("Unexpected content after the end of the JSON value.");
                    }
                }

                return token;
            }
        }

        /// <summary>
        /// Makes <see cref="JToken"/>-typed DTO properties read an explicit JSON null as C# null. Json.NET
        /// would otherwise store a <see cref="JTokenType.Null"/> token, which is not <c>null</c> to callers.
        /// </summary>
        private sealed class NullTokenContractResolver : DefaultContractResolver
        {
            private static readonly JsonConverter Converter = new NullAsNullTokenConverter();

            protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
            {
                var property = base.CreateProperty(member, memberSerialization);
                if (property.PropertyType != null && typeof(JToken).IsAssignableFrom(property.PropertyType)
                    && property.Converter == null)
                {
                    property.Converter = Converter;
                }

                return property;
            }
        }

        /// <summary>
        /// Reads JSON null as C# null for <see cref="JToken"/> properties, and fails (as a conversion warning)
        /// when the JSON value is not the declared token type, e.g. an array for a <see cref="JObject"/>.
        /// </summary>
        private sealed class NullAsNullTokenConverter : JsonConverter
        {
            public override bool CanWrite => false;

            public override bool CanConvert(Type objectType) => typeof(JToken).IsAssignableFrom(objectType);

            public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
            {
                if (reader.TokenType == JsonToken.Null || reader.TokenType == JsonToken.Undefined)
                {
                    return null;
                }

                var token = JToken.ReadFrom(reader);
                if (!objectType.IsInstanceOfType(token))
                {
                    throw new JsonSerializationException(
                        $"A JSON {token.Type} cannot be read as {objectType.Name} (path '{reader.Path}').");
                }

                return token;
            }

            public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
                throw new NotSupportedException();
        }

        /// <summary>
        /// Writes decimals without trailing fractional zeros: a decimal keeps its scale, so <c>20000.0m</c>
        /// would otherwise be written as <c>20000.0</c>, which integer-only amount fields can reject.
        /// </summary>
        private sealed class PlainDecimalConverter : JsonConverter
        {
            public override bool CanRead => false;

            public override bool CanConvert(Type objectType) =>
                objectType == typeof(decimal) || objectType == typeof(decimal?);

            public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
            {
                if (value == null)
                {
                    writer.WriteNull();
                    return;
                }

                var number = (decimal)value;
                var whole = decimal.Truncate(number);
                writer.WriteRawValue((number == whole ? whole : number).ToString(CultureInfo.InvariantCulture));
            }

            public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer) =>
                throw new NotSupportedException();
        }
    }
}
