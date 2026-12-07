using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// Reads the <c>data</c> of a Fetch BVN Details response, which the docs show as an object for the
    /// <c>identity</c> scope and as an array of bank accounts for the <c>bank_accounts</c> scope.
    /// </summary>
    internal sealed class FetchBvnDetailsDataConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType) => objectType == typeof(FetchBvnDetailsData);

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.Null:
                    return null;
                case JsonToken.StartArray:
                    return new FetchBvnDetailsData
                    {
                        BankAccounts = serializer.Deserialize<List<FetchBvnDetailsBankAccount>>(reader),
                    };
                case JsonToken.StartObject:
                    var data = new FetchBvnDetailsData();
                    serializer.Populate(reader, data);
                    return data;
                default:
                    throw new JsonSerializationException(
                        $"Unexpected token {reader.TokenType} for the data of a Fetch BVN Details response; expected an object or an array.");
            }
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            throw new NotSupportedException();
        }
    }
}
