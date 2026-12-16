using System;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Tests.Infrastructure;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests
{
    /// <summary>
    /// Key resolution through the internal overload, which stands in for the MONO_SEC_KEY variable, so these
    /// tests never touch the process environment.
    /// </summary>
    public class SecretKeyTests
    {
        private const string Configured = "test_sk_unit_configured";
        private const string FromEnvironment = "test_sk_unit_environment";

        [Fact]
        public void Configured_key_wins_over_the_environment()
        {
            new MonoClientOptions(Configured).ValidatedCopy(FromEnvironment).SecretKey.ShouldBe(Configured);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Environment_key_is_used_when_none_is_configured(string? configured)
        {
            new MonoClientOptions(configured!).ValidatedCopy(FromEnvironment).SecretKey.ShouldBe(FromEnvironment);
        }

        [Fact]
        public void Keys_are_trimmed()
        {
            new MonoClientOptions("  " + Configured + "\n").ValidatedCopy(null).SecretKey.ShouldBe(Configured);
            new MonoClientOptions(null!).ValidatedCopy(FromEnvironment + "\r\n").SecretKey.ShouldBe(FromEnvironment);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\n")]
        [InlineData("\t \r\n")]
        public void Blank_keys_count_as_missing(string blank)
        {
            var ex = Should.Throw<ArgumentException>(() => new MonoClientOptions(blank).ValidatedCopy(blank));

            ex.Message.ShouldContain("MONO_SEC_KEY");
        }

        [Theory]
        [InlineData("sk_live\nsecretpart")]
        [InlineData("sk_live\u0000secretpart")]
        [InlineData("sk_live\u007Fsecretpart")]
        [InlineData("sk_sécretpart")]
        public void Malformed_keys_are_rejected_without_echo(string malformed)
        {
            var configured = Should.Throw<ArgumentException>(() => new MonoClientOptions(malformed).ValidatedCopy(null));
            var environment = Should.Throw<ArgumentException>(() => new MonoClientOptions().ValidatedCopy(malformed));

            configured.Message.ShouldNotContain("secretpart");
            environment.Message.ShouldNotContain("secretpart");
        }
    }

    [CollectionDefinition("Environment", DisableParallelization = true)]
    public class EnvironmentCollection
    {
    }

    /// <summary>Tests that read or change the real MONO_SEC_KEY variable. They never run in parallel.</summary>
    [Collection("Environment")]
    public class SecretKeyEnvironmentTests
    {
        private const string Variable = MonoClientOptions.SecretKeyEnvironmentVariable;

        [Fact]
        public async Task Parameterless_client_reads_MONO_SEC_KEY()
        {
            var previous = Environment.GetEnvironmentVariable(Variable);
            try
            {
                Environment.SetEnvironmentVariable(Variable, MonoTestClient.SecretKey);
                var handler = new FakeHttpMessageHandler().EnqueueJson("""{"status":"successful","data":{}}""");
                using var client = new MonoClient(new MonoClientOptions(), new HttpClient(handler));

                await client.Connect.Accounts.AccountBalanceAsync("acc_1");

                handler.SingleRequest.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
                using var owned = new MonoClient();
                owned.ShouldNotBeNull();
            }
            finally
            {
                Environment.SetEnvironmentVariable(Variable, previous);
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Secret_key_is_required(string? secretKey)
        {
            var previous = Environment.GetEnvironmentVariable(Variable);
            try
            {
                Environment.SetEnvironmentVariable(Variable, null);

                Should.Throw<ArgumentException>(() => new MonoClient(secretKey!));
                Should.Throw<ArgumentException>(() => new MonoClient(new MonoClientOptions { SecretKey = secretKey! }));
                Should.Throw<ArgumentException>(() => new MonoClient(new MonoClientOptions { SecretKey = secretKey! }, new HttpClient()));
            }
            finally
            {
                Environment.SetEnvironmentVariable(Variable, previous);
            }
        }
    }
}
