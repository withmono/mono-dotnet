using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Http
{
    /// <summary>
    /// Pagination shapes, <c>responseCode</c>/<c>timestamps</c> spellings and explicit JSON nulls in
    /// <see cref="JToken"/>-typed properties.
    /// </summary>
    public class TransportEnvelopeExtrasTests
    {
        private sealed class Loose : MonoModel
        {
            [JsonProperty("id")]
            public string? Id { get; set; }

            [JsonProperty("meta")]
            public JToken? Meta { get; set; }

            [JsonProperty("extra")]
            public JToken? Extra { get; set; }

            [JsonProperty("object")]
            public JObject? Object { get; set; }

            [JsonProperty("nested")]
            public Loose? Nested { get; set; }

            [JsonProperty("items")]
            public IReadOnlyList<Loose>? Items { get; set; }
        }

        private static Task<MonoResponse<T>> SendAsync<T>(string body, bool unenveloped = false)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(body);
            var request = MonoRequest.Get("/x");
            return client.Transport.SendAsync<T>(unenveloped ? request.AsUnenveloped() : request, null, default);
        }

        // ---- Pagination shapes ----

        [Fact]
        public async Task Reads_pagination_from_meta_paging()
        {
            const string body = """
                {"status":"successful","message":"ok","data":{"payments":[]},
                 "meta":{"paging":{"total":3,"pages":1,"previous":null,"next":"https://api.withmono.com/v2/payments/transactions?page=2"}}}
                """;

            var pagination = (await SendAsync<JToken>(body)).Pagination.ShouldNotBeNull();

            pagination.Total.ShouldBe(3);
            pagination.Pages.ShouldBe(1);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("https://api.withmono.com/v2/payments/transactions?page=2");
            pagination.Limit.ShouldBeNull();
            pagination.Offset.ShouldBeNull();
            pagination.HasMore.ShouldBeNull();
            pagination.Json.ShouldContainKey("total");
            pagination.Json.ShouldNotContainKey("paging");
        }

        [Fact]
        public async Task Reads_pagination_from_data_pagination_with_limit()
        {
            const string body = """
                {"status":"successful","message":"ok","data":{"accounts":[],"pagination":{"total":12,"page":2,"limit":10,"pages":2}}}
                """;

            var pagination = (await SendAsync<JToken>(body)).Pagination.ShouldNotBeNull();

            pagination.Total.ShouldBe(12);
            pagination.Page.ShouldBe(2);
            pagination.Limit.ShouldBe(10);
            pagination.Pages.ShouldBe(2);
            pagination.Offset.ShouldBeNull();
            pagination.HasMore.ShouldBeNull();
        }

        [Fact]
        public async Task Reads_offset_pagination_from_top_level_pagination()
        {
            const string body = """
                {"status":"successful","message":"ok","data":[],"pagination":{"offset":30,"limit":15,"has_more":true}}
                """;

            var pagination = (await SendAsync<JToken>(body)).Pagination.ShouldNotBeNull();

            pagination.Offset.ShouldBe(30);
            pagination.Limit.ShouldBe(15);
            pagination.HasMore.ShouldBe(true);
            pagination.Total.ShouldBeNull();
            pagination.Pages.ShouldBeNull();
            pagination.Page.ShouldBeNull();
            pagination.Next.ShouldBeNull();
            pagination.Json["has_more"]!.Type.ShouldBe(JTokenType.Boolean);
        }

        [Theory]
        [InlineData("false", false)]
        [InlineData("\"true\"", true)]
        [InlineData("null", null)]
        [InlineData("1", null)]
        public async Task HasMore_is_read_tolerantly(string json, bool? expected)
        {
            var response = await SendAsync<JToken>("""{"status":"successful","data":[],"pagination":{"offset":0,"has_more":""" + json + "}}");

            response.Pagination.ShouldNotBeNull().HasMore.ShouldBe(expected);
        }

        [Theory]
        [InlineData("""{"status":"successful","data":{},"meta":{"paging":{"cursor":"abc"}}}""")]
        [InlineData("""{"status":"successful","data":{},"meta":{"paging":"none"}}""")]
        [InlineData("""{"status":"successful","data":{"pagination":{"enabled":true}}}""")]
        [InlineData("""{"status":"successful","data":{},"pagination":{}}""")]
        [InlineData("""{"status":"successful","data":{},"pagination":[1,2]}""")]
        public async Task Objects_without_a_pagination_key_are_not_pagination(string body)
        {
            (await SendAsync<JToken>(body)).Pagination.ShouldBeNull();
        }

        [Fact]
        public async Task Top_level_meta_with_pagination_keys_wins_over_nested_shapes()
        {
            const string body = """
                {"status":"successful","data":{"pagination":{"total":99}},"meta":{"total":1,"paging":{"total":2}},"pagination":{"total":3}}
                """;

            (await SendAsync<JToken>(body)).Pagination.ShouldNotBeNull().Total.ShouldBe(1);
        }

        [Fact]
        public void Hand_built_response_reads_the_new_pagination_shapes()
        {
            var response = new MonoResponse<JToken>(null, rawBody: """{"status":"successful","pagination":{"offset":0,"limit":15,"has_more":false}}""");

            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Offset.ShouldBe(0);
            pagination.Limit.ShouldBe(15);
            pagination.HasMore.ShouldBe(false);
        }

        // ---- response_code / responseCode ----

        [Theory]
        [InlineData("""{"status":"successful","response_code":"00","data":{}}""", "00")]
        [InlineData("""{"status":"successful","responseCode":99,"data":{}}""", "99")]
        [InlineData("""{"status":"successful","responseCode":"101","data":{}}""", "101")]
        [InlineData("""{"status":"successful","response_code":51,"data":{}}""", "51")]
        [InlineData("""{"status":"successful","response_code":"00","responseCode":99,"data":{}}""", "00")]
        [InlineData("""{"status":"successful","response_code":null,"responseCode":102,"data":{}}""", "102")]
        [InlineData("""{"status":"successful","responseCode":null,"data":{}}""", null)]
        [InlineData("""{"status":"successful","responseCode":{"code":1},"data":{}}""", null)]
        [InlineData("""{"status":"successful","data":{"responseCode":99}}""", null)]
        public async Task Response_code_is_read_in_both_spellings_as_a_string(string body, string? expected)
        {
            (await SendAsync<JToken>(body)).ResponseCode.ShouldBe(expected);
        }

        [Theory]
        [InlineData("""{"status":"failed","message":"Invalid OTP","responseCode":400}""", "400")]
        [InlineData("""{"status":"failed","message":"Insufficient funds","response_code":"51"}""", "51")]
        [InlineData("""{"status":"failed","message":"x","response_code":"51","responseCode":400}""", "51")]
        [InlineData("""{"status":"failed","message":"x"}""", null)]
        public async Task Exception_response_code_is_read_in_both_spellings_as_a_string(string body, string? expected)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(body, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, default));

            ex.ResponseCode.ShouldBe(expected);
            new MonoApiException(HttpStatusCode.BadRequest, body).ResponseCode.ShouldBe(expected);
        }

        // ---- timestamp / timestamps ----

        [Fact]
        public async Task Timestamps_is_read_when_timestamp_is_absent()
        {
            var response = await SendAsync<JToken>("""{"status":"successful","timestamps":"2024-12-10T15:24:31.212Z","data":{}}""");

            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 12, 10, 15, 24, 31, 212, TimeSpan.Zero));
        }

        [Fact]
        public async Task Timestamps_is_read_when_timestamp_is_null()
        {
            var response = await SendAsync<JToken>("""{"status":"successful","timestamp":null,"timestamps":"2024-12-10T15:24:31Z","data":{}}""");

            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 12, 10, 15, 24, 31, TimeSpan.Zero));
        }

        [Fact]
        public async Task Timestamp_wins_over_timestamps()
        {
            var response = await SendAsync<JToken>(
                """{"status":"successful","timestamp":"2024-01-01T00:00:00Z","timestamps":"2025-01-01T00:00:00Z","data":{}}""");

            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero));
        }

        // ---- Explicit JSON null in JToken-typed properties ----

        [Fact]
        public async Task Explicit_null_in_a_JToken_property_becomes_a_csharp_null()
        {
            const string body = """
                {"status":"successful","data":{"id":"1","meta":null,"object":null,"undeclared":null,
                 "nested":{"id":"2","meta":null,"extra":{"a":null}},"items":[{"id":"3","meta":null}]}}
                """;

            var response = await SendAsync<Loose>(body);

            var data = response.Data.ShouldNotBeNull();
            data.Meta.ShouldBeNull();
            data.Object.ShouldBeNull();
            data.Extra.ShouldBeNull(); // absent
            var nested = data.Nested.ShouldNotBeNull();
            nested.Meta.ShouldBeNull();
            data.Items.ShouldNotBeNull()[0].Meta.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();

            // Everything that mirrors the wire keeps the null token.
            nested.Extra.ShouldBeOfType<JObject>()["a"].ShouldNotBeNull().Type.ShouldBe(JTokenType.Null);
            data.AdditionalProperties["undeclared"].Type.ShouldBe(JTokenType.Null);
            response.Json.ShouldNotBeNull()["data"]!["meta"].ShouldNotBeNull().Type.ShouldBe(JTokenType.Null);
        }

        [Fact]
        public async Task Non_null_JToken_properties_keep_their_value_untouched()
        {
            const string body = """
                {"status":"successful","data":{"meta":"2024-05-22T06:44:42.884Z","extra":[1,null,{"a":1.50}],"object":{"k":"v"}}}
                """;

            var data = (await SendAsync<Loose>(body)).Data.ShouldNotBeNull();

            var meta = data.Meta.ShouldNotBeNull();
            meta.Type.ShouldBe(JTokenType.String); // not turned into a date
            meta.Value<string>().ShouldBe("2024-05-22T06:44:42.884Z");
            var extra = data.Extra.ShouldBeOfType<JArray>();
            extra[1].Type.ShouldBe(JTokenType.Null);
            extra[2]["a"]!.ToString(Formatting.None).ShouldBe("1.50");
            data.Object.ShouldNotBeNull()["k"]!.Value<string>().ShouldBe("v");
        }

        [Fact]
        public async Task A_value_that_does_not_fit_a_JObject_property_is_a_warning_not_an_error()
        {
            var response = await SendAsync<Loose>("""{"status":"successful","data":{"id":"1","object":[1,2]}}""");

            response.Data.ShouldNotBeNull().Id.ShouldBe("1");
            response.Data.Object.ShouldBeNull();
            response.DeserializationWarnings.ShouldNotBeEmpty();
        }

        [Fact]
        public async Task Explicit_null_is_a_csharp_null_in_unenveloped_and_untyped_data()
        {
            (await SendAsync<Loose>("""{"id":"1","meta":null}""", unenveloped: true)).Data.ShouldNotBeNull().Meta.ShouldBeNull();
            (await SendAsync<JToken>("""{"status":"successful","data":null}""")).Data.ShouldBeNull();
        }
    }
}
