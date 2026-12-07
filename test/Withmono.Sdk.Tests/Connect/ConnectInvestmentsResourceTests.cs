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
    public class ConnectInvestmentsResourceTests
    {
        // Example from https://docs.mono.co/api/bank-data/investment/assets
        private const string AssetsJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2024-03-15T15:10:57.842Z",
                "data": {
                    "id": "65d76676c4977cf",
                    "balances": {
                        "_u_s_d": 0
                    },
                    "assets": [
                        {
                            "name": "Mrchemicalmusic",
                            "type": "Mixed",
                            "cost": 1071,
                            "return": 1071,
                            "quantity": null,
                            "currency": "USD",
                            "details": {
                                "symbol": null,
                                "price": null,
                                "current_balance": 0
                            }
                        },
                        {
                            "name": "Tiv music plan",
                            "type": "Stocks",
                            "cost": 3719,
                            "return": 3781,
                            "quantity": null,
                            "currency": "USD",
                            "details": {
                                "symbol": null,
                                "price": null,
                                "current_balance": 0
                            }
                        },
                        {
                            "name": "Music",
                            "type": "Stocks",
                            "cost": null,
                            "return": 0,
                            "quantity": null,
                            "currency": "USD",
                            "details": {
                                "symbol": null,
                                "price": null,
                                "current_balance": 0
                            }
                        }
                    ]
                }
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/investment/earnings
        private const string EarningsJson = """
            {   "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2024-03-15T15:09:13.581Z",
                "data": [
                {
                  "id": "618bb1238a2dcf366b563b2e",
                  "amount": 3719,
                  "narration": "Sell 1 shares of CHGG at 37.19 PART fill",
                  "date": "2020-04-17T14:11:14.689Z",
                  "asset": {
                    "symbol": "CHGG",
                    "name": "Chegg",
                    "sale_price": 4684,
                    "quantity_sold": 1
                  }
                },
                {
                  "id": "618bb1238a2dcf366b563b2f",
                  "amount": 958,
                  "narration": "Sell 0.25768629 shares of CHGG at 37.19 FULL fill",
                  "date": "2020-04-17T14:11:14.707Z",
                  "asset": {
                    "symbol": "CHGG",
                    "name": "Chegg",
                    "sale_price": 4684,
                    "quantity_sold": 0.25768629
                  }
                }
              ]
            }
            """;

        [Fact]
        public async Task AssetsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AssetsJson);

            var response = await client.Connect.Investments.AssetsAsync("acc_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/assets");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("65d76676c4977cf");
            data.Balances.ShouldNotBeNull()["_u_s_d"]!.Value<decimal>().ShouldBe(0m);
            var assets = data.Assets.ShouldNotBeNull();
            assets.Count.ShouldBe(3);
            assets[0].Name.ShouldBe("Mrchemicalmusic");
            assets[0].Type.ShouldBe("Mixed");
            assets[0].Cost.ShouldBe(1071m);
            assets[0].Return.ShouldBe(1071m);
            assets[0].Quantity.ShouldBeNull();
            assets[0].Currency.ShouldBe("USD");
            var details = assets[0].Details.ShouldNotBeNull();
            details.Symbol.ShouldBeNull();
            details.Price.ShouldBeNull();
            details.CurrentBalance.ShouldBe(0m);
            assets[1].Return.ShouldBe(3781m);
            assets[2].Cost.ShouldBeNull();
            assets[2].Return.ShouldBe(0m);
            data.AdditionalProperties.ShouldBeEmpty();
            assets[0].AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task AssetsAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "invalid request",
                    "timestamp": "2024-03-15T15:12:49.791Z",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Connect.Investments.AssetsAsync("acc_1"));

            ex.ApiMessage.ShouldBe("invalid request");
        }

        [Fact]
        public async Task EarningsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(EarningsJson);

            var response = await client.Connect.Investments.EarningsAsync("acc_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/earnings");
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Count.ShouldBe(2);
            data[0].Id.ShouldBe("618bb1238a2dcf366b563b2e");
            data[0].Amount.ShouldBe(3719m);
            data[0].Narration.ShouldBe("Sell 1 shares of CHGG at 37.19 PART fill");
            data[0].Date.ShouldBe("2020-04-17T14:11:14.689Z");
            var asset = data[0].Asset.ShouldNotBeNull();
            asset.Symbol.ShouldBe("CHGG");
            asset.Name.ShouldBe("Chegg");
            asset.SalePrice.ShouldBe(4684m);
            asset.QuantitySold.ShouldBe(1m);
            data[1].Amount.ShouldBe(958m);
            data[1].Asset.ShouldNotBeNull().QuantitySold.ShouldBe(0.25768629m);
            data[0].AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task EarningsAsync_surfaces_the_documented_401()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "You are not authorized to access this resource.",
                    "timestamp": "2024-03-15T15:09:54.992Z",
                    "data": null
                }
                """,
                HttpStatusCode.Unauthorized);

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(() => client.Connect.Investments.EarningsAsync("acc_1"));

            ex.ApiMessage.ShouldBe("You are not authorized to access this resource.");
        }

        [Fact]
        public async Task LiabilitiesAsync_sends_the_mapped_request_and_returns_raw_data()
        {
            // No API reference page exists for this operation: the method and path come from the SDK mapping and
            // the data is exposed as raw JSON.
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":{"liabilities":[{"name":"Loan","amount":5000}]}}""");

            var response = await client.Connect.Investments.LiabilitiesAsync("acc_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/liabilities");
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Data.ShouldNotBeNull().SelectToken("liabilities[0].amount")!.Value<decimal>().ShouldBe(5000m);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task Operations_reject_a_missing_account_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();
            var investments = client.Connect.Investments;

            (await Should.ThrowAsync<ArgumentException>(() => investments.AssetsAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => investments.EarningsAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => investments.LiabilitiesAsync(id!))).ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }
    }
}
