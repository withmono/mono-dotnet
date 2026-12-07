using System;
using System.Net.Http;

namespace Withmono.Sdk.Tests.Infrastructure
{
    /// <summary>
    /// Creates a real <see cref="MonoClient"/> wired to a <see cref="FakeHttpMessageHandler"/>:
    /// <code>
    /// var (client, http) = MonoTestClient.Create();
    /// http.EnqueueJson("""{"status":"successful","data":{"id":"1"}}""");
    /// var response = await client.Connect.Accounts.AccountBalanceAsync("1");
    /// http.SingleRequest.PathAndQuery.ShouldBe("/v2/accounts/1/balance");
    /// </code>
    /// </summary>
    internal static class MonoTestClient
    {
        /// <summary>The secret key used by test clients. Not a real key.</summary>
        public const string SecretKey = "test_sk_unit_tests_0123456789";

        /// <summary>The base URL used by test clients (the production default).</summary>
        public const string BaseUrl = MonoClientOptions.DefaultBaseUrl;

        public static (MonoClient Client, FakeHttpMessageHandler Http) Create(Action<MonoClientOptions>? configure = null)
        {
            var handler = new FakeHttpMessageHandler();
            var options = new MonoClientOptions(SecretKey);
            configure?.Invoke(options);
            return (new MonoClient(options, new HttpClient(handler)), handler);
        }
    }
}
