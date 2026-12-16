using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Payments;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Payments
{
    public class PaymentsResourceTests
    {
        // Example response ("Onetime-Debit") from https://docs.mono.co/api/directpay/initiate, with the docs'
        // "liveMode" renamed to "live_mode", the name Mono's sandbox actually sends.
        private const string InitiateJson = """
            {
                "status": "successful",
                "message": "Payment Initiated Successfully",
                "timestamp": "2025-05-21T21:58:21.087Z",
                "data": {
                    "id": "ODW2QV0WLIDG",
                    "mono_url": "https://checkout.mono.co/ODW2QV0WLIDG",
                    "type": "onetime-debit",
                    "method": "transfer",
                    "amount": 21000,
                    "description": "Ticket",
                    "reference": "ref03098",
                    "customer": "67aa0961271cb661d8cbae3b",
                    "institution": "5f2d08bf60b92e2888287704",
                    "auth_method": "internet_banking",
                    "redirect_url": "https://mono.co",
                    "created_at": "2025-05-21T21:58:21.078Z",
                    "updated_at": "2025-05-21T21:58:21.078Z",
                    "meta": {},
                    "live_mode": true
                }
            }
            """;

        // Split response from https://docs.mono.co/docs/payments/split-payments (the guide's stray "]" removed and
        // "liveMode" renamed to "live_mode", the name Mono's sandbox actually sends).
        private const string InitiateSplitJson = """
            {
                "status": "successful",
                "message": "Payment Initiated Successfully",
                "timestamp": "2024-12-10T18:10:43.887Z",
                "data": {
                    "id": "ODDZI5AT7NQW",
                    "mono_url": "https://checkout.mono.co/ODDZI5AT7NQW",
                    "type": "onetime-debit",
                    "method": "account",
                    "amount": 450000,
                    "description": "testing split payment 7",
                    "reference": "testsplitiddientdoi7",
                    "customer": "673b783a737146d49343f6ed",
                    "created_at": "2024-12-10T18:10:43.882Z",
                    "updated_at": "2024-12-10T18:10:43.882Z",
                    "meta": null,
                    "live_mode": true,
                    "split": {
                        "type": "percentage",
                        "fee_bearer": "business",
                        "distribution": [
                            {
                                "account": "673e258cbfc6fc07bf0f34b3",
                                "value": 50,
                                "max": 200
                            },
                            {
                                "account": "673b40afbfc6fc07bf0e4d07",
                                "value": 40
                            }
                        ]
                    }
                }
            }
            """;

        // Example response from https://docs.mono.co/api/directpay/verify, with the docs' "feeBearer" and "liveMode"
        // renamed to "fee_bearer" and "live_mode", the names Mono's sandbox actually sends.
        private const string VerifyJson = """
            {
                "status": "successful",
                "message": "Payment retrieved successfully",
                "timestamp": "2025-06-11T12:50:08.866Z",
                "data": {
                    "id": "6836e6addc85c314cfbb400a",
                    "meta": null,
                    "instruments": [
                        "6836e6addc85c314cfbb400a"
                    ],
                    "channel": "mandate",
                    "fee": 5500,
                    "fee_bearer": "business",
                    "type": "variable-debit",
                    "status": "successful",
                    "amount": 20000,
                    "currency": "NGN",
                    "description": "Ticket",
                    "reference": "iupr81gt9jksgn812odtcc6u",
                    "live_mode": true,
                    "account": {
                        "name": "Samuel Olamide",
                        "accountNumber": "012345678",
                        "currency": "NGN",
                        "type": "mandate_account",
                        "institution": {
                            "name": "ALAT by WEMA",
                            "bankCode": "035",
                            "type": "PERSONAL_BANKING"
                        }
                    },
                    "customer": "6836e648bcb53ec765cc2c51",
                    "refunded": false,
                    "created_at": "2025-05-31T11:43:00.061Z",
                    "updated_at": "2025-05-31T11:43:02.301Z",
                    "device_fingerprint": null,
                    "ip_address": null,
                    "flag_rule_names": [],
                    "flag_reasons": [],
                    "held_settlement": false
                }
            }
            """;

        // Example response ("Transactions") from https://docs.mono.co/api/directpay/fetch-payments
        // (the docs' "..." elision after the second payment removed so that it is valid JSON).
        private const string FetchAllJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2025-06-11T12:38:25.798Z",
                "data": {
                    "payments": [
                        {
                            "id": "683aeb444db1ba1bf92ad6df",
                            "instruments": [
                                "6836e6addc85c314cfbb400a"
                            ],
                            "channel": "mandate",
                            "fee": 5500,
                            "fee_bearer": "business",
                            "type": "variable-debit",
                            "status": "successful",
                            "amount": 20000,
                            "currency": "NGN",
                            "description": "Books and Sports Limited",
                            "reference": "iupr81gt9jksgn812odtcc6e",
                            "account": {
                                "id": "6836e75cc511bb53165c3f42",
                                "name": "SAMUEL OLAMIDE",
                                "account_number": "0123456789",
                                "currency": "NGN",
                                "institution": {
                                    "id": "5f5b530a67ffc15e5911e0d2",
                                    "name": "ALAT by WEMA",
                                    "type": "PERSONAL_BANKING"
                                },
                                "created_at": "2025-05-28T10:37:16.407Z",
                                "updated_at": "2025-05-31T11:43:00.354Z"
                            },
                            "customer": {
                                "id": "6836e648bcb53ec765cc2c50",
                                "name": "IB",
                                "created_at": "2025-05-28T10:32:40.448Z",
                                "updated_at": "2025-05-28T10:32:40.448Z"
                            },
                            "refunded": false,
                            "flag_rule_names": [],
                            "flag_reasons": [],
                            "created_at": "2025-05-31T11:43:00.061Z",
                            "updated_at": "2025-05-31T11:43:02.301Z"
                        },
                        {
                            "id": "6839afa3cd2e24e71c0eca6b",
                            "instruments": [
                                "6836e6addc85c314cfbb400a"
                            ],
                            "channel": "mandate",
                            "fee": 5500,
                            "fee_bearer": "business",
                            "type": "variable-debit",
                            "status": "failed",
                            "amount": 20000,
                            "currency": "NGN",
                            "description": "FBNQuest Asset Management",
                            "reference": "nejhxji3b1cwo56tv8qkuybi",
                            "account": {
                                "id": "6836e75cc511bb53165c3f42",
                                "name": "SAMUEL OLAMIDE",
                                "account_number": "0123456789",
                                "currency": "NGN",
                                "institution": {
                                    "id": "5f5b530a67ffc15e5911e0d2",
                                    "name": "ALAT by WEMA",
                                    "type": "PERSONAL_BANKING"
                                },
                                "created_at": "2025-05-28T10:37:16.407Z",
                                "updated_at": "2025-05-31T11:43:00.354Z"
                            },
                            "customer": {
                                "id": "6836e648bcb53ec765cc2c50",
                                "name": "IB",
                                "created_at": "2025-05-28T10:32:40.448Z",
                                "updated_at": "2025-05-28T10:32:40.448Z"
                            },
                            "refunded": false,
                            "flag_rule_names": [],
                            "flag_reasons": [],
                            "created_at": "2025-05-30T13:16:19.186Z",
                            "updated_at": "2025-05-30T13:16:20.186Z"
                        }
                    ]
                },
                "meta": {
                    "paging": {
                        "total": 3,
                        "pages": 1,
                        "previous": null,
                        "next": null
                    }
                }
            }
            """;

        [Fact]
        public async Task InitiateOnetimePaymentAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateJson);

            var response = await client.Payments.InitiateOnetimePaymentAsync(new InitiateOnetimePaymentRequest
            {
                Amount = 20000,
                Method = "account",
                Account = "678f7bc977eb9afb06fff11f",
                Description = "testing",
                Reference = "testing10039819098",
                RedirectUrl = "https://mono.co",
                Customer = new InitiateOnetimePaymentCustomer
                {
                    Email = "samuel@neem.com",
                    Phone = "08122334455",
                    Address = "home address",
                    Identity = new InitiateOnetimePaymentIdentity { Type = "bvn", Number = "22110033445" },
                    Name = "Samuel Olamide",
                },
                Meta = new Dictionary<string, object>(),
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/payments/initiate");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                    "amount": 20000,
                    "type": "onetime-debit",
                    "method": "account",
                    "account": "678f7bc977eb9afb06fff11f",
                    "description": "testing",
                    "reference": "testing10039819098",
                    "redirect_url": "https://mono.co",
                    "customer": {
                        "email": "samuel@neem.com",
                        "phone": "08122334455",
                        "address": "home address",
                        "identity": {
                            "type": "bvn",
                            "number": "22110033445"
                        },
                        "name": "Samuel Olamide"
                    },
                    "meta": {}
                }
                """);
            // The kobo amount must reach Mono as the integer that was given.
            request.Body.ShouldNotBeNull().ShouldContain("\"amount\":20000,");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Payment Initiated Successfully");
            response.Timestamp.ShouldBe(new DateTimeOffset(2025, 5, 21, 21, 58, 21, 87, TimeSpan.Zero));
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("ODW2QV0WLIDG");
            data.MonoUrl.ShouldBe("https://checkout.mono.co/ODW2QV0WLIDG");
            data.Type.ShouldBe("onetime-debit");
            data.Method.ShouldBe("transfer");
            data.Amount.ShouldBe(21000m);
            data.Description.ShouldBe("Ticket");
            data.Reference.ShouldBe("ref03098");
            data.Customer.ShouldBe("67aa0961271cb661d8cbae3b");
            data.Institution.ShouldBe("5f2d08bf60b92e2888287704");
            data.AuthMethod.ShouldBe("internet_banking");
            data.RedirectUrl.ShouldBe("https://mono.co");
            data.CreatedAt.ShouldBe("2025-05-21T21:58:21.078Z");
            data.UpdatedAt.ShouldBe("2025-05-21T21:58:21.078Z");
            data.Meta.ShouldNotBeNull().Type.ShouldBe(JTokenType.Object);
            data.LiveMode.ShouldBe(true);
            data.Split.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateOnetimePaymentAsync_sends_institution_and_split_and_maps_the_split_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateSplitJson);

            var response = await client.Payments.InitiateOnetimePaymentAsync(new InitiateOnetimePaymentRequest
            {
                Method = "account",
                Reference = "testsplitiientoi7",
                Description = "testing split payment 7",
                Customer = new InitiateOnetimePaymentCustomer { Name = "Samuel Olamide", Email = "samuel@neem.com" },
                Amount = 450000,
                Institution = new InitiateOnetimePaymentInstitution
                {
                    Id = "5f2d08bf60b92e2888287704",
                    AuthMethod = "internet_banking",
                    AccountNumber = "0123456789",
                },
                Meta = new Dictionary<string, object> { ["order"] = "A-17" },
                Split = new InitiateOnetimePaymentSplit
                {
                    Type = "percentage",
                    FeeBearer = "business",
                    Distribution = new List<InitiateOnetimePaymentSplitDistribution>
                    {
                        new() { Account = "673e258cbfc6fc07bf0f34b3", Value = 50, Max = 20000 },
                        new() { Account = "673b40afbfc6fc07bf0e4d07", Value = 40 },
                    },
                },
            });

            http.SingleRequest.ShouldHaveJsonBody("""
                {
                    "method": "account",
                    "type": "onetime-debit",
                    "reference": "testsplitiientoi7",
                    "description": "testing split payment 7",
                    "customer": {
                        "name": "Samuel Olamide",
                        "email": "samuel@neem.com"
                    },
                    "amount": 450000,
                    "institution": {
                        "id": "5f2d08bf60b92e2888287704",
                        "auth_method": "internet_banking",
                        "account_number": "0123456789"
                    },
                    "meta": { "order": "A-17" },
                    "split": {
                        "type": "percentage",
                        "fee_bearer": "business",
                        "distribution": [
                            {
                                "account": "673e258cbfc6fc07bf0f34b3",
                                "value": 50,
                                "max": 20000
                            },
                            {
                                "account": "673b40afbfc6fc07bf0e4d07",
                                "value": 40
                            }
                        ]
                    }
                }
                """);

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("ODDZI5AT7NQW");
            data.Amount.ShouldBe(450000m);
            data.Customer.ShouldBe("673b783a737146d49343f6ed");
            data.Institution.ShouldBeNull();
            data.Meta.ShouldBeNull(); // explicit JSON null becomes a C# null
            var split = data.Split.ShouldNotBeNull();
            split.Type.ShouldBe("percentage");
            split.FeeBearer.ShouldBe("business");
            var distribution = split.Distribution.ShouldNotBeNull();
            distribution.Count.ShouldBe(2);
            distribution[0].Account.ShouldBe("673e258cbfc6fc07bf0f34b3");
            distribution[0].Value.ShouldBe(50m);
            distribution[0].Max.ShouldBe(200m);
            distribution[1].Account.ShouldBe("673b40afbfc6fc07bf0e4d07");
            distribution[1].Value.ShouldBe(40m);
            distribution[1].Max.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateOnetimePaymentAsync_maps_the_sandbox_reply()
        {
            // Shaped like a reply recorded from Mono's sandbox (values are synthetic).
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Payment Initiated Successfully",
                    "timestamp": "2026-01-02T03:04:05.006Z",
                    "data": {
                        "id": "txreq_test0000001",
                        "mono_url": "https://checkout.mono.co/txreq_test0000001",
                        "type": "onetime-debit",
                        "method": "account",
                        "amount": 150000,
                        "description": "Test order",
                        "reference": "TESTREF0001",
                        "customer": "000000000000000000000001",
                        "created_at": "2026-01-02T03:04:05.000Z",
                        "updated_at": "2026-01-02T03:04:05.000Z",
                        "meta": null,
                        "live_mode": false
                    }
                }
                """);

            var response = await client.Payments.InitiateOnetimePaymentAsync(new InitiateOnetimePaymentRequest { Amount = 150000, Description = "Shipping fee", Reference = "testing10039819098" });

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("txreq_test0000001");
            data.MonoUrl.ShouldBe("https://checkout.mono.co/txreq_test0000001");
            data.Method.ShouldBe("account");
            data.Amount.ShouldBe(150000m);
            data.Customer.ShouldBe("000000000000000000000001");
            data.Meta.ShouldBeNull();
            data.LiveMode.ShouldBe(false);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateOnetimePaymentAsync_does_not_change_fractional_values()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateJson);

            await client.Payments.InitiateOnetimePaymentAsync(new InitiateOnetimePaymentRequest
            {
                Amount = 20000,
                Description = "Shipping fee",
                Reference = "testing10039819098",
                Split = new InitiateOnetimePaymentSplit
                {
                    Distribution = new List<InitiateOnetimePaymentSplitDistribution> { new() { Account = "sub_1", Value = 0.25m } },
                },
            });

            http.SingleRequest.ShouldHaveJsonBody(
                """{"amount":20000,"type":"onetime-debit","description":"Shipping fee","reference":"testing10039819098","split":{"distribution":[{"account":"sub_1","value":0.25}]}}""");
        }

        [Fact]
        public async Task InitiateOnetimePaymentAsync_sends_only_the_required_fields()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateJson);

            await client.Payments.InitiateOnetimePaymentAsync(new InitiateOnetimePaymentRequest
            {
                Amount = 20000,
                Description = "Shipping fee",
                Reference = "testing10039819098",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/payments/initiate");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody(
                """{"amount":20000,"type":"onetime-debit","description":"Shipping fee","reference":"testing10039819098"}""");
        }

        [Theory]
        [InlineData("amount")]
        [InlineData("description")]
        [InlineData("reference")]
        public async Task InitiateOnetimePaymentAsync_rejects_a_missing_required_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = new InitiateOnetimePaymentRequest
            {
                Amount = 20000,
                Description = "Shipping fee",
                Reference = "testing10039819098",
            };
            switch (field)
            {
                case "amount": request.Amount = null; break;
                case "description": request.Description = null; break;
                case "reference": request.Reference = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Payments.InitiateOnetimePaymentAsync(request));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldBe($"{field} is required. (Parameter 'request')");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateOnetimePaymentAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Payments.InitiateOnetimePaymentAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateOnetimePaymentAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Invalid reference, please retry with a unique reference",
                    "timestamp": "2024-05-22T07:07:55.464Z",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Payments.InitiateOnetimePaymentAsync(new InitiateOnetimePaymentRequest { Amount = 20000, Description = "Shipping fee", Reference = "testing10039819098" }));

            ex.ApiMessage.ShouldBe("Invalid reference, please retry with a unique reference");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task InitiateOnetimePaymentAsync_is_sent_once_when_mono_fails()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Internal error","data":null}""", HttpStatusCode.InternalServerError);

            await Should.ThrowAsync<MonoServerException>(
                () => client.Payments.InitiateOnetimePaymentAsync(new InitiateOnetimePaymentRequest { Amount = 20000, Description = "Shipping fee", Reference = "testing10039819098" }));

            http.Requests.Count.ShouldBe(1);
        }

        [Fact]
        public async Task VerifyPaymentStatusAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(VerifyJson);

            var response = await client.Payments.VerifyPaymentStatusAsync("iupr81gt9jksgn812odtcc6u");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/payments/verify/iupr81gt9jksgn812odtcc6u");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Payment retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("6836e6addc85c314cfbb400a");
            data.Meta.ShouldBeNull(); // explicit JSON null becomes a C# null
            data.Instruments.ShouldBe(new[] { "6836e6addc85c314cfbb400a" });
            data.Channel.ShouldBe("mandate");
            data.Fee.ShouldBe(5500m);
            data.FeeBearer.ShouldBe("business");
            data.Type.ShouldBe("variable-debit");
            data.Status.ShouldBe("successful");
            data.Amount.ShouldBe(20000m);
            data.Currency.ShouldBe("NGN");
            data.Description.ShouldBe("Ticket");
            data.Reference.ShouldBe("iupr81gt9jksgn812odtcc6u");
            data.LiveMode.ShouldBe(true);
            var account = data.Account.ShouldNotBeNull();
            account.Name.ShouldBe("Samuel Olamide");
            account.AccountNumber.ShouldBe("012345678");
            account.Currency.ShouldBe("NGN");
            account.Type.ShouldBe("mandate_account");
            var institution = account.Institution.ShouldNotBeNull();
            institution.Name.ShouldBe("ALAT by WEMA");
            institution.BankCode.ShouldBe("035");
            institution.Type.ShouldBe("PERSONAL_BANKING");
            institution.AdditionalProperties.ShouldBeEmpty();
            account.AdditionalProperties.ShouldBeEmpty();
            var customer = data.Customer.ShouldNotBeNull();
            customer.Type.ShouldBe(JTokenType.String);
            customer.Value<string>().ShouldBe("6836e648bcb53ec765cc2c51");
            data.Refunded.ShouldBe(false);
            data.CreatedAt.ShouldBe("2025-05-31T11:43:00.061Z");
            data.UpdatedAt.ShouldBe("2025-05-31T11:43:02.301Z");
            data.DeviceFingerprint.ShouldBeNull(); // explicit JSON null becomes a C# null
            data.IpAddress.ShouldBeNull(); // explicit JSON null becomes a C# null
            data.FlagRuleNames.ShouldNotBeNull().ShouldBeEmpty();
            data.FlagReasons.ShouldNotBeNull().ShouldBeEmpty();
            data.HeldSettlement.ShouldBe(false);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task VerifyPaymentStatusAsync_maps_the_sandbox_reply_with_null_account_and_customer()
        {
            // Shaped like a reply recorded from Mono's sandbox (values are synthetic).
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Payment retrieved successfully",
                    "timestamp": "2026-01-02T03:04:05.006Z",
                    "data": {
                        "id": "txreq_test0000001",
                        "channel": "account",
                        "fee": 0,
                        "type": "onetime-debit",
                        "status": "pending",
                        "amount": 150000,
                        "currency": "NGN",
                        "description": "Test order",
                        "reference": "TESTREF0001",
                        "live_mode": false,
                        "account": null,
                        "customer": null,
                        "refunded": false,
                        "device_fingerprint": null,
                        "ip_address": null,
                        "flag_rule_names": [],
                        "flag_reasons": [],
                        "meta": null,
                        "held_settlement": false,
                        "created_at": "2026-01-02T03:04:05.000Z",
                        "updated_at": "2026-01-02T03:04:05.000Z"
                    }
                }
                """);

            var response = await client.Payments.VerifyPaymentStatusAsync("TESTREF0001");

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("txreq_test0000001");
            data.Channel.ShouldBe("account");
            data.Fee.ShouldBe(0m);
            data.Status.ShouldBe("pending");
            data.Amount.ShouldBe(150000m);
            data.LiveMode.ShouldBe(false);
            data.Account.ShouldBeNull();
            data.Customer.ShouldBeNull(); // explicit JSON null becomes a C# null
            data.HeldSettlement.ShouldBe(false);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task VerifyPaymentStatusAsync_maps_fee_bearer_and_a_customer_object()
        {
            // The payments list returns "customer" as an object; Verify tolerates that shape too (values are synthetic).
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Payment retrieved successfully",
                    "data": {
                        "id": "pay_test0000002",
                        "fee": 500,
                        "fee_bearer": "customer",
                        "live_mode": true,
                        "customer": {
                            "id": "cus_test0000002",
                            "name": "Test Customer",
                            "created_at": "2026-01-01T00:00:00.000Z",
                            "updated_at": "2026-01-01T00:00:00.000Z"
                        }
                    }
                }
                """);

            var response = await client.Payments.VerifyPaymentStatusAsync("TESTREF0002");

            var data = response.Data.ShouldNotBeNull();
            data.FeeBearer.ShouldBe("customer");
            data.LiveMode.ShouldBe(true);
            var customer = data.Customer.ShouldBeOfType<JObject>();
            ((string?)customer["id"]).ShouldBe("cus_test0000002");
            ((string?)customer["name"]).ShouldBe("Test Customer");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Lookups_send_the_python_golden_requests()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(VerifyJson);
            http.EnqueueJson(VerifyJson);
            http.EnqueueJson(FetchAllJson);

            await client.Payments.VerifyPaymentStatusAsync("ref03098");
            await client.Payments.VerifyPaymentStatusAsync("a/b c?d");
            await client.Payments.FetchAllPaymentsAsync(new FetchAllPaymentsQuery
            {
                Limit = 100,
                Page = 1,
                Start = "01-01-2022",
                End = "10-01-2022",
                Status = "successful",
                Account = "acc_1",
                Customer = "cus_1",
            });

            http.Requests.Count.ShouldBe(3);
            foreach (var request in http.Requests)
            {
                request.Method.ShouldBe(HttpMethod.Get);
                request.Body.ShouldBeNull();
            }

            http.Requests[0].PathAndQuery.ShouldBe("/v2/payments/verify/ref03098");
            http.Requests[1].PathAndQuery.ShouldBe("/v2/payments/verify/a%2Fb%20c%3Fd");
            http.Requests[2].PathAndQuery.ShouldBe(
                "/v2/payments/transactions?limit=100&page=1&start=01-01-2022&end=10-01-2022&status=successful&account=acc_1&customer=cus_1");
        }

        [Fact]
        public async Task VerifyPaymentStatusAsync_escapes_the_reference()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(VerifyJson);

            await client.Payments.VerifyPaymentStatusAsync("ref/1 2");

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/payments/verify/ref%2F1%202");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task VerifyPaymentStatusAsync_rejects_a_missing_reference(string? reference)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Payments.VerifyPaymentStatusAsync(reference!));

            ex.ParamName.ShouldBe("reference");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task VerifyPaymentStatusAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Invalid reference, payment not found",
                    "timestamp": "2024-04-27T22:02:36.893Z",
                    "data": null
                }
                """,
                HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Payments.VerifyPaymentStatusAsync("missing"));

            ex.ApiMessage.ShouldBe("Invalid reference, payment not found");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task FetchAllPaymentsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FetchAllJson);

            var response = await client.Payments.FetchAllPaymentsAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/payments/transactions");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            var payments = data.Payments.ShouldNotBeNull();
            payments.Count.ShouldBe(2);
            var payment = payments[0];
            payment.Id.ShouldBe("683aeb444db1ba1bf92ad6df");
            payment.Instruments.ShouldBe(new[] { "6836e6addc85c314cfbb400a" });
            payment.Channel.ShouldBe("mandate");
            payment.Fee.ShouldBe(5500m);
            payment.FeeBearer.ShouldBe("business");
            payment.Type.ShouldBe("variable-debit");
            payment.Status.ShouldBe("successful");
            payment.Amount.ShouldBe(20000m);
            payment.Currency.ShouldBe("NGN");
            payment.Description.ShouldBe("Books and Sports Limited");
            payment.Reference.ShouldBe("iupr81gt9jksgn812odtcc6e");
            var account = payment.Account.ShouldNotBeNull();
            account.Id.ShouldBe("6836e75cc511bb53165c3f42");
            account.Name.ShouldBe("SAMUEL OLAMIDE");
            account.AccountNumber.ShouldBe("0123456789");
            account.Currency.ShouldBe("NGN");
            var institution = account.Institution.ShouldNotBeNull();
            institution.Id.ShouldBe("5f5b530a67ffc15e5911e0d2");
            institution.Name.ShouldBe("ALAT by WEMA");
            institution.Type.ShouldBe("PERSONAL_BANKING");
            institution.AdditionalProperties.ShouldBeEmpty();
            account.CreatedAt.ShouldBe("2025-05-28T10:37:16.407Z");
            account.UpdatedAt.ShouldBe("2025-05-31T11:43:00.354Z");
            account.AdditionalProperties.ShouldBeEmpty();
            var customer = payment.Customer.ShouldNotBeNull();
            customer.Id.ShouldBe("6836e648bcb53ec765cc2c50");
            customer.Name.ShouldBe("IB");
            customer.CreatedAt.ShouldBe("2025-05-28T10:32:40.448Z");
            customer.UpdatedAt.ShouldBe("2025-05-28T10:32:40.448Z");
            customer.AdditionalProperties.ShouldBeEmpty();
            payment.Refunded.ShouldBe(false);
            payment.FlagRuleNames.ShouldNotBeNull().ShouldBeEmpty();
            payment.FlagReasons.ShouldNotBeNull().ShouldBeEmpty();
            payment.CreatedAt.ShouldBe("2025-05-31T11:43:00.061Z");
            payment.UpdatedAt.ShouldBe("2025-05-31T11:43:02.301Z");
            payment.AdditionalProperties.ShouldBeEmpty();
            payments[1].Id.ShouldBe("6839afa3cd2e24e71c0eca6b");
            payments[1].Status.ShouldBe("failed");
            payments[1].Description.ShouldBe("FBNQuest Asset Management");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();

            // Paging is nested as meta.paging on this endpoint.
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(3);
            pagination.Pages.ShouldBe(1);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBeNull();
            pagination.Json.ShouldBe(response.Json.ShouldNotBeNull()["meta"]!["paging"]);
        }

        [Fact]
        public async Task FetchAllPaymentsAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FetchAllJson);

            await client.Payments.FetchAllPaymentsAsync(new FetchAllPaymentsQuery
            {
                Limit = 100,
                Page = 1,
                Start = "01-01-2022",
                End = "10-01-2022",
                Status = "successful",
                Account = "6836e75cc511bb53165c3f42",
                Customer = "6836e648bcb53ec765cc2c50",
            });

            http.SingleRequest.PathAndQuery.ShouldBe(
                "/v2/payments/transactions?limit=100&page=1&start=01-01-2022&end=10-01-2022&status=successful"
                + "&account=6836e75cc511bb53165c3f42&customer=6836e648bcb53ec765cc2c50");
        }
    }
}
