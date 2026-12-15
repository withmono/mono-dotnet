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
    public class TransportResponseTests
    {
        private sealed class Item : MonoModel
        {
            [JsonProperty("id")]
            public string? Id { get; set; }

            [JsonProperty("amount")]
            public decimal? Amount { get; set; }

            [JsonProperty("count")]
            public int? Count { get; set; }

            [JsonProperty("created_at")]
            public string? CreatedAt { get; set; }

            [JsonProperty("date")]
            public DateTimeOffset? Date { get; set; }

            [JsonProperty("nested")]
            public Item? Nested { get; set; }
        }

        private static Task<MonoResponse<T>> SendAsync<T>(
            string body, bool unenveloped = false, HttpStatusCode status = HttpStatusCode.OK, params (string, string)[] headers)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(body, status, headers);
            var request = MonoRequest.Get("/x");
            return client.Transport.SendAsync<T>(unenveloped ? request.AsUnenveloped() : request, null, default);
        }

        [Fact]
        public async Task Parses_the_standard_envelope()
        {
            const string body = """
                {"status":"successful","message":"Request was successfully completed","timestamp":"2024-05-22T06:44:42.884Z",
                 "data":{"id":"abc","amount":35232,"count":2}}
                """;

            var response = await SendAsync<Item>(body, status: HttpStatusCode.Created);

            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request was successfully completed");
            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 5, 22, 6, 44, 42, 884, TimeSpan.Zero));
            response.ResponseCode.ShouldBeNull();
            response.Pagination.ShouldBeNull();
            response.Data.ShouldNotBeNull();
            response.Data.Id.ShouldBe("abc");
            response.Data.Amount.ShouldBe(35232m);
            response.Data.Count.ShouldBe(2);
            response.DeserializationWarnings.ShouldBeEmpty();
            response.Headers["content-type"].ShouldStartWith("application/json");
        }

        [Fact]
        public async Task Missing_envelope_fields_become_null()
        {
            var response = await SendAsync<Item>("""{"data":{"id":"abc"}}""");

            response.Status.ShouldBeNull();
            response.Message.ShouldBeNull();
            response.Timestamp.ShouldBeNull();
            response.Data.ShouldNotBeNull().Id.ShouldBe("abc");
            response.Data.Amount.ShouldBeNull();
            response.Data.Nested.ShouldBeNull();
        }

        [Theory]
        [InlineData("""{"status":"successful","message":"ok","data":null}""")]
        [InlineData("""{"status":"successful","message":"ok"}""")]
        public async Task Null_or_missing_data_yields_null(string body)
        {
            var response = await SendAsync<Item>(body);

            response.Data.ShouldBeNull();
            response.Status.ShouldBe("successful");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Response_code_is_read_as_string_whatever_its_json_type()
        {
            (await SendAsync<JToken>("""{"status":"successful","response_code":"00","data":{}}""")).ResponseCode.ShouldBe("00");
            (await SendAsync<JToken>("""{"status":"successful","response_code":200,"data":{}}""")).ResponseCode.ShouldBe("200");
        }

        [Fact]
        public async Task Unparseable_timestamp_becomes_null()
        {
            var response = await SendAsync<JToken>("""{"status":"successful","timestamp":"yesterday","data":{}}""");
            response.Timestamp.ShouldBeNull();
        }

        [Fact]
        public async Task Reads_pagination_from_top_level_meta()
        {
            const string body = """
                {"status":"successful","message":"ok","timestamp":"2024-05-22T06:44:42.884Z","data":[{"id":"1"},{"id":"2"}],
                 "meta":{"total":1571,"pages":158,"previous":null,"next":"https://api.withmono.com/v2/accounts/?page=2"}}
                """;

            var response = await SendAsync<IReadOnlyList<Item>>(body);

            response.Data.ShouldNotBeNull().Count.ShouldBe(2);
            response.Data[1].Id.ShouldBe("2");
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(1571);
            pagination.Pages.ShouldBe(158);
            pagination.Page.ShouldBeNull();
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("https://api.withmono.com/v2/accounts/?page=2");
            pagination.Json["total"]!.Value<int>().ShouldBe(1571);
        }

        [Fact]
        public async Task Reads_pagination_from_paging_nested_in_data()
        {
            const string body = """
                {"status":"successful","message":"ok","data":{"payouts":[{"id":"1"}],
                 "paging":{"total":153,"pages":31,"previous":null,"next":"http://withmono.com/payouts?status=settled&page=2"}}}
                """;

            var response = await SendAsync<JToken>(body);

            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(153);
            pagination.Pages.ShouldBe(31);
            pagination.Next.ShouldBe("http://withmono.com/payouts?status=settled&page=2");
        }

        [Fact]
        public async Task Reads_pagination_from_top_level_paging_with_page_and_missing_fields()
        {
            var response = await SendAsync<JToken>("""{"status":"successful","data":[],"paging":{"total":"7","page":2,"next":3}}""");

            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(7);
            pagination.Page.ShouldBe(2);
            pagination.Pages.ShouldBeNull();
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("3");
        }

        [Fact]
        public async Task Meta_that_is_not_pagination_is_ignored()
        {
            const string body = """
                {"status":"successful","data":{"account":{"id":"1"},"meta":{"data_status":"AVAILABLE","auth_method":"internet_banking"}}}
                """;

            (await SendAsync<JToken>(body)).Pagination.ShouldBeNull();
        }

        [Fact]
        public async Task Unenveloped_object_is_deserialized_whole()
        {
            var response = await SendAsync<Item>("""{"id":"abc","amount":12.5,"status":"active","message":"hi"}""", unenveloped: true);

            response.Data.ShouldNotBeNull().Id.ShouldBe("abc");
            response.Data.Amount.ShouldBe(12.5m);
            response.Data.AdditionalProperties["status"].Value<string>().ShouldBe("active");
            response.Status.ShouldBeNull();
            response.Message.ShouldBeNull();
            response.Pagination.ShouldBeNull();
        }

        [Fact]
        public async Task Unenveloped_array_is_deserialized_whole()
        {
            var response = await SendAsync<IReadOnlyList<Item>>("""[{"id":"1"},{"id":"2"}]""", unenveloped: true);
            response.Data.ShouldNotBeNull().Count.ShouldBe(2);
        }

        private static Task<MonoResponse<T>> SendDetectedAsync<T>(string body)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(body);
            return client.Transport.SendAsync<T>(MonoRequest.Get("/x").AsEnvelopeDetected(), null, default);
        }

        [Theory]
        [InlineData("""{"status":"successful","message":"ok","timestamp":"2024-05-22T06:44:42.884Z","data":{"id":"abc","amount":12.5}}""")]
        [InlineData("""{"status":"successful","data":{"id":"abc","amount":12.5}}""")]
        [InlineData("""{"message":"ok","data":{"id":"abc","amount":12.5}}""")]
        public async Task Detected_envelope_is_unwrapped_when_data_sits_beside_status_or_message(string body)
        {
            var response = await SendDetectedAsync<Item>(body);

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("abc");
            data.Amount.ShouldBe(12.5m);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Detected_envelope_populates_the_envelope_fields()
        {
            var response = await SendDetectedAsync<IReadOnlyList<Item>>(
                """{"status":"successful","message":"ok","timestamp":"2024-05-22T06:44:42.884Z","data":[{"id":"1"},{"id":"2"}]}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("ok");
            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 5, 22, 6, 44, 42, 884, TimeSpan.Zero));
            response.Data.ShouldNotBeNull().Count.ShouldBe(2);
            response.Data[1].Id.ShouldBe("2");
        }

        [Theory]
        [InlineData("""{"id":"abc","status":"active","message":"hi"}""")] // status/message, no data
        [InlineData("""{"id":"abc","data":"x"}""")] // data, no status/message
        public async Task Detected_body_without_the_envelope_is_deserialized_whole(string body)
        {
            var response = await SendDetectedAsync<Item>(body);

            response.Data.ShouldNotBeNull().Id.ShouldBe("abc");
            response.Status.ShouldBeNull();
            response.Message.ShouldBeNull();
            response.Timestamp.ShouldBeNull();
            response.Pagination.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Detected_bare_array_is_deserialized_whole()
        {
            var response = await SendDetectedAsync<IReadOnlyList<Item>>("""[{"id":"1"},{"id":"2"}]""");

            response.Data.ShouldNotBeNull().Count.ShouldBe(2);
            response.Status.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Detected_empty_body_yields_an_empty_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.NoContent);

            var response = await client.Transport.SendAsync<Item>(MonoRequest.Get("/x").AsEnvelopeDetected(), null, default);

            response.Data.ShouldBeNull();
            response.Json.ShouldBeNull();
            response.Status.ShouldBeNull();
        }

        [Fact]
        public async Task Raw_body_and_json_are_preserved_exactly()
        {
            const string body = """{ "status":"successful", "data":{"id":"abc","created_at":"2024-03-18T11:51:41.605Z","amount":10.10,"big":12345678901234567890.123456789,"extra":{"k":[1,2]}} }""";

            var response = await SendAsync<Item>(body);

            response.RawBody.ShouldBe(body);
            var data = response.Json.ShouldNotBeNull()["data"]!;
            data["created_at"]!.Type.ShouldBe(JTokenType.String);
            data["created_at"]!.Value<string>().ShouldBe("2024-03-18T11:51:41.605Z");
            data["amount"]!.ToString(Formatting.None).ShouldBe("10.10");
            data["big"]!.ToString(Formatting.None).ShouldBe("12345678901234567890.123456789");
            response.Data.ShouldNotBeNull().CreatedAt.ShouldBe("2024-03-18T11:51:41.605Z");
            response.Data.Amount.ShouldBe(10.10m);
        }

        [Fact]
        public async Task Unknown_fields_never_throw_and_are_kept_in_additional_properties()
        {
            var response = await SendAsync<Item>("""{"status":"successful","data":{"id":"abc","brand_new":{"x":1},"nested":{"id":"n","other":true}}}""");

            var data = response.Data.ShouldNotBeNull();
            data.AdditionalProperties["brand_new"]["x"]!.Value<int>().ShouldBe(1);
            data.Nested.ShouldNotBeNull().AdditionalProperties["other"].Value<bool>().ShouldBeTrue();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Typed_date_properties_still_deserialize()
        {
            var response = await SendAsync<Item>("""{"status":"successful","data":{"date":"2024-03-18T11:51:41.605+01:00"}}""");
            response.Data.ShouldNotBeNull().Date.ShouldBe(new DateTimeOffset(2024, 3, 18, 11, 51, 41, 605, TimeSpan.FromHours(1)));
        }

        [Fact]
        public async Task A_field_of_an_unexpected_type_is_left_null_with_a_warning()
        {
            var response = await SendAsync<Item>("""{"status":"successful","data":{"id":"abc","count":"many","nested":[1,2]}}""");

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("abc");
            data.Count.ShouldBeNull();
            data.Nested.ShouldBeNull();
            response.DeserializationWarnings.ShouldNotBeEmpty();
            response.Json!["data"]!["count"]!.Value<string>().ShouldBe("many");
        }

        [Fact]
        public async Task Data_of_an_unexpected_shape_yields_null_with_a_warning()
        {
            var response = await SendAsync<Item>("""{"status":"successful","data":[{"id":"1"}]}""");

            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldNotBeEmpty();
            response.Json!["data"]!.Type.ShouldBe(JTokenType.Array);
        }

        [Fact]
        public async Task JToken_data_is_returned_untouched()
        {
            var response = await SendAsync<JToken>("""{"status":"successful","data":{"when":"2024-03-18T11:51:41.605Z"}}""");
            response.Data.ShouldNotBeNull()["when"]!.Type.ShouldBe(JTokenType.String);

            var asObject = await SendAsync<JObject>("""{"status":"successful","data":{"a":1}}""");
            asObject.Data.ShouldNotBeNull()["a"]!.Value<int>().ShouldBe(1);
        }

        [Fact]
        public async Task Empty_success_body_yields_an_empty_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.NoContent);

            var response = await client.Transport.SendAsync<Item>(MonoRequest.Delete("/x"), null, default);

            response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
            response.Data.ShouldBeNull();
            response.Json.ShouldBeNull();
            response.RawBody.ShouldBe(string.Empty);
            response.Status.ShouldBeNull();
        }

        [Fact]
        public async Task Non_json_success_body_throws_invalid_response_with_the_raw_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.OK, "<html>gateway</html>", "text/html");

            var ex = await Should.ThrowAsync<MonoInvalidResponseException>(
                () => client.Transport.SendAsync<Item>(MonoRequest.Get("/x"), null, default));

            ex.StatusCode.ShouldBe(HttpStatusCode.OK);
            ex.RawBody.ShouldBe("<html>gateway</html>");
            ex.Headers["Content-Type"].ShouldStartWith("text/html");
            ex.ShouldBeAssignableTo<MonoException>();
        }

        [Fact]
        public async Task Realtime_headers_are_exposed()
        {
            var response = await SendAsync<JToken>(
                """{"status":"successful","data":{}}""",
                headers: new[] { ("X-Has-New-Data", "true"), ("X-Job-Id", "job_123"), ("X-Job-Status", "PROCESSING") });

            response.HasNewData.ShouldBe(true);
            response.JobId.ShouldBe("job_123");
            response.JobStatus.ShouldBe("PROCESSING");
            response.Headers["x-job-id"].ShouldBe("job_123");
        }

        [Fact]
        public async Task Realtime_properties_are_null_when_headers_are_absent_or_unparseable()
        {
            var absent = await SendAsync<JToken>("""{"status":"successful","data":{}}""");
            absent.HasNewData.ShouldBeNull();
            absent.JobId.ShouldBeNull();
            absent.JobStatus.ShouldBeNull();

            var odd = await SendAsync<JToken>("""{"data":{}}""", headers: new[] { ("x-has-new-data", "maybe") });
            odd.HasNewData.ShouldBeNull();

            var no = await SendAsync<JToken>("""{"data":{}}""", headers: new[] { ("x-has-new-data", "false") });
            no.HasNewData.ShouldBe(false);
        }

        [Fact]
        public void Public_constructor_builds_a_response_for_test_doubles()
        {
            var response = new MonoResponse<Item>(
                new Item { Id = "1" }, rawBody: """{"status":"successful","message":"ok","meta":{"total":1}}""");

            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            response.Data.ShouldNotBeNull().Id.ShouldBe("1");
            response.Status.ShouldBe("successful");
            response.Pagination.ShouldNotBeNull().Total.ShouldBe(1);
            response.Headers.ShouldBeEmpty();

            var bare = new MonoResponse<Item>(null);
            bare.RawBody.ShouldBe(string.Empty);
            bare.Json.ShouldBeNull();
        }
    }
}
