using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Webhooks
{
    public class MonoWebhookTests
    {
        private const string Secret = "whsec_unit_test_secret";

        private const string Payload = """
            {
              "event": "mono.events.account_updated",
              "event_id": "tDZCfxYASzx75YtXe3zbrgNzQtohDd6AE2BwWRvKf4",
              "timestamp": "2026-01-27T21:00:38.856Z",
              "data": {
                "account": { "_id": "697926f050B9c321c1451dda", "name": "Samuel Olamide", "balance": 22967,
                             "created_at": "2026-01-27T20:58:24.714Z" },
                "meta": { "data_status": "AVAILABLE", "auth_method": "internet_banking" }
              }
            }
            """;

        private sealed class AccountUpdatedData : MonoModel
        {
            [JsonProperty("account")]
            public AccountInfo? Account { get; set; }
        }

        private sealed class AccountInfo : MonoModel
        {
            [JsonProperty("_id")]
            public string? Id { get; set; }

            [JsonProperty("balance")]
            public decimal? Balance { get; set; }
        }

        [Fact]
        public void Header_name_is_the_documented_one()
        {
            MonoWebhook.SecretHeaderName.ShouldBe("mono-webhook-secret");
        }

        [Fact]
        public void Verify_secret_accepts_only_an_exact_match()
        {
            MonoWebhook.VerifySecret(Secret, Secret).ShouldBeTrue();
            MonoWebhook.VerifySecret(new string(Secret.ToCharArray()), Secret).ShouldBeTrue();

            MonoWebhook.VerifySecret(Secret + "x", Secret).ShouldBeFalse();
            MonoWebhook.VerifySecret(Secret.Substring(1), Secret).ShouldBeFalse();
            MonoWebhook.VerifySecret(Secret.ToUpperInvariant(), Secret).ShouldBeFalse();
            MonoWebhook.VerifySecret(" " + Secret, Secret).ShouldBeFalse();
            MonoWebhook.VerifySecret("", Secret).ShouldBeFalse();
            MonoWebhook.VerifySecret(null, Secret).ShouldBeFalse();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Verify_secret_refuses_an_empty_expected_secret(string? expected)
        {
            Should.Throw<ArgumentException>(() => MonoWebhook.VerifySecret("anything", expected!));
            Should.Throw<ArgumentException>(() => MonoWebhook.VerifySecret(null, expected!));
            Should.Throw<ArgumentException>(() => MonoWebhook.ConstructEvent(Payload, "", expected!));
        }

        [Fact]
        public void Construct_event_verifies_and_parses()
        {
            var evt = MonoWebhook.ConstructEvent(Payload, Secret, Secret);

            evt.Event.ShouldBe("mono.events.account_updated");
            evt.EventId.ShouldBe("tDZCfxYASzx75YtXe3zbrgNzQtohDd6AE2BwWRvKf4");
            evt.Timestamp.ShouldBe(new DateTimeOffset(2026, 1, 27, 21, 0, 38, 856, TimeSpan.Zero));
            evt.RawBody.ShouldBe(Payload);
            evt.Json["event"]!.Value<string>().ShouldBe("mono.events.account_updated");
            evt.Data.ShouldNotBeNull()["account"]!["created_at"]!.Type.ShouldBe(JTokenType.String);

            var data = evt.GetData<AccountUpdatedData>().ShouldNotBeNull();
            data.Account.ShouldNotBeNull().Id.ShouldBe("697926f050B9c321c1451dda");
            data.Account.Balance.ShouldBe(22967m);
            data.AdditionalProperties.ShouldContainKey("meta");
            evt.GetData<JObject>().ShouldNotBeNull()["meta"]!["data_status"]!.Value<string>().ShouldBe("AVAILABLE");
        }

        [Theory]
        [InlineData("wrong")]
        [InlineData("")]
        [InlineData(null)]
        public void Construct_event_throws_on_secret_mismatch(string? received)
        {
            var ex = Should.Throw<MonoWebhookVerificationException>(() => MonoWebhook.ConstructEvent(Payload, received, Secret));

            ex.ShouldBeAssignableTo<MonoWebhookException>();
            ex.ShouldBeAssignableTo<MonoException>();
            ex.Message.ShouldNotContain(Secret);
        }

        [Fact]
        public void Secret_is_checked_before_the_payload_is_parsed()
        {
            Should.Throw<MonoWebhookVerificationException>(() => MonoWebhook.ConstructEvent("not json", "wrong", Secret));
        }

        [Theory]
        [InlineData("not json")]
        [InlineData("")]
        [InlineData("[1,2]")]
        [InlineData("\"text\"")]
        public void Malformed_payload_throws_webhook_exception(string payload)
        {
            var ex = Should.Throw<MonoWebhookException>(() => MonoWebhook.ConstructEvent(payload, Secret, Secret));
            ex.ShouldNotBeOfType<MonoWebhookVerificationException>();
        }

        [Fact]
        public void Null_payload_is_rejected()
        {
            Should.Throw<ArgumentNullException>(() => MonoWebhook.ParseEvent(null!));
        }

        [Fact]
        public void Missing_fields_become_null()
        {
            var evt = MonoWebhook.ParseEvent("""{"event":"mono.events.transaction_categorisation","data":null}""");

            evt.Event.ShouldBe("mono.events.transaction_categorisation");
            evt.EventId.ShouldBeNull();
            evt.Timestamp.ShouldBeNull();
            evt.Data.ShouldBeNull();
            evt.GetData<AccountUpdatedData>().ShouldBeNull();
        }
    }
}
