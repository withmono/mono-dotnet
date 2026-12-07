using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Http
{
    public class TransportErrorTests
    {
        private const string Failed = """{"status":"failed","message":"This account does not exist.","data":null}""";

        private static async Task<MonoApiException> FailAsync(
            HttpStatusCode status, string? body = Failed, string contentType = "application/json", params (string, string)[] headers)
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(status, body, contentType, headers);
            return await Should.ThrowAsync<MonoApiException>(
                () => client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, default));
        }

        [Theory]
        [InlineData(400, typeof(MonoValidationException))]
        [InlineData(422, typeof(MonoValidationException))]
        [InlineData(401, typeof(MonoAuthenticationException))]
        [InlineData(402, typeof(MonoRequestFailedException))]
        [InlineData(403, typeof(MonoPermissionException))]
        [InlineData(404, typeof(MonoNotFoundException))]
        [InlineData(409, typeof(MonoConflictException))]
        [InlineData(429, typeof(MonoRateLimitException))]
        [InlineData(500, typeof(MonoServerException))]
        [InlineData(502, typeof(MonoServerException))]
        [InlineData(503, typeof(MonoServerException))]
        [InlineData(504, typeof(MonoServerException))]
        [InlineData(405, typeof(MonoApiException))]
        [InlineData(418, typeof(MonoApiException))]
        [InlineData(304, typeof(MonoApiException))]
        public async Task Status_codes_map_to_exception_types(int status, Type expected)
        {
            var ex = await FailAsync((HttpStatusCode)status);

            ex.GetType().ShouldBe(expected);
            ex.ShouldBeAssignableTo<MonoException>();
            ((int)ex.StatusCode).ShouldBe(status);
            ex.ApiMessage.ShouldBe("This account does not exist.");
            ex.Status.ShouldBe("failed");
            ex.RawBody.ShouldBe(Failed);
            ex.Message.ShouldContain(status.ToString());
            ex.Message.ShouldContain("This account does not exist.");
        }

        [Fact]
        public async Task Error_details_include_response_code_json_and_headers()
        {
            const string body = """
                {"status":"failed","message":"Insufficient funds","response_code":"51","timestamp":"2024-05-21T10:38:02.376Z",
                 "documentation":"https://mono.co/docs/error-codes/400","data":null}
                """;

            var ex = await FailAsync(HttpStatusCode.BadRequest, body, headers: new[] { ("x-request-id", "req_1") });

            ex.ShouldBeOfType<MonoValidationException>();
            ex.ResponseCode.ShouldBe("51");
            ex.ApiMessage.ShouldBe("Insufficient funds");
            ex.Json.ShouldNotBeNull()["documentation"]!.Value<string>().ShouldBe("https://mono.co/docs/error-codes/400");
            ex.Headers["X-Request-Id"].ShouldBe("req_1");
            ex.RawBody.ShouldBe(body);
        }

        [Fact]
        public async Task Numeric_response_code_is_read_as_string()
        {
            var ex = await FailAsync(HttpStatusCode.BadRequest, """{"status":"failed","message":"x","response_code":400}""");
            ex.ResponseCode.ShouldBe("400");
        }

        [Fact]
        public async Task Bare_message_body_is_understood()
        {
            var ex = await FailAsync(HttpStatusCode.Unauthorized, """{"message":"Invalid secret key"}""");

            ex.ShouldBeOfType<MonoAuthenticationException>();
            ex.ApiMessage.ShouldBe("Invalid secret key");
            ex.Status.ShouldBeNull();
            ex.ResponseCode.ShouldBeNull();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Empty_error_body_is_tolerated(string? body)
        {
            var ex = await FailAsync(HttpStatusCode.NotFound, body);

            ex.ShouldBeOfType<MonoNotFoundException>();
            ex.ApiMessage.ShouldBeNull();
            ex.Status.ShouldBeNull();
            ex.Json.ShouldBeNull();
            ex.RawBody.ShouldBe(body ?? string.Empty);
            ex.Message.ShouldBe("Mono API request failed with HTTP 404 (NotFound).");
        }

        [Theory]
        [InlineData("<html><body>502 Bad Gateway</body></html>")]
        [InlineData("upstream connect error")]
        [InlineData("{\"status\":\"failed\",")]
        [InlineData("[1,2,3]")]
        [InlineData("\"just a string\"")]
        public async Task Non_json_or_unexpected_error_body_is_tolerated(string body)
        {
            var ex = await FailAsync(HttpStatusCode.BadGateway, body, "text/html");

            ex.ShouldBeOfType<MonoServerException>();
            ex.ApiMessage.ShouldBeNull();
            ex.RawBody.ShouldBe(body);
            ex.Message.ShouldBe("Mono API request failed with HTTP 502 (BadGateway).");
        }

        [Theory]
        [InlineData("""{"error":"Too many requests"}""", "Too many requests")]
        [InlineData("""{"error":{"message":"Nested message"}}""", "Nested message")]
        [InlineData("""{"message":{"field":"is required"}}""", """{"field":"is required"}""")]
        [InlineData("""{"message":null,"status":{"odd":true}}""", null)]
        public async Task Unusual_error_shapes_are_read_defensively(string body, string? expectedMessage)
        {
            var ex = await FailAsync(HttpStatusCode.BadRequest, body);
            ex.ApiMessage.ShouldBe(expectedMessage);
        }

        [Fact]
        public async Task Rate_limit_exposes_retry_after_seconds()
        {
            var withHeader = await FailAsync((HttpStatusCode)429, Failed, headers: new[] { ("Retry-After", "30") });
            withHeader.ShouldBeOfType<MonoRateLimitException>().RetryAfter.ShouldBe(TimeSpan.FromSeconds(30));

            var without = await FailAsync((HttpStatusCode)429);
            without.ShouldBeOfType<MonoRateLimitException>().RetryAfter.ShouldBeNull();
        }

        [Fact]
        public async Task Connection_failure_becomes_network_exception()
        {
            var (client, http) = MonoTestClient.Create();
            var inner = new HttpRequestException("Connection refused");
            http.EnqueueException(inner);

            var ex = await Should.ThrowAsync<MonoNetworkException>(
                () => client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, default));

            ex.InnerException.ShouldBeSameAs(inner);
            ex.Message.ShouldContain("Connection refused");
            ex.ShouldBeAssignableTo<MonoException>();
        }

        [Fact]
        public async Task Io_failure_becomes_network_exception()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueException(new IOException("The response ended prematurely"));

            await Should.ThrowAsync<MonoNetworkException>(
                () => client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, default));
        }

        [Fact]
        public async Task Client_timeout_becomes_timeout_exception()
        {
            var (client, http) = MonoTestClient.Create(o => o.Timeout = TimeSpan.FromMilliseconds(50));
            http.EnqueueNeverCompletes();

            var ex = await Should.ThrowAsync<MonoTimeoutException>(
                () => client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, CancellationToken.None));

            ex.Timeout.ShouldBe(TimeSpan.FromMilliseconds(50));
            ex.ShouldNotBeAssignableTo<OperationCanceledException>();
            ex.ShouldBeAssignableTo<MonoException>();
        }

        [Fact]
        public async Task Per_call_timeout_overrides_the_client_timeout()
        {
            var (client, http) = MonoTestClient.Create(o => o.Timeout = Timeout.InfiniteTimeSpan);
            http.EnqueueNeverCompletes();

            var ex = await Should.ThrowAsync<MonoTimeoutException>(
                () => client.Transport.SendAsync<JToken>(
                    MonoRequest.Get("/x"), new RequestOptions { Timeout = TimeSpan.FromMilliseconds(50) }, default));

            ex.Timeout.ShouldBe(TimeSpan.FromMilliseconds(50));
        }

        [Fact]
        public async Task Invalid_per_call_timeout_is_rejected()
        {
            var (client, http) = MonoTestClient.Create();

            await Should.ThrowAsync<ArgumentOutOfRangeException>(
                () => client.Transport.SendAsync<JToken>(
                    MonoRequest.Get("/x"), new RequestOptions { Timeout = TimeSpan.Zero }, default));
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task Timeout_of_the_injected_http_client_also_becomes_timeout_exception()
        {
            var handler = new FakeHttpMessageHandler().EnqueueNeverCompletes();
            using var httpClient = new HttpClient(handler) { Timeout = TimeSpan.FromMilliseconds(50) };
            var client = new MonoClient(new MonoClientOptions(MonoTestClient.SecretKey), httpClient);

            await Should.ThrowAsync<MonoTimeoutException>(
                () => client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, default));
        }

        [Fact]
        public async Task Caller_cancellation_surfaces_as_operation_canceled_with_the_callers_token()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueNeverCompletes();
            using var cts = new CancellationTokenSource();

            var call = client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, cts.Token);
            cts.Cancel();

            var ex = await Should.ThrowAsync<OperationCanceledException>(() => call);
            ex.CancellationToken.ShouldBe(cts.Token);
            ex.ShouldNotBeAssignableTo<MonoException>();
        }

        [Fact]
        public async Task Already_cancelled_token_surfaces_as_operation_canceled()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("{}");

            await Should.ThrowAsync<OperationCanceledException>(
                () => client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, new CancellationToken(canceled: true)));
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public void Api_exceptions_can_be_constructed_for_test_doubles()
        {
            var ex = new MonoNotFoundException(HttpStatusCode.NotFound, Failed);

            ex.ApiMessage.ShouldBe("This account does not exist.");
            ex.Headers.ShouldBeEmpty();
            new MonoApiException(HttpStatusCode.BadRequest).RawBody.ShouldBe(string.Empty);
        }
    }
}
