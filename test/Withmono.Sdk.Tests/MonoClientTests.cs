using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Tests.Infrastructure;
using Moq;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests
{
    public class MonoClientTests
    {
        private const string Secret = MonoTestClient.SecretKey;

        [Fact]
        public void Exposes_every_resource_group()
        {
            using var client = new MonoClient(Secret);

            client.Customers.ShouldNotBeNull();
            client.Connect.ShouldNotBeNull();
            client.Connect.Auth.ShouldNotBeNull();
            client.Connect.Accounts.ShouldNotBeNull();
            client.Connect.Transactions.ShouldNotBeNull();
            client.Connect.Statements.ShouldNotBeNull();
            client.Connect.Enrichment.ShouldNotBeNull();
            client.Connect.Investments.ShouldNotBeNull();
            client.Connect.Partners.ShouldNotBeNull();
            client.Payments.ShouldNotBeNull();
            client.DirectDebit.ShouldNotBeNull();
            client.Disburse.ShouldNotBeNull();
            client.MoneyOperations.ShouldNotBeNull();
            client.Lookup.ShouldNotBeNull();
            client.Lookup.Bvn.ShouldNotBeNull();
            client.Lookup.Cac.ShouldNotBeNull();
            client.Lookup.Phone.ShouldNotBeNull();
            client.Lookup.Watchlist.ShouldNotBeNull();
            client.Prove.ShouldNotBeNull();
            client.Telco.ShouldNotBeNull();
            client.WhatsAppPayments.ShouldNotBeNull();
            client.Misc.ShouldNotBeNull();
        }

        [Fact]
        public void Options_have_documented_defaults()
        {
            var options = new MonoClientOptions();

            options.BaseUrl.ShouldBe("https://api.withmono.com");
            options.Timeout.ShouldBe(TimeSpan.FromSeconds(30));
            options.SecretKey.ShouldBe(string.Empty);
        }

        [Fact]
        public void Null_arguments_are_rejected()
        {
            Should.Throw<ArgumentNullException>(() => new MonoClient((MonoClientOptions)null!));
            Should.Throw<ArgumentNullException>(() => new MonoClient(null!, new HttpClient()));
            Should.Throw<ArgumentNullException>(() => new MonoClient(new MonoClientOptions(Secret), null!));
        }

        [Fact]
        public void Secret_key_with_control_characters_is_rejected_without_echoing_it()
        {
            var ex = Should.Throw<ArgumentException>(() => new MonoClient("live_sk_abc\r\nx-injected: 1"));
            ex.Message.ShouldNotContain("live_sk_abc");
        }

        [Theory]
        [InlineData("")]
        [InlineData("api.withmono.com")]
        [InlineData("ftp://api.withmono.com")]
        [InlineData("https://api.withmono.com?x=1")]
        public void Invalid_base_url_is_rejected(string baseUrl)
        {
            Should.Throw<ArgumentException>(() => new MonoClient(new MonoClientOptions(Secret) { BaseUrl = baseUrl }));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Invalid_timeout_is_rejected(int seconds)
        {
            Should.Throw<ArgumentOutOfRangeException>(
                () => new MonoClient(new MonoClientOptions(Secret) { Timeout = TimeSpan.FromSeconds(seconds) }));
        }

        [Fact]
        public void Infinite_timeout_is_allowed()
        {
            using var client = new MonoClient(new MonoClientOptions(Secret) { Timeout = Timeout.InfiniteTimeSpan });
            client.ShouldNotBeNull();
        }

        [Fact]
        public async Task Options_are_copied_at_construction()
        {
            var handler = new FakeHttpMessageHandler().EnqueueJson("{}");
            var options = new MonoClientOptions(Secret);
            var client = new MonoClient(options, new HttpClient(handler));

            options.SecretKey = "changed";
            options.BaseUrl = "https://changed.test";
            await client.Transport.SendAsync<JToken>(MonoRequest.Get("/x"), null, default);

            handler.SingleRequest.Header("mono-sec-key").ShouldBe(Secret);
            handler.SingleRequest.Uri.Host.ShouldBe("api.withmono.com");
        }

        [Fact]
        public void Options_to_string_redacts_the_secret_key()
        {
            var text = new MonoClientOptions(Secret).ToString();

            text.ShouldNotContain(Secret);
            text.ShouldContain("[REDACTED]");
            text.ShouldContain("https://api.withmono.com");
            new MonoClientOptions().ToString().ShouldContain("(not set)");
        }

        [Fact]
        public async Task Secret_key_never_appears_in_exceptions()
        {
            var (client, http) = MonoTestClient.Create(o => o.Timeout = TimeSpan.FromMilliseconds(50));
            http.Enqueue(HttpStatusCode.Unauthorized, """{"status":"failed","message":"Invalid secret key"}""")
                .Enqueue(HttpStatusCode.InternalServerError, "oops", "text/plain")
                .Enqueue(HttpStatusCode.OK, "not json", "text/plain")
                .EnqueueException(new HttpRequestException("Connection refused"))
                .EnqueueNeverCompletes()
                .EnqueueNeverCompletes();
            using var cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromMilliseconds(10));

            var exceptions = new[]
            {
                await Record.ExceptionAsync(() => client.Connect.Accounts.AccountBalanceAsync("a")),
                await Record.ExceptionAsync(() => client.Connect.Accounts.AccountBalanceAsync("a")),
                await Record.ExceptionAsync(() => client.Connect.Accounts.AccountBalanceAsync("a")),
                await Record.ExceptionAsync(() => client.Connect.Accounts.AccountBalanceAsync("a")),
                await Record.ExceptionAsync(() => client.Connect.Accounts.AccountBalanceAsync("a")),
                await Record.ExceptionAsync(() => client.Connect.Accounts.AccountBalanceAsync(
                    "a", new RequestOptions { Timeout = Timeout.InfiniteTimeSpan }, cts.Token)),
            };

            exceptions.Select(e => e?.GetType()).ShouldBe(new[]
            {
                typeof(MonoAuthenticationException), typeof(MonoServerException), typeof(MonoInvalidResponseException),
                typeof(MonoNetworkException), typeof(MonoTimeoutException), typeof(OperationCanceledException),
            });
            foreach (var exception in exceptions)
            {
                exception!.ToString().ShouldNotContain(Secret);
                foreach (var value in exception.Data.Values)
                {
                    value?.ToString().ShouldNotBe(Secret);
                }
            }

            // Sanity check: the key really was sent, so the assertions above are meaningful.
            http.Requests.ShouldAllBe(r => r.Header("mono-sec-key") == Secret);
        }

        [Fact]
        public async Task Injected_http_client_is_not_mutated()
        {
            var handler = new FakeHttpMessageHandler().EnqueueJson("{}");
            var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://other.test/base/") };
            httpClient.DefaultRequestHeaders.Add("x-app", "mine");
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MyApp/1.0");
            var timeoutBefore = httpClient.Timeout;

            var client = new MonoClient(new MonoClientOptions(Secret) { Timeout = TimeSpan.FromSeconds(5) }, httpClient);
            await client.Transport.SendAsync<JToken>(MonoRequest.Get("/v2/accounts"), null, default);

            httpClient.BaseAddress.ShouldBe(new Uri("https://other.test/base/"));
            httpClient.Timeout.ShouldBe(timeoutBefore);
            httpClient.DefaultRequestHeaders.Select(h => h.Key).ShouldBe(new[] { "x-app", "User-Agent" }, ignoreOrder: true);
            httpClient.DefaultRequestHeaders.Contains("mono-sec-key").ShouldBeFalse();

            // The request ignores BaseAddress, keeps the caller's default headers and adds the SDK's own.
            var request = handler.SingleRequest;
            request.Uri.AbsoluteUri.ShouldBe("https://api.withmono.com/v2/accounts");
            request.Header("x-app").ShouldBe("mine");
            request.Header("User-Agent").ShouldBe("MyApp/1.0");
            request.Header("mono-sec-key").ShouldBe(Secret);
        }

        [Fact]
        public async Task Injected_http_client_is_not_disposed()
        {
            var handler = new FakeHttpMessageHandler().EnqueueJson("{}");
            var httpClient = new HttpClient(handler);
            var client = new MonoClient(new MonoClientOptions(Secret), httpClient);

            client.Dispose();

            var response = await httpClient.GetAsync("https://example.test/still-usable");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Owned_http_client_is_disposed_with_the_client()
        {
            var client = new MonoClient(new MonoClientOptions(Secret) { BaseUrl = "http://127.0.0.1:9" });

            client.Dispose();
            client.Dispose();

            await Should.ThrowAsync<ObjectDisposedException>(() => client.Connect.Accounts.AccountBalanceAsync("a"));
        }

        [Fact]
        public void Owned_http_client_does_not_follow_redirects()
        {
            MonoClient.CreateHandler().ShouldBeOfType<HttpClientHandler>().AllowAutoRedirect.ShouldBeFalse();
        }

        [Theory]
        [InlineData("GET", HttpStatusCode.Found)]
        [InlineData("POST", HttpStatusCode.TemporaryRedirect)]
        public async Task A_redirect_is_surfaced_and_not_followed(string method, HttpStatusCode status)
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(status, null, "application/json", ("Location", "https://evil.example/steal"));

            var ex = method == "GET"
                ? await Should.ThrowAsync<MonoApiException>(() => client.Connect.Accounts.AccountBalanceAsync("acc_1"))
                : await Should.ThrowAsync<MonoApiException>(() => client.Connect.Accounts.UnlinkAsync("acc_1"));

            ex.ShouldBeOfType<MonoApiException>();
            ex.StatusCode.ShouldBe(status);
            http.Requests.Count.ShouldBe(1);
        }

        [Fact]
        public async Task Secret_key_echoed_by_mono_is_redacted()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.Unauthorized, $$"""{"status":"failed","message":"Invalid key {{Secret}}"}""");

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(
                () => client.Connect.Accounts.AccountBalanceAsync("acc_1"));

            ex.Message.ShouldNotContain(Secret);
            ex.ToString().ShouldNotContain(Secret);
            ex.ApiMessage.ShouldBe("Invalid key [redacted]");
            ex.RawBody.ShouldContain(Secret);
        }

        [Fact]
        public async Task Network_error_messages_are_redacted()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueException(new HttpRequestException("failed for " + Secret));

            var ex = await Should.ThrowAsync<MonoNetworkException>(
                () => client.Connect.Accounts.AccountBalanceAsync("acc_1"));

            ex.Message.ShouldNotContain(Secret);
            ex.Message.ShouldContain("[redacted]");
        }

        [Fact]
        public async Task Resources_can_be_driven_through_a_mocked_transport()
        {
            var transport = new Mock<IMonoTransport>();
            var options = new RequestOptions();
            using var cts = new CancellationTokenSource();
            var expected = new MonoResponse<Models.Connect.AccountBalanceData>(new Models.Connect.AccountBalanceData { Balance = 5 });
            transport
                .Setup(t => t.SendAsync<Models.Connect.AccountBalanceData>(
                    It.Is<MonoRequest>(r => r.Method == HttpMethod.Get && r.Path == "/v2/accounts/abc/balance"), options, cts.Token))
                .ReturnsAsync(expected);

            var client = new MonoClient(transport.Object);
            var response = await client.Connect.Accounts.AccountBalanceAsync("abc", options, cts.Token);

            response.ShouldBeSameAs(expected);
        }
    }
}
