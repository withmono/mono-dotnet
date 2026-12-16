using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Connect
{
    public class ConnectAuthResourceTests
    {
        // Example responses from https://docs.mono.co/api/bank-data/authorisation/*
        private const string ExchangeTokenJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2024-04-15T18:45:15.371Z",
                "data": {
                    "id": "661d759280dbf646242634cc"
                }
            }
            """;

        private const string InitiateAccountLinkingJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2024-03-18T11:51:41.624Z",
                "data": {
                    "mono_url": "https://link.mono.co/ALGSTO222222WE",
                    "customer": "65f82acd00000003aa9028d",
                    "meta": {
                        "ref": "99008877TEST"
                    },
                    "scope": "auth",
                    "institution": {},
                    "redirect_url": "https://mono.co",
                    "is_multi": false,
                    "created_at": "2024-03-18T11:51:41.605Z"
                }
            }
            """;

        private const string AccountReauthorisationJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2025-05-21T13:51:40.920Z",
                "data": {
                    "mono_url": "https://link.mono.co/ALH0IX10JO89",
                    "customer": "682fd53a74682beb490a0ed4",
                    "account": "682dw53b74682beb490a0ed6",
                    "meta": {
                        "ref": "qazwsxtesting123"
                    },
                    "scope": "reauth",
                    "institution": {
                        "id": "5f2d08c060b92e288828770b",
                        "auth_method": "60d071adf73e6468062ae92a"
                    },
                    "redirect_url": "https://mono.co",
                    "is_multi": false,
                    "created_at": "2025-05-21T13:51:40.912Z"
                }
            }
            """;

        [Fact]
        public async Task ExchangeTokenAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(ExchangeTokenJson);

            var response = await client.Connect.Auth.ExchangeTokenAsync(new ExchangeTokenRequest { Code = "code_abc" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/accounts/auth");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            request.ShouldHaveJsonBody("""{"code":"code_abc"}""");

            response.Status.ShouldBe("successful");
            response.Data.ShouldNotBeNull().Id.ShouldBe("661d759280dbf646242634cc");
            response.Data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task ExchangeTokenAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Invalid authorization code",
                    "timestamp": "2025-05-21T13:32:14.882Z",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Connect.Auth.ExchangeTokenAsync(new ExchangeTokenRequest { Code = "bad" }));

            ex.ApiMessage.ShouldBe("Invalid authorization code");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task InitiateAccountLinkingAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateAccountLinkingJson);

            var response = await client.Connect.Auth.InitiateAccountLinkingAsync(new InitiateAccountLinkingRequest
            {
                Customer = new InitiateAccountLinkingCustomer { Name = "Samuel Olamide", Email = "samuel@neem.com" },
                Meta = new ConnectAuthMeta { Ref = "99008877TEST" },
                RedirectUrl = "https://mono.co",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/accounts/initiate");
            request.ShouldHaveJsonBody("""
                {
                    "customer": {
                        "name": "Samuel Olamide",
                        "email": "samuel@neem.com"
                    },
                    "meta": { "ref": "99008877TEST"},
                    "scope": "auth",
                    "redirect_url": "https://mono.co"
                }
                """);

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.MonoUrl.ShouldBe("https://link.mono.co/ALGSTO222222WE");
            data.Customer.ShouldBe("65f82acd00000003aa9028d");
            data.Meta.ShouldNotBeNull().Ref.ShouldBe("99008877TEST");
            data.Scope.ShouldBe("auth");
            var institution = data.Institution.ShouldNotBeNull();
            institution.Id.ShouldBeNull();
            institution.AuthMethod.ShouldBeNull();
            data.RedirectUrl.ShouldBe("https://mono.co");
            data.IsMulti.ShouldBe(false);
            data.CreatedAt.ShouldBe("2024-03-18T11:51:41.605Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateAccountLinkingAsync_sends_every_documented_body_field()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateAccountLinkingJson);

            await client.Connect.Auth.InitiateAccountLinkingAsync(new InitiateAccountLinkingRequest
            {
                Customer = new InitiateAccountLinkingCustomer { Id = "cus_1" },
                Institution = new InitiateAccountLinkingInstitution { Id = "5f2d08c060b92e288828770b", AuthMethod = "mobile_banking" },
                RedirectUrl = "https://mono.co",
            });

            http.SingleRequest.ShouldHaveJsonBody("""
                {
                    "customer": { "id": "cus_1" },
                    "scope": "auth",
                    "institution": { "id": "5f2d08c060b92e288828770b", "auth_method": "mobile_banking" },
                    "redirect_url": "https://mono.co"
                }
                """);
        }

        [Fact]
        public async Task AccountReauthorisationAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AccountReauthorisationJson);

            var response = await client.Connect.Auth.AccountReauthorisationAsync(new AccountReauthorisationRequest
            {
                Meta = new ConnectAuthMeta { Ref = "099777" },
                Account = "65c4c03aa66a95b572cb5a86",
                RedirectUrl = "https://mono.co",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/accounts/initiate");
            request.ShouldHaveJsonBody("""
                {
                    "meta": { "ref": "099777"},
                    "scope": "reauth",
                    "account": "65c4c03aa66a95b572cb5a86",
                    "redirect_url": "https://mono.co"
                }
                """);

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.MonoUrl.ShouldBe("https://link.mono.co/ALH0IX10JO89");
            data.Customer.ShouldBe("682fd53a74682beb490a0ed4");
            data.Account.ShouldBe("682dw53b74682beb490a0ed6");
            data.Meta.ShouldNotBeNull().Ref.ShouldBe("qazwsxtesting123");
            data.Scope.ShouldBe("reauth");
            data.Institution.ShouldNotBeNull().Id.ShouldBe("5f2d08c060b92e288828770b");
            data.Institution.AuthMethod.ShouldBe("60d071adf73e6468062ae92a");
            data.RedirectUrl.ShouldBe("https://mono.co");
            data.IsMulti.ShouldBe(false);
            data.CreatedAt.ShouldBe("2025-05-21T13:51:40.912Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task AccountReauthorisationAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Invalid account id","data":null}""", HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(
                () => client.Connect.Auth.AccountReauthorisationAsync(new AccountReauthorisationRequest { Account = "x", RedirectUrl = "https://mono.co" }));

            ex.ApiMessage.ShouldBe("Invalid account id");
        }

        [Fact]
        public async Task ExchangeTokenAsync_rejects_a_missing_required_field()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Connect.Auth.ExchangeTokenAsync(new ExchangeTokenRequest { Code = null }));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith("code is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateAccountLinkingAsync_sends_the_python_golden_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateAccountLinkingJson);

            await client.Connect.Auth.InitiateAccountLinkingAsync(NewAccountLinking());

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/accounts/initiate");
            request.ShouldHaveJsonBody("""
                {"customer": {"name": "Samuel Olamide", "email": "samuel@neem.com"}, "scope": "auth", "institution": {"id": "5f2d08bf", "auth_method": "mobile_banking"}, "meta": {"ref": "99008877TEST"}, "redirect_url": "https://mono.co"}
                """);
        }

        [Theory]
        [InlineData("customer")]
        [InlineData("scope")]
        [InlineData("redirect_url")]
        public async Task InitiateAccountLinkingAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = NewAccountLinking();
            switch (wireName)
            {
                case "customer": body.Customer = null; break;
                case "scope": body.Scope = null; break;
                case "redirect_url": body.RedirectUrl = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Auth.InitiateAccountLinkingAsync(body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("account")]
        [InlineData("redirect_url")]
        public async Task AccountReauthorisationAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = new AccountReauthorisationRequest
            {
                Account = "65c4c03aa66a95b572cb5a86",
                Meta = new ConnectAuthMeta { Ref = "099777" },
                RedirectUrl = "https://mono.co",
            };
            switch (wireName)
            {
                case "account": body.Account = null; break;
                case "redirect_url": body.RedirectUrl = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Auth.AccountReauthorisationAsync(body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        private static InitiateAccountLinkingRequest NewAccountLinking() => new()
        {
            Customer = new InitiateAccountLinkingCustomer { Name = "Samuel Olamide", Email = "samuel@neem.com" },
            Scope = "auth",
            Institution = new InitiateAccountLinkingInstitution { Id = "5f2d08bf", AuthMethod = "mobile_banking" },
            Meta = new ConnectAuthMeta { Ref = "99008877TEST" },
            RedirectUrl = "https://mono.co",
        };

        [Fact]
        public async Task Operations_reject_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            (await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Auth.ExchangeTokenAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Auth.InitiateAccountLinkingAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Auth.AccountReauthorisationAsync(null!))).ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }
    }
}
