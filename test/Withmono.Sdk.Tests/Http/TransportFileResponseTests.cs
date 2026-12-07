using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Tests.Infrastructure;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Http
{
    public class TransportFileResponseTests
    {
        // Not valid UTF-8 on purpose: a text round trip would corrupt it.
        private static readonly byte[] Pdf =
            Encoding.ASCII.GetBytes("%PDF-1.7\n").Concat(new byte[] { 0x00, 0xFF, 0xFE, 0x80, 0xC3, 0x28, 0xEF, 0xBB, 0xBF, 0x0D, 0x0A }).ToArray();

        [Fact]
        public async Task Returns_the_exact_bytes_with_content_type_file_name_status_and_headers()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueBytes(Pdf, "application/pdf", HttpStatusCode.OK, "status-report.pdf", ("x-request-id", "req_1"));

            var file = await client.Transport.SendFileAsync(MonoRequest.Get("/x").WithQuery("a", 1), null, default);

            file.Content.ShouldBe(Pdf);
            file.ContentType.ShouldBe("application/pdf");
            file.FileName.ShouldBe("status-report.pdf");
            file.StatusCode.ShouldBe(HttpStatusCode.OK);
            file.Headers["X-Request-Id"].ShouldBe("req_1");
            file.Headers["content-type"].ShouldBe("application/pdf");
            file.Headers.ShouldContainKey("Content-Disposition");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/x?a=1");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("Accept").ShouldBe("*/*");
        }

        [Fact]
        public async Task A_leading_utf8_bom_is_not_stripped_from_a_file()
        {
            var bytes = new byte[] { 0xEF, 0xBB, 0xBF, 0x41 };
            var (client, http) = MonoTestClient.Create();
            http.EnqueueBytes(bytes, "application/octet-stream");

            (await client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default)).Content.ShouldBe(bytes);
        }

        [Fact]
        public async Task Missing_content_type_and_disposition_are_null_and_parameters_are_dropped()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueBytes(Pdf, contentType: null);
            http.EnqueueBytes(Pdf, contentType: "application/pdf; charset=binary");

            var first = await client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default);
            var second = await client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default);

            first.ContentType.ShouldBeNull();
            first.FileName.ShouldBeNull();
            second.ContentType.ShouldBe("application/pdf");
        }

        [Theory]
        [InlineData("attachment; filename=report.pdf", "report.pdf")]
        [InlineData("attachment; filename=\"my report.pdf\"", "my report.pdf")]
        [InlineData("attachment; filename=\"plain.pdf\"; filename*=UTF-8''r%C3%A9sum%C3%A9.pdf", "résumé.pdf")]
        [InlineData("attachment; filename=\"../../etc/passwd\"", "passwd")]
        [InlineData("attachment; filename=\"C:\\\\temp\\\\x.pdf\"", "x.pdf")]
        [InlineData("attachment; filename=\"..\"", null)]
        [InlineData("inline", null)]
        [InlineData(";;; not a disposition", null)]
        public async Task File_name_comes_from_content_disposition(string disposition, string? expected)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueBytes(Pdf, headers: ("Content-Disposition", disposition));

            var file = await client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default);

            file.FileName.ShouldBe(expected);
            file.Content.ShouldBe(Pdf);
        }

        [Fact]
        public async Task An_empty_2xx_body_is_an_empty_file()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.NoContent);

            var file = await client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default);

            file.StatusCode.ShouldBe(HttpStatusCode.NoContent);
            file.Content.ShouldBeEmpty();
            file.ContentType.ShouldBeNull();
        }

        [Fact]
        public async Task A_2xx_json_body_is_returned_as_bytes_not_parsed()
        {
            const string json = """{"status":"successful","message":"Report is being generated","data":null}""";
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(json, HttpStatusCode.Accepted);

            var file = await client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default);

            file.StatusCode.ShouldBe(HttpStatusCode.Accepted);
            file.ContentType.ShouldBe("application/json");
            Encoding.UTF8.GetString(file.Content).ShouldBe(json);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest, typeof(MonoValidationException))]
        [InlineData(HttpStatusCode.Unauthorized, typeof(MonoAuthenticationException))]
        [InlineData(HttpStatusCode.Forbidden, typeof(MonoPermissionException))]
        [InlineData(HttpStatusCode.NotFound, typeof(MonoNotFoundException))]
        [InlineData(HttpStatusCode.TooManyRequests, typeof(MonoRateLimitException))]
        [InlineData(HttpStatusCode.InternalServerError, typeof(MonoServerException))]
        public async Task Non_2xx_maps_to_the_typed_exception_with_the_json_body_parsed(HttpStatusCode status, Type expected)
        {
            const string body = """{"status":"failed","message":"No report","response_code":"99","timestamp":"2024-02-15T14:34:17.883Z"}""";
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(body, status, ("x-request-id", "req_2"));

            var ex = await Should.ThrowAsync<MonoApiException>(
                () => client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default));

            ex.ShouldBeOfType(expected);
            ex.StatusCode.ShouldBe(status);
            ex.Status.ShouldBe("failed");
            ex.ApiMessage.ShouldBe("No report");
            ex.ResponseCode.ShouldBe("99");
            ex.RawBody.ShouldBe(body);
            ex.Json.ShouldNotBeNull();
            ex.Headers["x-request-id"].ShouldBe("req_2");
        }

        [Fact]
        public async Task Non_2xx_with_a_binary_body_still_throws()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueBytes(Pdf, "application/pdf", HttpStatusCode.BadGateway);

            var ex = await Should.ThrowAsync<MonoServerException>(
                () => client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default));

            ex.Json.ShouldBeNull();
            ex.ApiMessage.ShouldBeNull();
        }

        [Fact]
        public async Task Network_failure_timeout_and_cancellation_behave_as_for_json_requests()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueException(new HttpRequestException("boom"));
            http.EnqueueNeverCompletes();

            await Should.ThrowAsync<MonoNetworkException>(
                () => client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, default));
            await Should.ThrowAsync<MonoTimeoutException>(
                () => client.Transport.SendFileAsync(
                    MonoRequest.Get("/x"), new RequestOptions { Timeout = TimeSpan.FromMilliseconds(50) }, default));

            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            await Should.ThrowAsync<OperationCanceledException>(
                () => client.Transport.SendFileAsync(MonoRequest.Get("/x"), null, cancelled.Token));
            http.Requests.Count.ShouldBe(2);
        }

        [Fact]
        public async Task Request_options_apply_to_file_requests()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueBytes(Pdf);
            var options = new RequestOptions { SessionId = "sess_1" };
            options.Headers["x-extra"] = "1";
            options.QueryParameters["page"] = "2";

            await client.Transport.SendFileAsync(MonoRequest.Get("/x"), options, default);

            var request = http.SingleRequest;
            request.PathAndQuery.ShouldBe("/x?page=2");
            request.Header("x-session-id").ShouldBe("sess_1");
            request.Header("x-extra").ShouldBe("1");
        }

        [Fact]
        public async Task WriteToAsync_and_OpenRead_give_the_same_bytes()
        {
            var file = new MonoFileResponse(Pdf, "application/pdf", "a.pdf");

            using var destination = new MemoryStream();
            await file.WriteToAsync(destination);
            destination.ToArray().ShouldBe(Pdf);

            using var source = file.OpenRead();
            source.CanWrite.ShouldBeFalse();
            using var copy = new MemoryStream();
            await source.CopyToAsync(copy);
            copy.ToArray().ShouldBe(Pdf);

            await Should.ThrowAsync<ArgumentNullException>(() => file.WriteToAsync(null!));
        }

        [Fact]
        public void Hand_built_file_response_has_safe_defaults()
        {
            var file = new MonoFileResponse(Pdf);

            file.StatusCode.ShouldBe(HttpStatusCode.OK);
            file.ContentType.ShouldBeNull();
            file.FileName.ShouldBeNull();
            file.Headers.ShouldBeEmpty();
            Should.Throw<ArgumentNullException>(() => new MonoFileResponse(null!)).ParamName.ShouldBe("content");
        }
    }
}
