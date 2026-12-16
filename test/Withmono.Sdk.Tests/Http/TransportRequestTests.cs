using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Http
{
    public class TransportRequestTests
    {
        private const string Ok = """{"status":"successful","message":"ok","data":{}}""";

        private sealed class SampleBody : MonoModel
        {
            [JsonProperty("amount")]
            public decimal? Amount { get; set; }

            [JsonProperty("reference")]
            public string? Reference { get; set; }

            [JsonProperty("description")]
            public string? Description { get; set; }

            [JsonProperty("start_date")]
            public string? StartDate { get; set; }
        }

        [Fact]
        public async Task Sends_secret_key_accept_and_user_agent_headers()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);

            await client.Transport.SendAsync<JToken>(MonoRequest.Get("/v2/accounts"), null, default);

            var request = http.SingleRequest;
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("Accept").ShouldBe("application/json");
            request.Header("User-Agent").ShouldNotBeNull().ShouldStartWith("Withmono.Sdk/1.0.0");
            request.Header("x-realtime").ShouldBeNull();
            request.Header("x-session-id").ShouldBeNull();
        }

        [Fact]
        public async Task Builds_absolute_uri_from_base_url_and_path()
        {
            var (client, http) = MonoTestClient.Create(o => o.BaseUrl = "https://example.test/proxy/");
            http.EnqueueJson(Ok);

            await client.Transport.SendAsync<JToken>(MonoRequest.Get("/v2/accounts"), null, default);

            http.SingleRequest.Uri.AbsoluteUri.ShouldBe("https://example.test/proxy/v2/accounts");
        }

        [Fact]
        public async Task Default_base_url_is_the_mono_api()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);

            await client.Transport.SendAsync<JToken>(MonoRequest.Get("/v3/institutions"), null, default);

            http.SingleRequest.Uri.AbsoluteUri.ShouldBe("https://api.withmono.com/v3/institutions");
        }

        [Theory]
        [InlineData("GET")]
        [InlineData("POST")]
        [InlineData("PUT")]
        [InlineData("PATCH")]
        [InlineData("DELETE")]
        public async Task Sends_the_requested_http_method(string method)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);
            var request = method switch
            {
                "GET" => MonoRequest.Get("/x"),
                "POST" => MonoRequest.Post("/x"),
                "PUT" => MonoRequest.Put("/x"),
                "PATCH" => MonoRequest.Patch("/x"),
                _ => MonoRequest.Delete("/x"),
            };

            await client.Transport.SendAsync<JToken>(request, null, default);

            http.SingleRequest.Method.Method.ShouldBe(method);
            http.SingleRequest.Body.ShouldBeNull();
        }

        [Fact]
        public async Task Query_parameters_are_formatted_invariantly_encoded_and_nulls_skipped()
        {
            var previous = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            try
            {
                var (client, http) = MonoTestClient.Create();
                http.EnqueueJson(Ok);
                var request = MonoRequest.Get("/v2/things")
                    .WithQuery("paginate", true)
                    .WithQuery("flag", false)
                    .WithQuery("skipped", null)
                    .WithQuery("limit", 20)
                    .WithQuery("amount", 1234.5m)
                    .WithQuery("ratio", 0.25d)
                    .WithQuery("narration", "a b&c=d/é")
                    .WithQuery("start", "01-10-2020")
                    .WithQuery("from", new DateTime(2024, 5, 22, 6, 44, 42, 884, DateTimeKind.Utc))
                    .WithQuery("at", new DateTimeOffset(2024, 5, 22, 6, 44, 42, TimeSpan.FromHours(1)))
                    .WithQuery("status", new[] { "a", "b" });

                await client.Transport.SendAsync<JToken>(request, null, default);

                http.SingleRequest.PathAndQuery.ShouldBe(
                    "/v2/things?paginate=true&flag=false&limit=20&amount=1234.5&ratio=0.25"
                    + "&narration=a%20b%26c%3Dd%2F%C3%A9&start=01-10-2020"
                    + "&from=2024-05-22T06%3A44%3A42.884Z&at=2024-05-22T06%3A44%3A42.000%2B01%3A00"
                    + "&status=a&status=b");
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        [Fact]
        public async Task Request_options_query_parameters_are_appended_and_replace_same_name()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);
            var options = new RequestOptions();
            options.QueryParameters["page"] = "3";
            options.QueryParameters["extra"] = "x y";

            await client.Transport.SendAsync<JToken>(
                MonoRequest.Get("/v2/things").WithQuery("page", 1).WithQuery("limit", 5), options, default);

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/things?limit=5&page=3&extra=x%20y");
        }

        [Fact]
        public void Path_segments_are_escaped_and_validated()
        {
            MonoPath.Segment("abc123", "id").ShouldBe("abc123");
            MonoPath.Segment("a/b ?c#d", "id").ShouldBe("a%2Fb%20%3Fc%23d");

            Should.Throw<ArgumentNullException>(() => MonoPath.Segment(null, "id")).ParamName.ShouldBe("id");
            Should.Throw<ArgumentException>(() => MonoPath.Segment("", "id")).ParamName.ShouldBe("id");
            Should.Throw<ArgumentException>(() => MonoPath.Segment("   ", "id")).ParamName.ShouldBe("id");
            Should.Throw<ArgumentException>(() => MonoPath.Segment("..", "id")).ParamName.ShouldBe("id");
            Should.Throw<ArgumentException>(() => MonoPath.Segment(".", "id")).ParamName.ShouldBe("id");
        }

        [Fact]
        public void Argument_guards_reject_null_and_empty()
        {
            Should.Throw<ArgumentNullException>(() => MonoPath.NotNull<object>(null, "request")).ParamName.ShouldBe("request");
            Should.Throw<ArgumentNullException>(() => MonoPath.NotNullOrEmpty(null, "sessionId")).ParamName.ShouldBe("sessionId");
            Should.Throw<ArgumentException>(() => MonoPath.NotNullOrEmpty(" ", "sessionId")).ParamName.ShouldBe("sessionId");
            MonoPath.NotNullOrEmpty("abc", "sessionId").ShouldBe("abc");
        }

        [Theory]
        [InlineData("v2/accounts")]
        [InlineData("")]
        [InlineData("/v2/accounts?page=1")]
        public void Request_path_must_be_rooted_and_without_query(string path)
        {
            Should.Throw<ArgumentException>(() => MonoRequest.Get(path));
        }

        [Fact]
        public async Task Json_body_omits_nulls_keeps_additional_properties_and_does_not_rewrite_dates()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);
            var body = new SampleBody { Amount = 20000, Reference = "ref-1", StartDate = "2024-05-22T06:44:42.884Z" };
            body.AdditionalProperties["undocumented"] = new JObject { ["a"] = 1 };

            await client.Transport.SendAsync<JToken>(MonoRequest.Post("/v2/payments/initiate").WithBody(body), null, default);

            var request = http.SingleRequest;
            request.Header("Content-Type").ShouldBe("application/json; charset=utf-8");
            request.Body.ShouldBe(
                """{"amount":20000,"reference":"ref-1","start_date":"2024-05-22T06:44:42.884Z","undocumented":{"a":1}}""");
        }

        [Fact]
        public async Task ShouldHaveJsonBody_compares_structurally()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);

            await client.Transport.SendAsync<JToken>(
                MonoRequest.Post("/x").WithBody(new SampleBody { Amount = 500, Reference = "r" }), null, default);

            http.SingleRequest.ShouldHaveJsonBody("""{ "reference": "r", "amount": 500 }""");
            Should.Throw<ShouldAssertException>(() => http.SingleRequest.ShouldHaveJsonBody("""{"reference":"r"}"""));
            Should.Throw<ShouldAssertException>(() => http.SingleRequest.ShouldHaveJsonBody("""{"reference":"r","amount":501}"""));
        }

        [Fact]
        public async Task Decimals_in_a_json_body_are_written_plainly_and_invariantly()
        {
            var previous = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            try
            {
                var (client, http) = MonoTestClient.Create();
                http.EnqueueJson(Ok).EnqueueJson(Ok).EnqueueJson(Ok);

                foreach (var amount in new[] { 20000.00m, 1234.50m, 79228162514264337593543950335m })
                {
                    await client.Transport.SendAsync<JToken>(
                        MonoRequest.Post("/x").WithBody(new SampleBody { Amount = amount }), null, default);
                }

                http.Requests[0].Body.ShouldBe("""{"amount":20000}""");
                http.Requests[1].Body.ShouldBe("""{"amount":1234.50}""");
                http.Requests[2].Body.ShouldBe("""{"amount":79228162514264337593543950335}""");
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        [Fact]
        public async Task Multipart_body_sends_fields_and_files_and_leaves_the_stream_open()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("type,narration\ndebit,POS purchase\n"));
            var request = MonoRequest.Post("/v2/enrichments/transaction-categorisation")
                .WithFormField("note", "hello")
                .WithFile("file", new MonoFile(stream, "transactions.csv", "text/csv"));

            await client.Transport.SendAsync<JToken>(request, null, default);

            var recorded = http.SingleRequest;
            recorded.Header("Content-Type").ShouldNotBeNull().ShouldStartWith("multipart/form-data; boundary=");
            var body = recorded.Body.ShouldNotBeNull();
            body.ShouldContain("name=\"note\"");
            body.ShouldContain("hello");
            body.ShouldContain("name=\"file\"; filename=\"transactions.csv\"");
            body.ShouldNotContain("filename*");
            body.ShouldContain("Content-Type: text/csv");
            body.ShouldContain("debit,POS purchase");
            stream.CanRead.ShouldBeTrue();
        }

        [Fact]
        public void MonoFile_validates_arguments_and_defaults_content_type()
        {
            Should.Throw<ArgumentNullException>(() => new MonoFile(null!, "a.csv"));
            Should.Throw<ArgumentException>(() => new MonoFile(new MemoryStream(), " "));
            Should.Throw<ArgumentNullException>(() => MonoFile.FromBytes(null!, "a.csv"));
            MonoFile.FromBytes(new byte[] { 1 }, "a.bin").ContentType.ShouldBe("application/octet-stream");
        }

        [Fact]
        public async Task Realtime_and_session_id_options_set_their_headers()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);

            await client.Transport.SendAsync<JToken>(
                MonoRequest.Get("/x"), new RequestOptions { Realtime = true, SessionId = "sess_1" }, default);

            http.SingleRequest.Header("x-realtime").ShouldBe("true");
            http.SingleRequest.Header("x-session-id").ShouldBe("sess_1");
        }

        [Fact]
        public async Task Header_precedence_is_request_then_options_then_extra_headers()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok).EnqueueJson(Ok);
            var request = () => MonoRequest.Get("/x").WithHeader("x-session-id", "from-operation").WithHeader("x-skipped", null);

            await client.Transport.SendAsync<JToken>(request(), new RequestOptions { SessionId = "from-options" }, default);
            var options = new RequestOptions { SessionId = "from-options" };
            options.Headers["X-Session-Id"] = "from-extra-headers";
            options.Headers["x-custom"] = "1";
            await client.Transport.SendAsync<JToken>(request(), options, default);

            http.Requests[0].Header("x-session-id").ShouldBe("from-options");
            http.Requests[0].Header("x-skipped").ShouldBeNull();
            http.Requests[1].Header("x-session-id").ShouldBe("from-extra-headers");
            http.Requests[1].Header("x-custom").ShouldBe("1");
        }

        [Fact]
        public async Task Header_values_with_line_breaks_are_rejected_without_echoing_the_value()
        {
            var (client, http) = MonoTestClient.Create();
            var options = new RequestOptions();
            options.Headers["x-custom"] = "secret-value\r\nx-injected: 1";

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), options, default));

            ex.Message.ShouldNotContain("secret-value");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("POST", false)]
        [InlineData("PUT", false)]
        [InlineData("PATCH", false)]
        [InlineData("DELETE", false)]
        [InlineData("POST", true)]
        [InlineData("PUT", true)]
        [InlineData("PATCH", true)]
        [InlineData("DELETE", true)]
        public async Task A_request_is_sent_exactly_once_even_when_it_fails(string method, bool timesOut)
        {
            var (client, http) = MonoTestClient.Create(o => o.Timeout = TimeSpan.FromMilliseconds(50));
            if (timesOut)
            {
                http.EnqueueNeverCompletes();
            }
            else
            {
                http.Enqueue(System.Net.HttpStatusCode.ServiceUnavailable);
            }

            http.EnqueueJson(Ok);
            const string path = "/v3/payments/mandates/m1/debit";
            var request = method switch
            {
                "POST" => MonoRequest.Post(path),
                "PUT" => MonoRequest.Put(path),
                "PATCH" => MonoRequest.Patch(path),
                _ => MonoRequest.Delete(path),
            };

            if (timesOut)
            {
                await Should.ThrowAsync<MonoTimeoutException>(() => client.Transport.SendAsync<JToken>(request, null, default));
            }
            else
            {
                await Should.ThrowAsync<MonoServerException>(() => client.Transport.SendAsync<JToken>(request, null, default));
            }

            http.Requests.Count.ShouldBe(1);
            http.SingleRequest.Method.Method.ShouldBe(method);
        }

        [Fact]
        public async Task An_additional_property_replaces_a_declared_property_of_the_same_name()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok);
            var request = new Models.Lookup.CreditHistoryRequest { Bvn = "12345678901" };
            request.AdditionalProperties["bvn"] = "22227777222";

            await client.Lookup.CreditHistoryAsync("xds", request);

            http.SingleRequest.Body.ShouldBe("""{"bvn":"22227777222"}""");
        }

        [Fact]
        public async Task Serialization_without_collisions_is_unchanged()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(Ok).EnqueueJson(Ok);
            var whole = new SampleBody { Amount = 20000.00m, Reference = "ref-1", Description = null };
            whole.AdditionalProperties["meta"] = new JObject { ["nested"] = new JObject { ["a"] = 1, ["b"] = "x" } };
            var fractional = new SampleBody { Amount = 1.5m, StartDate = "2024-05-22" };

            await client.Transport.SendAsync<JToken>(MonoRequest.Post("/x").WithBody(whole), null, default);
            await client.Transport.SendAsync<JToken>(MonoRequest.Post("/x").WithBody(fractional), null, default);

            http.Requests[0].Body.ShouldBe("""{"amount":20000,"reference":"ref-1","meta":{"nested":{"a":1,"b":"x"}}}""");
            http.Requests[1].Body.ShouldBe("""{"amount":1.5,"start_date":"2024-05-22"}""");
        }

        [Fact]
        public async Task Null_request_is_rejected()
        {
            var (client, _) = MonoTestClient.Create();
            await Should.ThrowAsync<ArgumentNullException>(() => client.Transport.SendAsync<JToken>(null!, null, default));
        }
    }
}
