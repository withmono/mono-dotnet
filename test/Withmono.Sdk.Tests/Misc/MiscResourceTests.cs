using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Misc;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Misc
{
    public class MiscResourceTests
    {
        // Example response from https://docs.mono.co/api/miscellaneous/bank-coverage
        private const string BankCoverageJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2024-04-15T16:25:10.620Z",
                "data": [
                    {
                        "id": "5fd0e43ed0c17054e2854730",
                        "institution": "Jaiz Bank",
                        "type": "PERSONAL_BANKING",
                        "nip_code": "000006",
                        "bank_code": "301",
                        "country": "ng",
                        "auth_methods": [
                            {
                                "_id": "60d071aef73e6468062ae9bc",
                                "type": "internet_banking",
                                "name": "Internet Banking",
                                "identifier": "connections.ng.jaiz.retail.web.v1"
                            },
                            {
                                "_id": "61407e41b9d748676ec6a4d8",
                                "type": "mobile_banking",
                                "name": "Mobile Banking",
                                "identifier": "connections.ng.jaiz.retail.mobile.v1"
                            }
                        ],
                        "scope": [
                            {
                                "name": "Financial Data",
                                "type": "financial_data"
                            },
                            {
                                "name": "Onetime Debit",
                                "type": "onetime-debit"
                            },
                            {
                                "name": "Recurring Debit",
                                "type": "recurring-debit"
                            }
                        ]
                    }
                ]
            }
            """;

        [Fact]
        public async Task BankCoverageAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BankCoverageJson);

            var response = await client.Misc.BankCoverageAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/institutions");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request was successfully completed");
            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 4, 15, 16, 25, 10, 620, TimeSpan.Zero));
            response.Pagination.ShouldBeNull();
            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Id.ShouldBe("5fd0e43ed0c17054e2854730");
            item.Institution.ShouldBe("Jaiz Bank");
            item.Type.ShouldBe("PERSONAL_BANKING");
            item.NipCode.ShouldBe("000006");
            item.BankCode.ShouldBe("301");
            item.Country.ShouldBe("ng");
            item.AdditionalProperties.ShouldBeEmpty();

            var authMethods = item.AuthMethods.ShouldNotBeNull();
            authMethods.Count.ShouldBe(2);
            authMethods[0].Id.ShouldBe("60d071aef73e6468062ae9bc");
            authMethods[0].Type.ShouldBe("internet_banking");
            authMethods[0].Name.ShouldBe("Internet Banking");
            authMethods[0].Identifier.ShouldBe("connections.ng.jaiz.retail.web.v1");
            authMethods[0].AdditionalProperties.ShouldBeEmpty();
            authMethods[1].Id.ShouldBe("61407e41b9d748676ec6a4d8");
            authMethods[1].Type.ShouldBe("mobile_banking");
            authMethods[1].Name.ShouldBe("Mobile Banking");
            authMethods[1].Identifier.ShouldBe("connections.ng.jaiz.retail.mobile.v1");

            var scope = item.Scope.ShouldNotBeNull();
            scope.Count.ShouldBe(3);
            scope[0].Name.ShouldBe("Financial Data");
            scope[0].Type.ShouldBe("financial_data");
            scope[0].AdditionalProperties.ShouldBeEmpty();
            scope[1].Name.ShouldBe("Onetime Debit");
            scope[1].Type.ShouldBe("onetime-debit");
            scope[2].Name.ShouldBe("Recurring Debit");
            scope[2].Type.ShouldBe("recurring-debit");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task BankCoverageAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BankCoverageJson);

            await client.Misc.BankCoverageAsync(new BankCoverageQuery
            {
                Type = "personal_banking",
                Country = "ng",
                Scope = "onetime-debit",
                AuthMethod = "internet_banking",
            });

            http.SingleRequest.PathAndQuery.ShouldBe(
                "/v3/institutions?type=personal_banking&country=ng&scope=onetime-debit&auth_method=internet_banking");
        }

        [Fact]
        public async Task BankCoverageAsync_surfaces_an_error_response()
        {
            // The page documents no error example; this is the standard Mono error body.
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Invalid secret key","data":null}""", HttpStatusCode.Unauthorized);

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(() => client.Misc.BankCoverageAsync());

            ex.ApiMessage.ShouldBe("Invalid secret key");
            ex.Status.ShouldBe("failed");
        }

        // Name enquiry has no API reference page: only POST /v1/misc/verify/account is known, so these tests
        // pin the method, path and pass-through behaviour with made-up field names.

        [Fact]
        public async Task NameEnquiryAsync_posts_the_callers_fields_and_returns_the_raw_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":{"any_field":"any value","n":1}}""");

            var body = new NameEnquiryRequest();
            body.AdditionalProperties["field_one"] = "0123456789";
            body.AdditionalProperties["field_two"] = 44;
            var response = await client.Misc.NameEnquiryAsync(body);

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v1/misc/verify/account");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("Content-Type").ShouldNotBeNull().ShouldStartWith("application/json");
            request.ShouldHaveJsonBody("""{"field_one":"0123456789","field_two":44}""");

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data["any_field"]!.Value<string>().ShouldBe("any value");
            data["n"]!.Value<int>().ShouldBe(1);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task NameEnquiryAsync_sends_an_empty_object_when_no_field_is_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");

            var response = await client.Misc.NameEnquiryAsync(new NameEnquiryRequest());

            http.SingleRequest.ShouldHaveJsonBody("{}");
            response.Json.ShouldNotBeNull()["status"]!.Value<string>().ShouldBe("successful");
        }

        [Fact]
        public async Task NameEnquiryAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Misc.NameEnquiryAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task NameEnquiryAsync_surfaces_an_error_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Bad request","data":null}""", HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Misc.NameEnquiryAsync(new NameEnquiryRequest()));

            ex.ApiMessage.ShouldBe("Bad request");
        }
    }
}
