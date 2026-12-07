using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Reads the two shapes of the Statements <c>data</c>: an array of transactions (JSON output) or a PDF job
    /// object (PDF output).
    /// </summary>
    internal sealed class StatementsDataConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType) => objectType == typeof(StatementsData);

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var token = JToken.Load(reader);
            var result = new StatementsData();
            if (token is JArray array)
            {
                result.Transactions = array.ToObject<List<StatementsItem>>(serializer);
            }
            else if (token is JObject obj)
            {
                if (obj["statement"] is JArray statement)
                {
                    result.Transactions = statement.ToObject<List<StatementsItem>>(serializer);
                    foreach (var property in obj.Properties())
                    {
                        if (property.Name != "statement")
                        {
                            result.AdditionalProperties[property.Name] = property.Value;
                        }
                    }
                }
                else
                {
                    result.Pdf = obj.ToObject<StatementsPdf>(serializer);
                }
            }
            else
            {
                throw new JsonSerializationException(
                    "Unexpected statement data: expected an array of transactions or a PDF job object, got " + token.Type + ".");
            }

            return result;
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
            throw new NotSupportedException();
    }
}
