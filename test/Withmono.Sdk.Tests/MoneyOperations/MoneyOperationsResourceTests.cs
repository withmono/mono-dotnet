using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.MoneyOperations;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.MoneyOperations
{
    public class MoneyOperationsResourceTests
    {
        // Example response from https://docs.mono.co/api/money-operations/create-a-subaccount
        private const string CreateSubaccountJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "data": {
                "id": "6126aef671612f6126aef671612f",
                "name": "Sub Account Name",
                "account_number": "1234567890",
                "nip_code": "000000",
                "bank_code": "058"
              }
            }
            """;

        // Example response from https://docs.mono.co/api/money-operations/fetch-subaccounts
        private const string SubaccountsJson = """
            {
                "status": "successful",
                "message": "Subaccounts retrieved successfully",
                "timestamp": "2024-11-29T16:45:00.581Z",
                "data": [
                    {
                        "id": "6749cccf1ee148a8af436c59",
                        "account_number": "01234567893",
                        "status": "active",
                        "name": "Samuel Olamide",
                        "category": "sub_account",
                        "bank_name": "Kuda Microfinance Bank",
                        "bank_code": "672",
                        "nibss_code": "090267",
                        "created_at": "2024-11-29T14:16:47.958Z",
                        "updated_at": "2024-11-29T14:16:47.958Z"
                    },
                    {
                        "id": "6749cc951ee148a8af436c13",
                        "account_number": "01234567891",
                        "status": "active",
                        "name": "Samuel Olamide 2",
                        "category": "sub_account",
                        "bank_name": "ZENITH INTERNATIONAL BANK PLC",
                        "bank_code": "057",
                        "nibss_code": "000015",
                        "created_at": "2024-11-29T14:15:49.204Z",
                        "updated_at": "2024-11-29T14:15:49.204Z"
                    },
                    {
                        "id": "673e258cbfc6fc07bf0f34b3",
                        "account_number": "01234567890",
                        "status": "active",
                        "name": "Samuel Olamide 3",
                        "category": "sub_account",
                        "bank_name": "ACCESS BANK PLC",
                        "bank_code": "044",
                        "nibss_code": "000014",
                        "created_at": "2024-11-20T18:08:12.723Z",
                        "updated_at": "2024-11-20T18:08:12.723Z"
                    }
                ],
                "meta": {
                    "paging": {
                        "total": 7,
                        "pages": 1,
                        "previous": null,
                        "next": null
                    }
                }
            }
            """;

        // Example response from https://docs.mono.co/api/money-operations/payout
        // (the docs' trailing comma after the last payout removed so that it is valid JSON).
        private const string PayoutsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "data": {
                    "payouts": [
                        {
                            "id": "63f2a17899ea4c2f",
                            "status": "settled",
                            "amount": 237116135,
                            "fee": 1890855.5339999998,
                            "currency": "ngn",
                            "date": "2023-02-19T23:00:00.000Z",
                            "bank": "613129d96d02ca",
                            "message": "Successfully settled.",
                            "settled_amount": 235225279.466,
                            "settled_account": {
                                "beneficiary_bank": "Piggyvest",
                                "beneficiary_account_name": "FLUTTERWAVE TECH. SOLUTIONS",
                                "beneficiary_account_number": "9876512345"
                            }
                        },
                        {
                            "id": "63f158d90faf59",
                            "status": "settled",
                            "amount": 924792473,
                            "fee": 4089128.2103999997,
                            "currency": "ngn",
                            "date": "2023-02-18T23:00:00.000Z",
                            "bank": "613120696d02ca",
                            "processor": "providus",
                            "response": "{\"transactionReference\":\"po_ksdWrqqyYieNEr\",\"responseMessage\":\"Approved or completed successfully\",\"responseCode\":\"00\"}",
                            "message": "Successfully settled."
                        },
                        {
                            "id": "63f007d90d7302",
                            "status": "settled",
                            "amount": 387625764,
                            "fee": 3021235.2839999995,
                            "currency": "ngn",
                            "date": "2023-02-17T23:00:00.000Z",
                            "bank": "613120636d02ca",
                            "processor": "providus",
                            "response": "{\"transactionReference\":\"po_O0Mz95uB8AGBBCAK\",\"responseMessage\":\"Approved or completed successfully\",\"responseCode\":\"00\"}",
                            "message": "Successfully settled."
                        }
                    ]
                },
                "meta": {
                    "paging": {
                        "total": 153,
                        "pages": 31,
                        "previous": null,
                        "next": "http://withmono.com/payouts?status=settled&page=2"
                    }
                }
            }
            """;

        // Example response from https://docs.mono.co/api/money-operations/payout-transactions
        private const string PayoutTransactionsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "data": {
                    "payments": [
                        {
                            "id": "63f4e4749a61db",
                            "type": "onetime-debit",
                            "status": "successful",
                            "amount": 9015000,
                            "description": "Asset Management",
                            "currency": "NGN",
                            "account": {
                                "id": "63f4e49a61d5",
                                "institution": {
                                    "id": "5f2d088287702",
                                    "name": "GTBank",
                                    "type": "PERSONAL_BANKING"
                                },
                                "name": "SAMUEL OLAMIDE NOMO",
                                "account_number": "00360012345",
                                "currency": "NGN",
                                "created_at": "2023-02-21T15:36:27.191Z",
                                "updated_at": "2023-02-21T15:36:27.220Z"
                            },
                            "customer": null,
                            "reference": "ZXZU964368214",
                            "created_at": "2023-02-21T15:36:27.582Z",
                            "updated_at": "2023-02-21T15:36:56.449Z",
                            "fee": 75726
                        }
                    ]
                },
                "meta": {
                    "paging": {
                        "total": 1,
                        "pages": 1,
                        "previous": null,
                        "next": null
                    }
                }
            }
            """;

        // Example response from https://docs.mono.co/api/money-operations/refund
        private const string RefundJson = """
            {
                "status": "successful",
                "message": "Refunded payment successfully",
                "timestamp": "2024-04-11T17:25:52.535Z",
                "data": {
                    "id": "6615f0baaaa34e17e8d01234",
                    "reference": "demo_ref_mxy0mb1234",
                    "refunded": true,
                    "refunded_amount": 20000,
                    "beneficiary": {
                        "name": "SAMUEL OLAMIDE",
                        "bank_name": "Opay",
                        "bank_code": "100004",
                        "account_number": "90123456789"
                    }
                }
            }
            """;

        [Fact]
        public async Task CreateASubaccountAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateSubaccountJson);

            var response = await client.MoneyOperations.CreateASubaccountAsync(
                new CreateASubaccountRequest { NipCode = "000000", AccountNumber = "1234567890" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/payments/payout/sub-account");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                    "nip_code": "000000",
                    "account_number": "1234567890"
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("6126aef671612f6126aef671612f");
            data.Name.ShouldBe("Sub Account Name");
            data.AccountNumber.ShouldBe("1234567890");
            data.NipCode.ShouldBe("000000");
            data.BankCode.ShouldBe("058");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("nip_code")]
        [InlineData("account_number")]
        public async Task CreateASubaccountAsync_rejects_a_missing_required_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = new CreateASubaccountRequest { NipCode = "000000", AccountNumber = "1234567890" };
            switch (field)
            {
                case "nip_code": request.NipCode = null; break;
                case "account_number": request.AccountNumber = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.MoneyOperations.CreateASubaccountAsync(request));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldBe($"{field} is required. (Parameter 'request')");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchAllSubaccountsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(SubaccountsJson);

            var response = await client.MoneyOperations.FetchAllSubaccountsAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/payments/payout/sub-accounts");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Subaccounts retrieved successfully");
            var items = response.Data.ShouldNotBeNull();
            items.Count.ShouldBe(3);
            items[0].Id.ShouldBe("6749cccf1ee148a8af436c59");
            items[0].AccountNumber.ShouldBe("01234567893");
            items[0].Status.ShouldBe("active");
            items[0].Name.ShouldBe("Samuel Olamide");
            items[0].Category.ShouldBe("sub_account");
            items[0].BankName.ShouldBe("Kuda Microfinance Bank");
            items[0].BankCode.ShouldBe("672");
            items[0].NibssCode.ShouldBe("090267");
            items[0].CreatedAt.ShouldBe("2024-11-29T14:16:47.958Z");
            items[0].UpdatedAt.ShouldBe("2024-11-29T14:16:47.958Z");
            items[0].AdditionalProperties.ShouldBeEmpty();
            items[1].BankCode.ShouldBe("057");
            items[2].Id.ShouldBe("673e258cbfc6fc07bf0f34b3");
            items[2].NibssCode.ShouldBe("000014");
            response.DeserializationWarnings.ShouldBeEmpty();
            var pagination = response.Pagination.ShouldNotBeNull(); // read from meta.paging
            pagination.Total.ShouldBe(7);
            pagination.Pages.ShouldBe(1);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBeNull();
        }

        [Fact]
        public async Task PayoutsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(PayoutsJson);

            var response = await client.MoneyOperations.PayoutsAsync(new PayoutsQuery { Status = "settled" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/payments/payouts?status=settled");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            var payouts = data.Payouts.ShouldNotBeNull();
            payouts.Count.ShouldBe(3);
            var first = payouts[0];
            first.Id.ShouldBe("63f2a17899ea4c2f");
            first.Status.ShouldBe("settled");
            first.Amount.ShouldBe(237116135m);
            first.Fee.ShouldBe(1890855.5339999998m);
            first.Currency.ShouldBe("ngn");
            first.Date.ShouldBe("2023-02-19T23:00:00.000Z");
            first.Bank.ShouldBe("613129d96d02ca");
            first.Message.ShouldBe("Successfully settled.");
            first.SettledAmount.ShouldBe(235225279.466m);
            var settled = first.SettledAccount.ShouldNotBeNull();
            settled.BeneficiaryBank.ShouldBe("Piggyvest");
            settled.BeneficiaryAccountName.ShouldBe("FLUTTERWAVE TECH. SOLUTIONS");
            settled.BeneficiaryAccountNumber.ShouldBe("9876512345");
            settled.AdditionalProperties.ShouldBeEmpty();
            first.Processor.ShouldBeNull();
            first.Response.ShouldBeNull();
            first.AdditionalProperties.ShouldBeEmpty();
            var second = payouts[1];
            second.Id.ShouldBe("63f158d90faf59");
            second.Amount.ShouldBe(924792473m);
            second.Fee.ShouldBe(4089128.2103999997m);
            second.Processor.ShouldBe("providus");
            second.Response.ShouldBe(
                """{"transactionReference":"po_ksdWrqqyYieNEr","responseMessage":"Approved or completed successfully","responseCode":"00"}""");
            second.SettledAmount.ShouldBeNull();
            second.SettledAccount.ShouldBeNull();
            second.AdditionalProperties.ShouldBeEmpty();
            payouts[2].Fee.ShouldBe(3021235.2839999995m);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
            var pagination = response.Pagination.ShouldNotBeNull(); // read from meta.paging
            pagination.Total.ShouldBe(153);
            pagination.Pages.ShouldBe(31);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("http://withmono.com/payouts?status=settled&page=2");
        }

        [Fact]
        public async Task PayoutsAsync_maps_the_fields_returned_by_the_sandbox()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                  "status": "successful",
                  "message": "Data retrieved successfully",
                  "timestamp": "2026-01-01T00:00:00.000Z",
                  "data": {
                    "payouts": [
                      {
                        "id": "po_0001",
                        "business_account": "biz_0001",
                        "type": "normal",
                        "currency": "ngn",
                        "status": "settled",
                        "date": "2026-01-01T18:00:00.981Z",
                        "amount": 120000,
                        "fee": 6021,
                        "refunded_amount": 0,
                        "settlement_amount": 113979,
                        "settled_amount": 113979,
                        "batch_config": { "entries": ["po_0002"] },
                        "meta": { "attempts": 0, "ready_to_transfer": true },
                        "adjustments": []
                      },
                      {
                        "id": "po_0002",
                        "business_account": "biz_0001",
                        "type": "batch_entry",
                        "product": "directdebit",
                        "currency": "ngn",
                        "status": "settled",
                        "date": "2026-01-01T18:00:00.000Z",
                        "amount": 100000,
                        "fee": 5913,
                        "refunded_amount": 0,
                        "settlement_amount": 94087,
                        "settled_amount": 0,
                        "batch_config": { "entries": [], "batch_payout_id": "po_0001" },
                        "meta": { "custom": false, "attempts": 0, "ready_to_transfer": false, "fee_source": "payout_amount" },
                        "adjustments": []
                      }
                    ]
                  }
                }
                """);

            var response = await client.MoneyOperations.PayoutsAsync(new PayoutsQuery { Status = "settled" });

            var payouts = response.Data.ShouldNotBeNull().Payouts.ShouldNotBeNull();
            payouts.Count.ShouldBe(2);

            var batch = payouts[0];
            batch.BusinessAccount.ShouldBe("biz_0001");
            batch.Type.ShouldBe("normal");
            batch.Product.ShouldBeNull();
            batch.Amount.ShouldBe(120000m);
            batch.Fee.ShouldBe(6021m);
            batch.RefundedAmount.ShouldBe(0m);
            batch.SettlementAmount.ShouldBe(113979m);
            batch.SettledAmount.ShouldBe(113979m);
            batch.BatchConfig.ShouldBeOfType<JObject>()["entries"]!.ToObject<string[]>().ShouldBe(new[] { "po_0002" });
            var meta = batch.Meta.ShouldBeOfType<JObject>();
            meta["attempts"]!.Value<int>().ShouldBe(0);
            meta["ready_to_transfer"]!.Value<bool>().ShouldBeTrue();
            batch.Adjustments.ShouldBeOfType<JArray>().ShouldBeEmpty();
            batch.AdditionalProperties.ShouldBeEmpty();

            var entry = payouts[1];
            entry.Type.ShouldBe("batch_entry");
            entry.Product.ShouldBe("directdebit");
            entry.SettlementAmount.ShouldBe(94087m);
            entry.SettledAmount.ShouldBe(0m);
            entry.BatchConfig.ShouldBeOfType<JObject>()["batch_payout_id"]!.Value<string>().ShouldBe("po_0001");
            entry.Meta.ShouldBeOfType<JObject>()["fee_source"]!.Value<string>().ShouldBe("payout_amount");
            entry.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task PayoutsAsync_requires_status()
        {
            var (client, http) = MonoTestClient.Create();

            var noQuery = await Should.ThrowAsync<ArgumentException>(() => client.MoneyOperations.PayoutsAsync());
            noQuery.ParamName.ShouldBe("query");
            noQuery.Message.ShouldBe("status is required. (Parameter 'query')");

            var noStatus = await Should.ThrowAsync<ArgumentException>(() => client.MoneyOperations.PayoutsAsync(new PayoutsQuery()));
            noStatus.ParamName.ShouldBe("query");
            noStatus.Message.ShouldBe("status is required. (Parameter 'query')");

            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task PayoutsAsync_appends_an_extra_query_parameter_from_the_options()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(PayoutsJson);
            var options = new RequestOptions();
            options.QueryParameters["page"] = "2";

            await client.MoneyOperations.PayoutsAsync(new PayoutsQuery { Status = "settled" }, options);

            http.SingleRequest.Method.ShouldBe(HttpMethod.Get);
            http.SingleRequest.PathAndQuery.ShouldBe("/v2/payments/payouts?status=settled&page=2");
            http.SingleRequest.Body.ShouldBeNull();
        }

        [Fact]
        public async Task PayoutTransactionsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(PayoutTransactionsJson);

            var response = await client.MoneyOperations.PayoutTransactionsAsync(
                "63f2a17899ea4c2f", new PayoutTransactionsQuery { Account = "63f4e49a61d5" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/payments/payout/63f2a17899ea4c2f/transactions?account=63f4e49a61d5");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            var payment = data.Payments.ShouldNotBeNull().ShouldHaveSingleItem();
            payment.Id.ShouldBe("63f4e4749a61db");
            payment.Type.ShouldBe("onetime-debit");
            payment.Status.ShouldBe("successful");
            payment.Amount.ShouldBe(9015000m);
            payment.Description.ShouldBe("Asset Management");
            payment.Currency.ShouldBe("NGN");
            var account = payment.Account.ShouldNotBeNull();
            account.Id.ShouldBe("63f4e49a61d5");
            var institution = account.Institution.ShouldNotBeNull();
            institution.Id.ShouldBe("5f2d088287702");
            institution.Name.ShouldBe("GTBank");
            institution.Type.ShouldBe("PERSONAL_BANKING");
            institution.AdditionalProperties.ShouldBeEmpty();
            account.Name.ShouldBe("SAMUEL OLAMIDE NOMO");
            account.AccountNumber.ShouldBe("00360012345");
            account.Currency.ShouldBe("NGN");
            account.CreatedAt.ShouldBe("2023-02-21T15:36:27.191Z");
            account.UpdatedAt.ShouldBe("2023-02-21T15:36:27.220Z");
            account.AdditionalProperties.ShouldBeEmpty();
            payment.Customer.ShouldBeNull(); // explicit JSON null becomes a C# null
            payment.Reference.ShouldBe("ZXZU964368214");
            payment.CreatedAt.ShouldBe("2023-02-21T15:36:27.582Z");
            payment.UpdatedAt.ShouldBe("2023-02-21T15:36:56.449Z");
            payment.Fee.ShouldBe(75726m);
            payment.AdditionalProperties.ShouldBeEmpty();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
            var pagination = response.Pagination.ShouldNotBeNull(); // read from meta.paging
            pagination.Total.ShouldBe(1);
            pagination.Pages.ShouldBe(1);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBeNull();
        }

        [Fact]
        public async Task PayoutTransactionsAsync_escapes_the_payout_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(PayoutTransactionsJson);

            await client.MoneyOperations.PayoutTransactionsAsync("a/b c", new PayoutTransactionsQuery { Account = "acc" });

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/payments/payout/a%2Fb%20c/transactions?account=acc");
        }

        [Fact]
        public async Task PayoutTransactionsAsync_requires_account()
        {
            var (client, http) = MonoTestClient.Create();

            var noQuery = await Should.ThrowAsync<ArgumentException>(
                () => client.MoneyOperations.PayoutTransactionsAsync("payout_1"));
            noQuery.ParamName.ShouldBe("query");
            noQuery.Message.ShouldBe("account is required. (Parameter 'query')");

            var noAccount = await Should.ThrowAsync<ArgumentException>(
                () => client.MoneyOperations.PayoutTransactionsAsync("payout_1", new PayoutTransactionsQuery()));
            noAccount.ParamName.ShouldBe("query");
            noAccount.Message.ShouldBe("account is required. (Parameter 'query')");

            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task PayoutTransactionsAsync_rejects_a_missing_payout_id(string? payout)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.MoneyOperations.PayoutTransactionsAsync(payout!));

            ex.ParamName.ShouldBe("payout");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task RefundAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RefundJson);

            var response = await client.MoneyOperations.RefundAsync(
                new RefundRequest { Reference = "ref-123-456", Source = "wallet" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/payments/refund");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                    "reference": "ref-123-456",
                    "source": "wallet"
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Refunded payment successfully");
            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 4, 11, 17, 25, 52, 535, TimeSpan.Zero));
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("6615f0baaaa34e17e8d01234");
            data.Reference.ShouldBe("demo_ref_mxy0mb1234");
            data.Refunded.ShouldBe(true);
            data.RefundedAmount.ShouldBe(20000m);
            var beneficiary = data.Beneficiary.ShouldNotBeNull();
            beneficiary.Name.ShouldBe("SAMUEL OLAMIDE");
            beneficiary.BankName.ShouldBe("Opay");
            beneficiary.BankCode.ShouldBe("100004");
            beneficiary.AccountNumber.ShouldBe("90123456789");
            beneficiary.AdditionalProperties.ShouldBeEmpty();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task RefundAsync_omits_the_source_when_it_is_not_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RefundJson);

            await client.MoneyOperations.RefundAsync(new RefundRequest { Reference = "ref-123-456" });

            http.SingleRequest.ShouldHaveJsonBody("""{"reference":"ref-123-456"}""");
        }

        [Fact]
        public async Task RefundAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "payment has already been refunded.",
                    "timestamp": "2024-04-11T17:34:50.214Z",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.MoneyOperations.RefundAsync(new RefundRequest { Reference = "ref-123-456" }));

            ex.ApiMessage.ShouldBe("payment has already been refunded.");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task RefundAsync_is_sent_once_when_mono_fails()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Internal error","data":null}""", HttpStatusCode.InternalServerError);

            await Should.ThrowAsync<MonoServerException>(
                () => client.MoneyOperations.RefundAsync(new RefundRequest { Reference = "ref-123-456" }));

            http.Requests.Count.ShouldBe(1);
        }

        [Fact]
        public async Task RefundAsync_rejects_a_missing_required_field()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.MoneyOperations.RefundAsync(new RefundRequest { Source = "wallet" }));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldBe("reference is required. (Parameter 'request')");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task Methods_with_a_body_reject_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            (await Should.ThrowAsync<ArgumentNullException>(() => client.MoneyOperations.CreateASubaccountAsync(null!)))
                .ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => client.MoneyOperations.RefundAsync(null!)))
                .ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }
    }
}
