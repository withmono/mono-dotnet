using System.Collections;
using System.Linq;
using Newtonsoft.Json.Linq;
using Shouldly;

namespace Withmono.Sdk.Tests.Lookup
{
    /// <summary>Shared assertions for the Lookup.Cac and Lookup.Watchlist resource tests.</summary>
    internal static class LookupCacWatchlistAssert
    {
        /// <summary>
        /// Asserts that the typed <c>Data</c> of a response is a complete and lossless mapping of the documented
        /// example: no deserialization warning, no JSON property left in <c>AdditionalProperties</c> at any depth
        /// (every documented field has a declared property), and serializing the DTO again gives back the
        /// example's <c>data</c> (so no value was dropped or coerced to another JSON type).
        /// </summary>
        public static void ShouldMapEveryDocumentedField<T>(MonoResponse<T> response)
            where T : class
        {
            response.DeserializationWarnings.ShouldBeEmpty();
            var data = response.Data.ShouldNotBeNull();
            ShouldHaveNoUnmappedProperties(data, "data");

            var expected = WithoutNulls(response.Json.ShouldNotBeNull()["data"].ShouldNotBeNull());
            var actual = WithoutNulls(JToken.FromObject(data));
            if (!JToken.DeepEquals(actual, expected))
            {
                throw new ShouldAssertException($"The typed data\n{actual}\nshould round-trip to the documented data\n{expected}");
            }
        }

        private static void ShouldHaveNoUnmappedProperties(object? value, string path)
        {
            switch (value)
            {
                case null:
                case string:
                case JToken:
                    return;
                case MonoModel model:
                    model.AdditionalProperties.Keys.ShouldBeEmpty($"unmapped JSON properties at {path}");
                    foreach (var property in model.GetType().GetProperties()
                                 .Where(p => p.Name != nameof(MonoModel.AdditionalProperties)))
                    {
                        ShouldHaveNoUnmappedProperties(property.GetValue(model), path + "." + property.Name);
                    }

                    return;
                case IEnumerable sequence:
                    var index = 0;
                    foreach (var item in sequence)
                    {
                        ShouldHaveNoUnmappedProperties(item, $"{path}[{index++}]");
                    }

                    return;
            }
        }

        /// <summary>
        /// Asserts that an untyped (<see cref="JToken"/>) property holds no value: the SDK reads an explicit
        /// JSON <c>null</c> into such a property as a C# null, never as a JSON null token.
        /// </summary>
        public static void ShouldBeJsonNull(this JToken? token)
        {
            token.ShouldBeNull($"expected a C# null but was a {token?.Type} token");
        }

        /// <summary>
        /// Normalizes a token for comparison: null-valued properties are removed (an explicit JSON null and an
        /// unset DTO property are equal) and numbers are compared by value (<c>97</c> equals <c>97.0</c>).
        /// </summary>
        private static JToken WithoutNulls(JToken token)
        {
            switch (token)
            {
                case JObject obj:
                    var copy = new JObject();
                    foreach (var property in obj.Properties().Where(p => p.Value.Type != JTokenType.Null))
                    {
                        copy[property.Name] = WithoutNulls(property.Value);
                    }

                    return copy;
                case JArray array:
                    return new JArray(array.Select(WithoutNulls));
                case JValue { Type: JTokenType.Integer or JTokenType.Float } number:
                    return new JValue(number.Value<decimal>());
                default:
                    return token;
            }
        }
    }
}
