using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.DirectDebit;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.DirectDebit
{
    public class DirectDebitResourceTests
    {
        private static readonly HttpMethod Patch = new("PATCH");

        // ------------------------------------------------------------------ Balance Inquiry

        // "200 - Without Balance" from https://docs.mono.co/api/direct-debit/account/balance-inquiry
        private const string BalanceInquirySufficientJson = """
            {
                "status": "successful",
                "message": "Sufficient balance available",
                "data": {
                    "id": "mmc_6836182ac511bb531611daf9",
                    "has_sufficient_balance": true,
                    "account_details": {
                        "bank_code": "035",
                        "account_name": "SAMUEL OLAMIDE",
                        "account_number": "0811111111",
                        "bank_name": "Access Bank"
                    }
                }
            }
            """;

        // "200 - With Balance" from the same page
        private const string BalanceInquiryBalanceJson = """
            {
                "status": "successful",
                "message": "Balance retrieved successfully",
                "data": {
                    "id": "mmc_6836182ac511bb531611daf9",
                    "account_balance": 6746611,
                    "account_details": {
                        "bank_code": "035",
                        "account_name": "SAMUEL OLAMIDE",
                        "account_number": "0811111111",
                        "bank_name": "Access Bank"
                    }
                }
            }
            """;

        [Fact]
        public async Task BalanceInquiryAsync_without_an_amount_returns_the_balance()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BalanceInquiryBalanceJson);

            var response = await client.DirectDebit.BalanceInquiryAsync("mmc_6836182ac511bb531611daf9");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_6836182ac511bb531611daf9/balance-inquiry");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Balance retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("mmc_6836182ac511bb531611daf9");
            data.AccountBalance.ShouldBe(6746611m);
            data.HasSufficientBalance.ShouldBeNull();
            var account = data.AccountDetails.ShouldNotBeNull();
            account.BankCode.ShouldBe("035");
            account.AccountName.ShouldBe("SAMUEL OLAMIDE");
            account.AccountNumber.ShouldBe("0811111111");
            account.BankName.ShouldBe("Access Bank");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task BalanceInquiryAsync_with_an_amount_checks_for_sufficient_funds()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BalanceInquirySufficientJson);

            var response = await client.DirectDebit.BalanceInquiryAsync(
                "mmc_6836182ac511bb531611daf9", new BalanceInquiryQuery { Amount = 200000 });

            http.SingleRequest.Method.ShouldBe(HttpMethod.Get);
            http.SingleRequest.PathAndQuery.ShouldBe(
                "/v3/payments/mandates/mmc_6836182ac511bb531611daf9/balance-inquiry?amount=200000");

            response.Message.ShouldBe("Sufficient balance available");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("mmc_6836182ac511bb531611daf9");
            data.HasSufficientBalance.ShouldBe(true);
            data.AccountBalance.ShouldBeNull();
            data.AccountDetails.ShouldNotBeNull().BankName.ShouldBe("Access Bank");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task BalanceInquiryAsync_sends_a_whole_kobo_amount()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BalanceInquiryBalanceJson);
            http.EnqueueJson(BalanceInquirySufficientJson);

            await client.DirectDebit.BalanceInquiryAsync("mmc_682b9c5803c0b736078889a3");
            await client.DirectDebit.BalanceInquiryAsync(
                "mmc_682b9c5803c0b736078889a3", new BalanceInquiryQuery { Amount = 20000 });

            http.Requests.Count.ShouldBe(2);
            http.Requests[0].Method.ShouldBe(HttpMethod.Get);
            http.Requests[0].PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/balance-inquiry");
            http.Requests[0].Body.ShouldBeNull();
            http.Requests[1].Method.ShouldBe(HttpMethod.Get);
            http.Requests[1].PathAndQuery.ShouldBe(
                "/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/balance-inquiry?amount=20000");
            http.Requests[1].Body.ShouldBeNull();
        }

        [Fact]
        public async Task BalanceInquiryAsync_keeps_a_fractional_balance()
        {
            // The Debit an Account guide shows a balance with a fraction.
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Sufficient balance available","data":{"id":"mmc_1","account_balance":506000551.04}}""");

            var response = await client.DirectDebit.BalanceInquiryAsync("mmc_1");

            response.Data.ShouldNotBeNull().AccountBalance.ShouldBe(506000551.04m);
        }

        // ------------------------------------------------------------------ Debit Account

        // "200" from https://docs.mono.co/api/direct-debit/account/debit-account
        private const string DebitAccountJson = """
            {
                "status": "successful",
                "message": "Account debited successfully.",
                "response_code": "00",
                "data": {
                    "success": true,
                    "status": "successful",
                    "event": "successful",
                    "amount": 20000,
                    "mandate": "mmc_6836182ac511bb531611daf9",
                    "reference_number": "btD03191D118",
                    "date": "2025-05-29T22:16:25.547Z",
                    "live_mode": true,
                    "fee": 5500,
                    "fee_bearer": "business",
                    "narration": "Subscription",
                    "session_id": "999999250919103136775149584552",
                    "account_details": {
                        "bank_code": "035",
                        "account_name": "Samuel Olamide",
                        "account_number": "012345679",
                        "bank_name": "Wema Bank"
                    },
                    "beneficiary": {
                        "bank_code": "000",
                        "account_name": "Mono",
                        "account_number": "P000001",
                        "bank_name": "MONO SETTLEMENT WALLET"
                    },
                    "meta": {
                        "internal_note": "Payment for SAMUEL OLAMIDE"
                    }
                }
            }
            """;

        // "200 - Processing (Partial Sweep)" from the same page
        private const string DebitAccountProcessingJson = """
            {
                "status": "successful",
                "message": "Payment is currently in processing state, please wait for a final state webhook before giving value",
                "response_code": "01",
                "data": {
                    "success": false,
                    "status": "processing",
                    "event": "processing",
                    "amount": 20000,
                    "mandate": "mmc_6a9abf887c07a9da8797d8f4",
                    "reference_number": "1308nzxid5ol678",
                    "date": "2026-09-11T11:14:46.843Z",
                    "live_mode": true,
                    "fee": 0,
                    "fee_bearer": "business",
                    "narration": "Loan repayment",
                    "account_details": {
                        "bank_code": "044",
                        "account_name": "Jane Doe",
                        "account_number": "0123456789",
                        "bank_name": "Access Bank"
                    },
                    "beneficiary": {
                        "bank_code": "044",
                        "account_name": "Jane Doe",
                        "account_number": "0987654321",
                        "bank_name": "Access Bank"
                    }
                }
            }
            """;

        // "Rate limit response" from the same page
        private const string DebitAccountRateLimitJson = """
            {
                "status": "failed",
                "response_code": "429",
                "message": "You have been rate-limited for this mandate. You cannot attempt any more payments on this account until 2026-01-29",
                "timestamp": "2026-01-28T13:47:11.712Z",
                "documentation": "https://mono.co/docs/error-codes/429",
                "data": null
            }
            """;

        [Fact]
        public async Task DebitAccountAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DebitAccountJson);

            // "Direct to beneficiary" sample request from the Debit an Account guide.
            var response = await client.DirectDebit.DebitAccountAsync(
                "mmc_657880a9928a8446a5212345",
                new DebitAccountRequest
                {
                    Amount = 150000m,
                    Reference = "btD0319991D118",
                    Narration = "Netflix dec Debit",
                    FeeBearer = "customer",
                    Beneficiary = new DebitAccountBeneficiary { Nuban = "0123456789", NipCode = "000013" },
                    Meta = new Dictionary<string, object> { ["internal_note"] = "Payment for SAMUEL OLAMIDE" },
                });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_657880a9928a8446a5212345/debit");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                  "amount": 150000,
                  "reference": "btD0319991D118",
                  "narration": "Netflix dec Debit",
                  "fee_bearer": "customer",
                  "beneficiary": {
                    "nuban": "0123456789",
                    "nip_code": "000013"
                  },
                  "meta": {
                    "internal_note": "Payment for SAMUEL OLAMIDE"
                  }
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Account debited successfully.");
            response.ResponseCode.ShouldBe("00");
            var data = response.Data.ShouldNotBeNull();
            data.Success.ShouldBe(true);
            data.Status.ShouldBe("successful");
            data.Event.ShouldBe("successful");
            data.Amount.ShouldBe(20000m);
            data.Mandate.ShouldBe("mmc_6836182ac511bb531611daf9");
            data.ReferenceNumber.ShouldBe("btD03191D118");
            data.Date.ShouldBe(new DateTimeOffset(2025, 5, 29, 22, 16, 25, 547, TimeSpan.Zero));
            data.LiveMode.ShouldBe(true);
            data.Fee.ShouldBe(5500m);
            data.FeeBearer.ShouldBe("business");
            data.Narration.ShouldBe("Subscription");
            data.SessionId.ShouldBe("999999250919103136775149584552");
            var account = data.AccountDetails.ShouldNotBeNull();
            account.BankCode.ShouldBe("035");
            account.AccountName.ShouldBe("Samuel Olamide");
            account.AccountNumber.ShouldBe("012345679");
            account.BankName.ShouldBe("Wema Bank");
            var beneficiary = data.Beneficiary.ShouldNotBeNull();
            beneficiary.BankCode.ShouldBe("000");
            beneficiary.AccountName.ShouldBe("Mono");
            beneficiary.AccountNumber.ShouldBe("P000001");
            beneficiary.BankName.ShouldBe("MONO SETTLEMENT WALLET");
            data.Meta.ShouldNotBeNull()["internal_note"]!.Value<string>().ShouldBe("Payment for SAMUEL OLAMIDE");
            data.AdditionalProperties.ShouldBeEmpty();
            response.RawBody.ShouldBe(DebitAccountJson);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task DebitAccountAsync_sends_only_the_required_fields_when_nothing_else_is_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DebitAccountJson);

            await client.DirectDebit.DebitAccountAsync(
                "mmc_682b9c5803c0b736078889a3",
                new DebitAccountRequest { Amount = 20000m, Reference = "btD03191D118", Narration = "Subscription" });

            http.SingleRequest.Method.ShouldBe(HttpMethod.Post);
            http.SingleRequest.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/debit");
            http.SingleRequest.ShouldHaveJsonBody("""{"amount":20000,"reference":"btD03191D118","narration":"Subscription"}""");
            http.SingleRequest.Body.ShouldNotBeNull().ShouldContain("\"amount\":20000,");
        }

        [Fact]
        public async Task DebitAccountAsync_sends_a_split_configuration()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DebitAccountJson);

            await client.DirectDebit.DebitAccountAsync(
                "mmc_1",
                new DebitAccountRequest
                {
                    Amount = 20000m,
                    Reference = "ref_1",
                    Narration = "Subscription",
                    Split = new DebitAccountSplit
                    {
                        Type = "percentage",
                        FeeBearer = "sub_accounts",
                        Distribution = new List<DebitAccountSplitDistribution>
                        {
                            new() { Account = "sub_1", Value = 0.25m, Max = 5000m },
                            new() { Account = "sub_2", Value = 0.75m },
                        },
                    },
                });

            http.SingleRequest.ShouldHaveJsonBody("""
                {
                  "amount": 20000,
                  "reference": "ref_1",
                  "narration": "Subscription",
                  "split": {
                    "type": "percentage",
                    "fee_bearer": "sub_accounts",
                    "distribution": [
                      { "account": "sub_1", "value": 0.25, "max": 5000 },
                      { "account": "sub_2", "value": 0.75 }
                    ]
                  }
                }
                """);
        }

        [Fact]
        public async Task DebitAccountAsync_maps_the_partial_sweep_processing_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DebitAccountProcessingJson);

            var response = await client.DirectDebit.DebitAccountAsync(
                "mmc_6a9abf887c07a9da8797d8f4",
                new DebitAccountRequest { Amount = 20000m, Reference = "1308nzxid5ol678", Narration = "Loan repayment" });

            response.Status.ShouldBe("successful");
            response.ResponseCode.ShouldBe("01");
            var data = response.Data.ShouldNotBeNull();
            data.Success.ShouldBe(false);
            data.Status.ShouldBe("processing");
            data.Event.ShouldBe("processing");
            data.Amount.ShouldBe(20000m);
            data.Mandate.ShouldBe("mmc_6a9abf887c07a9da8797d8f4");
            data.ReferenceNumber.ShouldBe("1308nzxid5ol678");
            data.Date.ShouldBe(new DateTimeOffset(2026, 9, 11, 11, 14, 46, 843, TimeSpan.Zero));
            data.Fee.ShouldBe(0m);
            data.SessionId.ShouldBeNull();
            data.Meta.ShouldBeNull();
            data.AccountDetails.ShouldNotBeNull().AccountNumber.ShouldBe("0123456789");
            data.Beneficiary.ShouldNotBeNull().AccountNumber.ShouldBe("0987654321");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task DebitAccountAsync_surfaces_the_documented_rate_limit_and_does_not_retry()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DebitAccountRateLimitJson, (HttpStatusCode)429);

            var ex = await Should.ThrowAsync<MonoRateLimitException>(() => client.DirectDebit.DebitAccountAsync(
                "mmc_1", new DebitAccountRequest { Amount = 20000m, Reference = "ref_1", Narration = "Subscription" }));

            ex.StatusCode.ShouldBe((HttpStatusCode)429);
            ex.ApiMessage.ShouldBe(
                "You have been rate-limited for this mandate. You cannot attempt any more payments on this account until 2026-01-29");
            ex.ResponseCode.ShouldBe("429");
            ex.Status.ShouldBe("failed");
            ex.Json.ShouldNotBeNull()["documentation"]!.Value<string>().ShouldBe("https://mono.co/docs/error-codes/429");
            ex.RawBody.ShouldBe(DebitAccountRateLimitJson);
            http.Requests.Count.ShouldBe(1);
        }

        [Fact]
        public async Task DebitAccountAsync_surfaces_the_documented_400_with_its_bank_response_code()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Sorry, it’s not possible to directly initiate a debit from a mandate designated as a fixed debit type.",
                    "response_code": "51",
                    "timestamps": "2024-03-18T01:51:45.315Z",
                    "documentation": "https://mono.co/docs/error-codes/51",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.DirectDebit.DebitAccountAsync(
                "mmc_1", new DebitAccountRequest { Amount = 20000m, Reference = "ref_1", Narration = "Subscription" }));

            ex.ApiMessage.ShouldBe(
                "Sorry, it’s not possible to directly initiate a debit from a mandate designated as a fixed debit type.");
            ex.ResponseCode.ShouldBe("51");
            ex.Status.ShouldBe("failed");
            http.Requests.Count.ShouldBe(1);
        }

        [Fact]
        public async Task DebitAccountAsync_surfaces_the_documented_validation_error_without_an_envelope()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "message": "Validation error",
                    "errors": [
                        {
                            "field": "reference",
                            "message": "reference must be shorter than or equal to 24 characters"
                        }
                    ]
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.DirectDebit.DebitAccountAsync(
                "mmc_1", new DebitAccountRequest { Amount = 20000m, Reference = new string('r', 25), Narration = "Subscription" }));

            ex.ApiMessage.ShouldBe("Validation error");
            ex.Status.ShouldBeNull();
            ex.ResponseCode.ShouldBeNull();
            var error = ex.Json.ShouldNotBeNull()["errors"]![0]!;
            error["field"]!.Value<string>().ShouldBe("reference");
            error["message"]!.Value<string>().ShouldBe("reference must be shorter than or equal to 24 characters");
        }

        [Fact]
        public async Task DebitAccountAsync_does_not_retry_a_server_error()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Internal server error"}""", HttpStatusCode.InternalServerError);

            await Should.ThrowAsync<MonoServerException>(() => client.DirectDebit.DebitAccountAsync(
                "mmc_1", new DebitAccountRequest { Amount = 20000m, Reference = "ref_1", Narration = "Subscription" }));

            http.Requests.Count.ShouldBe(1);
        }

        [Theory]
        [InlineData("amount")]
        [InlineData("reference")]
        [InlineData("narration")]
        public async Task DebitAccountAsync_rejects_a_missing_required_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = new DebitAccountRequest { Amount = 20000m, Reference = "btD03191D118", Narration = "Subscription" };
            switch (field)
            {
                case "amount": request.Amount = null; break;
                case "reference": request.Reference = null; break;
                case "narration": request.Narration = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.DirectDebit.DebitAccountAsync("mmc_682b9c5803c0b736078889a3", request));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldBe($"{field} is required. (Parameter 'request')");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task DebitAccountAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.DirectDebit.DebitAccountAsync("mmc_1", null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Debits

        // "200" from https://docs.mono.co/api/direct-debit/account/fetch-all-debits
        private const string RetrieveAllDebitsJson = """
            {
              "status": "successful",
              "message": "request completed successfully",
              "data": [
                {
                  "amount": 200000,
                  "fee": 5913,
                  "fee_bearer": "business",
                  "currency": "NGN",
                  "type": "variable-debit",
                  "status": "successful",
                  "channel": "mandate",
                  "mandate": "mmc_6a563c5ccf563472d2e5965d",
                  "reference": "7l87mlxmz3dvm95899",
                  "narration": "Loan repayment",
                  "live_mode": true,
                  "app": "6577752ab09e981a19a7fb1c",
                  "refunded": false,
                  "date": "2026-09-08T11:11:16.975Z",
                  "beneficiary": {}
                },
                {
                  "amount": 20000,
                  "fee": 5913,
                  "fee_bearer": "business",
                  "currency": "NGN",
                  "type": "variable-debit",
                  "status": "successful",
                  "channel": "mandate",
                  "mandate": "mmc_6a8498c955d539abc273bb79",
                  "reference": "787m39im3dvm95899",
                  "narration": "Loan repayment",
                  "live_mode": true,
                  "app": "6577752ab09e981a19a7fb1c",
                  "refunded": false,
                  "date": "2026-09-08T10:38:57.373Z",
                  "beneficiary": {}
                },
                {
                  "amount": 50000,
                  "fee": 5913,
                  "fee_bearer": "business",
                  "currency": "NGN",
                  "type": "variable-debit",
                  "status": "successful",
                  "channel": "mandate",
                  "mandate": "mmc_6a8498379316ad2ecf2b5b85",
                  "reference": "787605129d393v695899",
                  "narration": "Loan repayment",
                  "live_mode": true,
                  "app": "6577752ab09e981a19a7fb1c",
                  "refunded": false,
                  "date": "2026-09-07T21:47:00.920Z",
                  "beneficiary": {}
                }
              ]
            }
            """;

        // "200" from https://docs.mono.co/api/direct-debit/account/retrieve-a-debit
        private const string RetrieveADebitJson = """
            {
              "status": "successful",
              "message": "request completed successfully",
              "data": {
                "amount": 20000,
                "currency": "NGN",
                "type": "variable-debit",
                "status": "successful",
                "channel": "mandate",
                "mandate": "mmc_6836182ac511bb531611daf9",
                "reference": "btD03191D118",
                "narration": "Subscription",
                "live_mode": true,
                "app": "67aa07d46d999626f9472b42",
                "refunded": false,
                "date": "2025-05-29T22:16:25.547Z",
                "beneficiary": {}
              }
            }
            """;

        // "200" from https://docs.mono.co/api/direct-debit/account/retrieve-all-debits
        // (the docs end the array with a literal "..." placeholder, removed here).
        private const string FetchAllDebitsForAMandateJson = """
            {
              "status": "successful",
              "message": "request completed successfully",
              "data": [
                {
                  "amount": 20000,
                    "currency": "NGN",
                    "type": "variable-debit",
                    "status": "successful",
                    "channel": "mandate",
                    "mandate": "mmc_6836182ac511bb531611daf9",
                    "reference": "btD03191D118",
                    "narration": "payment",
                    "live_mode": true,
                    "app": "67aa07d46d999626f9472b42",
                    "refunded": false,
                    "date": "2025-05-29T22:16:25.547Z",
                    "beneficiary": {}
                }
              ]
            }
            """;

        [Fact]
        public async Task RetrieveAllDebitsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveAllDebitsJson);

            var response = await client.DirectDebit.RetrieveAllDebitsAsync(
                new RetrieveAllDebitsQuery { Status = "failed", StartDate = "2026-06-01", EndDate = "2026-08-09" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/debits?status=failed&start_date=2026-06-01&end_date=2026-08-09");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Count.ShouldBe(3);
            var first = data[0];
            first.Amount.ShouldBe(200000m);
            first.Fee.ShouldBe(5913m);
            first.FeeBearer.ShouldBe("business");
            first.Currency.ShouldBe("NGN");
            first.Type.ShouldBe("variable-debit");
            first.Status.ShouldBe("successful");
            first.Channel.ShouldBe("mandate");
            first.Mandate.ShouldBe("mmc_6a563c5ccf563472d2e5965d");
            first.Reference.ShouldBe("7l87mlxmz3dvm95899");
            first.Narration.ShouldBe("Loan repayment");
            first.LiveMode.ShouldBe(true);
            first.App.ShouldBe("6577752ab09e981a19a7fb1c");
            first.Refunded.ShouldBe(false);
            first.Date.ShouldBe(new DateTimeOffset(2026, 9, 8, 11, 11, 16, 975, TimeSpan.Zero));
            first.Beneficiary.ShouldBeOfType<JObject>().Count.ShouldBe(0);
            first.AdditionalProperties.ShouldBeEmpty();
            data[1].Mandate.ShouldBe("mmc_6a8498c955d539abc273bb79");
            data[1].Amount.ShouldBe(20000m);
            data[2].Reference.ShouldBe("787605129d393v695899");
            data[2].Amount.ShouldBe(50000m);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task RetrieveAllDebitsAsync_sends_no_query_string_without_filters()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveAllDebitsJson);

            await client.DirectDebit.RetrieveAllDebitsAsync();

            http.SingleRequest.PathAndQuery.ShouldBe("/v3/payments/mandates/debits");
        }

        [Fact]
        public async Task RetrieveADebitAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveADebitJson);

            var response = await client.DirectDebit.RetrieveADebitAsync("mmc_6836182ac511bb531611daf9", "btD03191D118");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_6836182ac511bb531611daf9/debits/btD03191D118");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Amount.ShouldBe(20000m);
            data.Fee.ShouldBeNull();
            data.FeeBearer.ShouldBeNull();
            data.Currency.ShouldBe("NGN");
            data.Type.ShouldBe("variable-debit");
            data.Status.ShouldBe("successful");
            data.Channel.ShouldBe("mandate");
            data.Mandate.ShouldBe("mmc_6836182ac511bb531611daf9");
            data.Reference.ShouldBe("btD03191D118");
            data.Narration.ShouldBe("Subscription");
            data.LiveMode.ShouldBe(true);
            data.App.ShouldBe("67aa07d46d999626f9472b42");
            data.Refunded.ShouldBe(false);
            data.Date.ShouldBe(new DateTimeOffset(2025, 5, 29, 22, 16, 25, 547, TimeSpan.Zero));
            data.Beneficiary.ShouldBeOfType<JObject>().Count.ShouldBe(0);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null, "ref", "id")]
        [InlineData(" ", "ref", "id")]
        [InlineData("mmc_1", null, "reference")]
        [InlineData("mmc_1", "", "reference")]
        public async Task RetrieveADebitAsync_rejects_missing_path_arguments(string? id, string? reference, string paramName)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.DirectDebit.RetrieveADebitAsync(id!, reference!));

            ex.ParamName.ShouldBe(paramName);
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task Debit_lookups_send_the_python_golden_requests()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveADebitJson);
            http.EnqueueJson(FetchAllDebitsForAMandateJson);
            http.EnqueueJson(RetrieveADebitJson);

            await client.DirectDebit.RetrieveADebitAsync("mmc_682b9c5803c0b736078889a3", "btD03191D118");
            await client.DirectDebit.FetchAllDebitsForAMandateAsync("mmc_682b9c5803c0b736078889a3");
            await client.DirectDebit.RetrieveADebitAsync("mmc_682b9c5803c0b736078889a3", "x/y?z");

            http.Requests.Count.ShouldBe(3);
            foreach (var request in http.Requests)
            {
                request.Method.ShouldBe(HttpMethod.Get);
                request.Body.ShouldBeNull();
            }

            http.Requests[0].PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/debits/btD03191D118");
            http.Requests[1].PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/debits");
            http.Requests[2].PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/debits/x%2Fy%3Fz");
        }

        [Fact]
        public async Task FetchAllDebitsForAMandateAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FetchAllDebitsForAMandateJson);

            var response = await client.DirectDebit.FetchAllDebitsForAMandateAsync("mmc_6836182ac511bb531611daf9");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_6836182ac511bb531611daf9/debits");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Amount.ShouldBe(20000m);
            item.Currency.ShouldBe("NGN");
            item.Type.ShouldBe("variable-debit");
            item.Status.ShouldBe("successful");
            item.Channel.ShouldBe("mandate");
            item.Mandate.ShouldBe("mmc_6836182ac511bb531611daf9");
            item.Reference.ShouldBe("btD03191D118");
            item.Narration.ShouldBe("payment");
            item.LiveMode.ShouldBe(true);
            item.App.ShouldBe("67aa07d46d999626f9472b42");
            item.Refunded.ShouldBe(false);
            item.Date.ShouldBe(new DateTimeOffset(2025, 5, 29, 22, 16, 25, 547, TimeSpan.Zero));
            item.Beneficiary.ShouldBeOfType<JObject>().Count.ShouldBe(0);
            item.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Create a Mandate

        // "200 - E-Mandate" from https://docs.mono.co/api/direct-debit/mandate/create-a-mandate
        // (the docs omit the comma after the transfer_destinations array; added here so the example parses).
        private const string CreateAMandateEMandateJson = """
            {
              "status": "successful",
              "message": "To proceed, please authorize this mandate by transferring N50.00 to any of the listed banks below",
              "data": {
                    "meta": {},
                    "id": "mmc_682bb5be03c0b736078cd83f",
                    "status": "initiated",
                    "mandate_type": "emandate",
                    "debit_type": "variable",
                    "ready_to_debit": false,
                    "nibss_code": "RC227914/1580/0008722498",
                    "approved": false,
                    "reference": "refO2b9O9EF03944930",
                    "account_name": "SAMUEL OLAMIDE",
                    "account_number": "0123456789",
                    "bank": "Wema Bank",
                    "bank_code": "035",
                    "customer": "68274fb5565971e625b9115c",
                    "fee_bearer": "business",
                    "verification_method": "transfer_verification",
                    "description": "Test Payment",
                    "live_mode": true,
                    "start_date": "2025-05-28T00:00:00.000Z",
                    "end_date": "2026-05-29T22:59:59.999Z",
                    "date": "2025-05-19T22:50:38.529Z",
                    "initial_debit_date": "2025-05-30T00:00:00.000Z",
                    "transfer_destinations": [
                            {
                                    "bank_name": "Fidelity",
                                    "account_number": 9020025928,
                                    "icon": "https://mono-public-bucket.s3.eu-west-2.amazonaws.com/images/fidelity-bank-icon.png",
                                    "primary_color": "#081A6F"
                            },
                            {
                                "bank_name": "Paystack Titan",
                                "account_number": 9880218357,
                                "icon": "https://mono-public-bucket.s3.eu-west-2.amazonaws.com/images/paystack-icon.png",
                                "primary_color": "#09A5DB"
                            },
                            {
                                "bank_name": "Parallex Bank",
                                "account_number": 6007049662,
                                "icon": "https://mono-public-bucket.s3.eu-west-2.amazonaws.com/institution-logo/parallex-logo.png",
                                "primary_color": "#0056ba"
                            }
                    ],
                    "amount": 5000000,
                    "initial_debit_amount": 300000
              }
            }
            """;

        // "200 - Biometric Verification" from the same page
        private const string CreateAMandateBiometricJson = """
            {
                "status": "successful",
                "message": "Mandate created successfully",
                "data": {
                    "id": "mmc_691d957a87120578aeb864af",
                    "status": "initiated",
                    "mandate_type": "emandate",
                    "debit_type": "variable",
                    "ready_to_debit": false,
                    "mono_url": "https://develop.d25lmvlzvrkhwa.amplifyapp.com/RC227914%2F1580%2F0015154303",
                    "nibss_code": "RC227914/1580/0015154303",
                    "approved": false,
                    "reference": "mandatevrif7l9d4",
                    "account_name": "Samuel Olamide",
                    "account_number": "2012345678",
                    "bank": "Access Bank",
                    "bank_code": "044",
                    "customer": "691af11398baaa44e1567bde",
                    "description": "Mono Test",
                    "live_mode": true,
                    "start_date": "2025-11-27T00:00:00.000Z",
                    "end_date": "2026-12-31T22:59:59.999Z",
                    "date": "2025-11-19T10:01:30.471Z",
                    "amount": 1000000,
                    "fee_bearer": "business",
                    "verification_method": "selfie_verification"
                }
            }
            """;

        [Fact]
        public async Task CreateAMandateAsync_sends_the_variable_mandate_body_and_maps_the_e_mandate_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateAMandateEMandateJson);

            var response = await client.DirectDebit.CreateAMandateAsync(new CreateAMandateVariableRequest
            {
                Customer = "68274fb5565971e625b9115c",
                MandateType = "emandate",
                Amount = 5000000m,
                Reference = "refO2b9O9EF03944930",
                AccountNumber = "0123456789",
                BankCode = "035",
                FeeBearer = "business",
                Description = "Test Payment",
                StartDate = "28-05-2025",
                EndDate = "29-05-2026",
                VerificationMethod = "transfer_verification",
                Meta = new Dictionary<string, object>(),
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            // Shape of the docs' example request, with values in place of its type placeholders.
            request.ShouldHaveJsonBody("""
                {
                  "debit_type": "variable",
                  "customer": "68274fb5565971e625b9115c",
                  "mandate_type": "emandate",
                  "amount": 5000000,
                  "reference": "refO2b9O9EF03944930",
                  "account_number": "0123456789",
                  "bank_code": "035",
                  "fee_bearer": "business",
                  "description": "Test Payment",
                  "start_date": "28-05-2025",
                  "end_date": "29-05-2026",
                  "verification_method": "transfer_verification",
                  "meta": {}
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("To proceed, please authorize this mandate by transferring N50.00 to any of the listed banks below");
            var data = response.Data.ShouldNotBeNull();
            data.Meta.ShouldBeOfType<JObject>().Count.ShouldBe(0);
            data.Id.ShouldBe("mmc_682bb5be03c0b736078cd83f");
            data.Status.ShouldBe("initiated");
            data.MandateType.ShouldBe("emandate");
            data.DebitType.ShouldBe("variable");
            data.ReadyToDebit.ShouldBe(false);
            data.MonoUrl.ShouldBeNull();
            data.NibssCode.ShouldBe("RC227914/1580/0008722498");
            data.Approved.ShouldBe(false);
            data.Reference.ShouldBe("refO2b9O9EF03944930");
            data.AccountName.ShouldBe("SAMUEL OLAMIDE");
            data.AccountNumber.ShouldBe("0123456789");
            data.Bank.ShouldBe("Wema Bank");
            data.BankCode.ShouldBe("035");
            data.Customer.ShouldBe("68274fb5565971e625b9115c");
            data.FeeBearer.ShouldBe("business");
            data.VerificationMethod.ShouldBe("transfer_verification");
            data.Description.ShouldBe("Test Payment");
            data.LiveMode.ShouldBe(true);
            data.StartDate.ShouldBe(new DateTimeOffset(2025, 5, 28, 0, 0, 0, TimeSpan.Zero));
            data.EndDate.ShouldBe(new DateTimeOffset(2026, 5, 29, 22, 59, 59, 999, TimeSpan.Zero));
            data.Date.ShouldBe(new DateTimeOffset(2025, 5, 19, 22, 50, 38, 529, TimeSpan.Zero));
            data.InitialDebitDate.ShouldBe(new DateTimeOffset(2025, 5, 30, 0, 0, 0, TimeSpan.Zero));
            data.Amount.ShouldBe(5000000m);
            data.InitialDebitAmount.ShouldBe(300000m);
            var destinations = data.TransferDestinations.ShouldNotBeNull();
            destinations.Count.ShouldBe(3);
            destinations[0].BankName.ShouldBe("Fidelity");
            destinations[0].AccountNumber.ShouldBe("9020025928");
            destinations[0].Icon.ShouldBe("https://mono-public-bucket.s3.eu-west-2.amazonaws.com/images/fidelity-bank-icon.png");
            destinations[0].PrimaryColor.ShouldBe("#081A6F");
            destinations[1].BankName.ShouldBe("Paystack Titan");
            destinations[1].AccountNumber.ShouldBe("9880218357");
            destinations[2].BankName.ShouldBe("Parallex Bank");
            destinations[2].AccountNumber.ShouldBe("6007049662");
            destinations[2].PrimaryColor.ShouldBe("#0056ba");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateAMandateAsync_sends_the_fixed_mandate_body_and_maps_the_biometric_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateAMandateBiometricJson);

            var response = await client.DirectDebit.CreateAMandateAsync(new CreateAMandateFixedRequest
            {
                Customer = "691af11398baaa44e1567bde",
                MandateType = "emandate",
                Amount = 200000m,
                Reference = "mandatevrif7l9d4",
                FeeBearer = "customer",
                AccountNumber = "2012345678",
                BankCode = "044",
                Description = "Mono Test",
                StartDate = "2023-12-15",
                EndDate = "2024-05-25",
                Frequency = "weeks",
                Interval = "2",
                RetrialFrequency = 1,
                InitialDebitDate = "2024-01-25",
                InitialDebitAmount = 20000m,
                GracePeriod = 6,
                MinimumDue = 20000m,
                Account = "acc_1",
                Meta = new Dictionary<string, object> { ["reference"] = "internal-1" },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates");
            request.ShouldHaveJsonBody("""
                {
                  "customer": "691af11398baaa44e1567bde",
                  "mandate_type": "emandate",
                  "debit_type": "fixed",
                  "amount": 200000,
                  "reference": "mandatevrif7l9d4",
                  "fee_bearer": "customer",
                  "account_number": "2012345678",
                  "bank_code": "044",
                  "description": "Mono Test",
                  "start_date": "2023-12-15",
                  "end_date": "2024-05-25",
                  "frequency": "weeks",
                  "interval": "2",
                  "retrial_frequency": 1,
                  "initial_debit_date": "2024-01-25",
                  "initial_debit_amount": 20000,
                  "grace_period": 6,
                  "minimum_due": 20000,
                  "account": "acc_1",
                  "meta": { "reference": "internal-1" }
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Mandate created successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("mmc_691d957a87120578aeb864af");
            data.Status.ShouldBe("initiated");
            data.MandateType.ShouldBe("emandate");
            data.DebitType.ShouldBe("variable");
            data.ReadyToDebit.ShouldBe(false);
            data.MonoUrl.ShouldBe("https://develop.d25lmvlzvrkhwa.amplifyapp.com/RC227914%2F1580%2F0015154303");
            data.NibssCode.ShouldBe("RC227914/1580/0015154303");
            data.Approved.ShouldBe(false);
            data.Reference.ShouldBe("mandatevrif7l9d4");
            data.AccountName.ShouldBe("Samuel Olamide");
            data.AccountNumber.ShouldBe("2012345678");
            data.Bank.ShouldBe("Access Bank");
            data.BankCode.ShouldBe("044");
            data.Customer.ShouldBe("691af11398baaa44e1567bde");
            data.Description.ShouldBe("Mono Test");
            data.LiveMode.ShouldBe(true);
            data.StartDate.ShouldBe(new DateTimeOffset(2025, 11, 27, 0, 0, 0, TimeSpan.Zero));
            data.EndDate.ShouldBe(new DateTimeOffset(2026, 12, 31, 22, 59, 59, 999, TimeSpan.Zero));
            data.Date.ShouldBe(new DateTimeOffset(2025, 11, 19, 10, 1, 30, 471, TimeSpan.Zero));
            data.Amount.ShouldBe(1000000m);
            data.FeeBearer.ShouldBe("business");
            data.VerificationMethod.ShouldBe("selfie_verification");
            data.TransferDestinations.ShouldBeNull();
            data.Meta.ShouldBeNull();
            data.InitialDebitDate.ShouldBeNull();
            data.InitialDebitAmount.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateAMandateAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "response_code": "400",
                    "message": "Customer not found. Add a customer and try again",
                    "timestamps": "2024-02-15T13:13:25.491Z",
                    "documentation": "https://mono.co/docs/error-codes/400",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.DirectDebit.CreateAMandateAsync(new CreateAMandateVariableRequest
                {
                    Customer = "missing",
                    MandateType = "emandate",
                    Amount = 200000m,
                    Reference = "ref1234567890",
                    Description = "Rent",
                    StartDate = "2023-12-15",
                    EndDate = "2024-05-25",
                    AccountNumber = "0123456789",
                    BankCode = "035",
                }));

            ex.ApiMessage.ShouldBe("Customer not found. Add a customer and try again");
            ex.ResponseCode.ShouldBe("400");
            ex.Status.ShouldBe("failed");
            http.Requests.Count.ShouldBe(1);
        }

        // Base data of the Python create_a_mandate tests.
        private static CreateAMandateFixedRequest CompleteFixedMandate() => new()
        {
            Customer = "cus_1",
            MandateType = "emandate",
            Amount = 200000m,
            Reference = "ref1234567890",
            Description = "Rent",
            StartDate = "2023-12-15",
            EndDate = "2024-05-25",
            Frequency = "monthly",
            RetrialFrequency = 3,
            GracePeriod = 5,
            MinimumDue = 10000m,
            Account = "acc_1",
        };

        private static CreateAMandateVariableRequest VariableMandateBase() => new()
        {
            Customer = "cus_1",
            MandateType = "emandate",
            Amount = 200000m,
            Reference = "ref1234567890",
            Description = "Rent",
            StartDate = "2023-12-15",
            EndDate = "2024-05-25",
        };

        private static async Task<ArgumentException> ShouldRejectBeforeSending(FakeHttpMessageHandler http, Func<Task> call)
        {
            var ex = await Should.ThrowAsync<ArgumentException>(call);
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
            return ex;
        }

        [Fact]
        public async Task CreateAMandateAsync_sends_the_python_variable_golden_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateAMandateEMandateJson);

            await client.DirectDebit.CreateAMandateAsync(new CreateAMandateVariableRequest
            {
                Customer = "68274fb5565971e625b9115c",
                MandateType = "emandate",
                Amount = 5000000m,
                Reference = "refO2b9O9EF03944930",
                AccountNumber = "0123456789",
                BankCode = "035",
                FeeBearer = "business",
                Description = "Test Payment",
                StartDate = "20-12-2025",
                EndDate = "20-12-2026",
                VerificationMethod = "selfie_verification",
                Meta = new Dictionary<string, object> { ["k"] = "v" },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates");
            request.ShouldHaveJsonBody("""
                {"customer": "68274fb5565971e625b9115c", "mandate_type": "emandate", "debit_type": "variable", "amount": 5000000, "reference": "refO2b9O9EF03944930", "account_number": "0123456789", "bank_code": "035", "fee_bearer": "business", "description": "Test Payment", "start_date": "20-12-2025", "end_date": "20-12-2026", "verification_method": "selfie_verification", "meta": {"k": "v"}}
                """);
        }

        [Fact]
        public async Task CreateAMandateAsync_sends_the_python_fixed_golden_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateAMandateEMandateJson);

            await client.DirectDebit.CreateAMandateAsync(new CreateAMandateFixedRequest
            {
                Customer = "cus_1",
                MandateType = "emandate",
                Amount = 200000m,
                Reference = "ref1234567890",
                Account = "acc_1",
                Description = "Rent",
                StartDate = "2023-12-15",
                EndDate = "2024-05-25",
                Frequency = "weeks",
                Interval = "2",
                RetrialFrequency = 3,
                InitialDebitDate = "2024-01-25",
                InitialDebitAmount = 50000m,
                GracePeriod = 5,
                MinimumDue = 10000m,
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates");
            // Python sends "interval": 2; the .NET DTO keeps Mono's documented string type.
            request.ShouldHaveJsonBody("""
                {"customer": "cus_1", "mandate_type": "emandate", "debit_type": "fixed", "amount": 200000, "reference": "ref1234567890", "account": "acc_1", "description": "Rent", "start_date": "2023-12-15", "end_date": "2024-05-25", "frequency": "weeks", "interval": "2", "retrial_frequency": 3, "initial_debit_date": "2024-01-25", "initial_debit_amount": 50000, "grace_period": 5, "minimum_due": 10000}
                """);
        }

        [Theory]
        [InlineData("customer")]
        [InlineData("mandate_type")]
        [InlineData("debit_type")]
        [InlineData("amount")]
        [InlineData("reference")]
        [InlineData("description")]
        [InlineData("start_date")]
        [InlineData("end_date")]
        public async Task CreateAMandateAsync_rejects_a_missing_required_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = VariableMandateBase();
            request.AccountNumber = "0123456789";
            request.BankCode = "035";
            switch (field)
            {
                case "customer": request.Customer = null; break;
                case "mandate_type": request.MandateType = null; break;
                case "debit_type": request.DebitType = null; break;
                case "amount": request.Amount = null; break;
                case "reference": request.Reference = null; break;
                case "description": request.Description = null; break;
                case "start_date": request.StartDate = null; break;
                case "end_date": request.EndDate = null; break;
            }

            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.CreateAMandateAsync(request));

            ex.Message.ShouldBe($"{field} is required. (Parameter 'request')");
        }

        private static void ClearFixedScheduleField(CreateAMandateFixedRequest request, string field)
        {
            switch (field)
            {
                case "frequency": request.Frequency = null; break;
                case "retrial_frequency": request.RetrialFrequency = null; break;
                case "grace_period": request.GracePeriod = null; break;
                case "minimum_due": request.MinimumDue = null; break;
                default: throw new ArgumentOutOfRangeException(nameof(field));
            }
        }

        [Theory]
        [InlineData("frequency")]
        [InlineData("retrial_frequency")]
        [InlineData("grace_period")]
        [InlineData("minimum_due")]
        public async Task CreateAMandateAsync_rejects_a_fixed_mandate_without_a_schedule_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteFixedMandate();
            ClearFixedScheduleField(request, field);

            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.CreateAMandateAsync(request));

            ex.Message.ShouldBe($"create_a_mandate is missing {field} (required when debit_type is \"fixed\") (Parameter 'request')");
        }

        [Theory]
        [InlineData("frequency", "\"monthly\"")]
        [InlineData("retrial_frequency", "3")]
        [InlineData("grace_period", "5")]
        [InlineData("minimum_due", "10000")]
        public async Task CreateAMandateAsync_accepts_a_schedule_field_in_AdditionalProperties(string field, string json)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateAMandateEMandateJson);
            var request = CompleteFixedMandate();
            ClearFixedScheduleField(request, field);
            request.AdditionalProperties[field] = JToken.Parse(json);

            await client.DirectDebit.CreateAMandateAsync(request);

            JToken.DeepEquals(http.SingleRequest.JsonBody[field], JToken.Parse(json)).ShouldBeTrue();
        }

        [Fact]
        public async Task CreateAMandateAsync_accepts_a_zero_minimum_due()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateAMandateEMandateJson);
            var request = CompleteFixedMandate();
            request.MinimumDue = 0m;

            await client.DirectDebit.CreateAMandateAsync(request);

            http.SingleRequest.JsonBody["minimum_due"]!.Type.ShouldBe(JTokenType.Integer);
            http.SingleRequest.JsonBody["minimum_due"]!.Value<int>().ShouldBe(0);
        }

        [Theory]
        [InlineData("days")]
        [InlineData("weeks")]
        [InlineData("months")]
        public async Task CreateAMandateAsync_requires_interval_for_a_custom_frequency(string frequency)
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteFixedMandate();
            request.Frequency = frequency;

            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.CreateAMandateAsync(request));
            ex.Message.ShouldBe(
                $"create_a_mandate is missing interval (required when frequency is \"{frequency}\") (Parameter 'request')");

            http.EnqueueJson(CreateAMandateEMandateJson);
            request.Interval = "2";
            await client.DirectDebit.CreateAMandateAsync(request);

            http.SingleRequest.JsonBody["interval"]!.Type.ShouldBe(JTokenType.String);
            http.SingleRequest.JsonBody["interval"]!.Value<string>().ShouldBe("2");
        }

        [Fact]
        public async Task CreateAMandateAsync_names_every_missing_field()
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteFixedMandate();
            request.Account = null;
            request.GracePeriod = null;
            request.MinimumDue = null;
            request.Frequency = "weeks";

            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.CreateAMandateAsync(request));

            ex.Message.ShouldBe(
                "create_a_mandate is missing grace_period, minimum_due (required when debit_type is \"fixed\"); "
                + "interval (required when frequency is \"weeks\"); "
                + "account_number, bank_code (required when account is not given) (Parameter 'request')");
        }

        [Fact]
        public async Task CreateAMandateAsync_fixed_needs_account_or_bank_details()
        {
            var (client, http) = MonoTestClient.Create();

            var onlyNumber = CompleteFixedMandate();
            onlyNumber.Account = null;
            onlyNumber.AccountNumber = "0123456789";
            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.CreateAMandateAsync(onlyNumber));
            ex.Message.ShouldBe("create_a_mandate is missing bank_code (required when account is not given) (Parameter 'request')");

            var onlyCode = CompleteFixedMandate();
            onlyCode.Account = null;
            onlyCode.BankCode = "035";
            ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.CreateAMandateAsync(onlyCode));
            ex.Message.ShouldBe("create_a_mandate is missing account_number (required when account is not given) (Parameter 'request')");

            var both = CompleteFixedMandate();
            both.Account = null;
            both.AccountNumber = "0123456789";
            both.BankCode = "035";
            http.EnqueueJson(CreateAMandateEMandateJson);
            await client.DirectDebit.CreateAMandateAsync(both);
            http.Requests.Count.ShouldBe(1);

            var extraAccount = CompleteFixedMandate();
            extraAccount.Account = null;
            extraAccount.AdditionalProperties["account"] = "acc_1";
            http.EnqueueJson(CreateAMandateEMandateJson);
            await client.DirectDebit.CreateAMandateAsync(extraAccount);
            http.Requests.Count.ShouldBe(2);
            http.Requests[1].JsonBody["account"]!.Value<string>().ShouldBe("acc_1");
        }

        [Fact]
        public async Task CreateAMandateAsync_variable_needs_bank_details()
        {
            var (client, http) = MonoTestClient.Create();

            var withAccount = VariableMandateBase();
            withAccount.AdditionalProperties["account"] = "acc_1";
            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.CreateAMandateAsync(withAccount));
            ex.Message.ShouldBe(
                "create_a_mandate is missing account_number, bank_code (required when debit_type is \"variable\") (Parameter 'request')");

            var onlyNumber = VariableMandateBase();
            onlyNumber.AccountNumber = "0123456789";
            ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.CreateAMandateAsync(onlyNumber));
            ex.Message.ShouldBe(
                "create_a_mandate is missing bank_code (required when debit_type is \"variable\") (Parameter 'request')");

            var extraBankDetails = VariableMandateBase();
            extraBankDetails.AdditionalProperties["account_number"] = "0123456789";
            extraBankDetails.AdditionalProperties["bank_code"] = "035";
            http.EnqueueJson(CreateAMandateEMandateJson);
            await client.DirectDebit.CreateAMandateAsync(extraBankDetails);
            http.SingleRequest.JsonBody["account_number"]!.Value<string>().ShouldBe("0123456789");
            http.SingleRequest.JsonBody["bank_code"]!.Value<string>().ShouldBe("035");
        }

        [Fact]
        public async Task CreateAMandateAsync_does_not_check_an_unknown_debit_type()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateAMandateEMandateJson);
            var request = CompleteFixedMandate();
            request.DebitType = "Fixed";
            request.Frequency = null;
            request.RetrialFrequency = null;
            request.GracePeriod = null;
            request.MinimumDue = null;
            request.Account = null;

            await client.DirectDebit.CreateAMandateAsync(request);

            http.SingleRequest.JsonBody["debit_type"]!.Value<string>().ShouldBe("Fixed");
        }

        [Fact]
        public async Task CreateAMandateAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var variable = await Should.ThrowAsync<ArgumentNullException>(
                () => client.DirectDebit.CreateAMandateAsync((CreateAMandateVariableRequest)null!));
            var fixedMandate = await Should.ThrowAsync<ArgumentNullException>(
                () => client.DirectDebit.CreateAMandateAsync((CreateAMandateFixedRequest)null!));

            variable.ParamName.ShouldBe("request");
            fixedMandate.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Get all Mandates

        // "200" from https://docs.mono.co/api/direct-debit/mandate/get-all-mandates. The docs' example is a
        // fragment (no outer braces, array ended with "..."); it is completed here so it parses.
        private const string GetAllMandatesJson = """
            {
                "status": "successful",
                "message": "request completed successfully",
                "data": [
                    {
                        "id": "mmc_682b9c5803c0b736078889a3",
                        "status": "approved",
                        "reference": "testO2b9O9E03m",
                        "amount": 80030,
                        "balance": 80030,
                        "mandate_type": "emandate",
                        "debit_type": "variable",
                        "account_name": "OKAFOR, ADAEZE CHIOMA",
                        "account_number": "2081136457",
                        "live_mode": true,
                        "approved": true,
                        "ready_to_debit": false,
                        "nibss_code": "RC227914/1580/0008721216",
                        "institution": {
                            "bank_code": "672",
                            "nip_code": "090267",
                            "name": "Kuda Bank"
                        },
                        "customer": "682b96680a74b6af4de736ee",
                        "narration": "Testing",
                        "redirect_url": "https://mono.co",
                        "fee_bearer": "business",
                        "start_date": "2025-05-21T00:00:00.000Z",
                        "end_date": "2026-08-04T22:59:59.999Z",
                        "date": "2025-05-19T21:02:16.342Z"
                    }
                ]
            }
            """;

        [Fact]
        public async Task GetAllMandatesAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetAllMandatesJson);

            var response = await client.DirectDebit.GetAllMandatesAsync(new GetAllMandatesQuery { Limit = 10, Page = 2 });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates?limit=10&page=2");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("request completed successfully");
            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Id.ShouldBe("mmc_682b9c5803c0b736078889a3");
            item.Status.ShouldBe("approved");
            item.Reference.ShouldBe("testO2b9O9E03m");
            item.Amount.ShouldBe(80030m);
            item.Balance.ShouldBe(80030m);
            item.MandateType.ShouldBe("emandate");
            item.DebitType.ShouldBe("variable");
            item.AccountName.ShouldBe("OKAFOR, ADAEZE CHIOMA");
            item.AccountNumber.ShouldBe("2081136457");
            item.LiveMode.ShouldBe(true);
            item.Approved.ShouldBe(true);
            item.ReadyToDebit.ShouldBe(false);
            item.NibssCode.ShouldBe("RC227914/1580/0008721216");
            var institution = item.Institution.ShouldNotBeNull();
            institution.BankCode.ShouldBe("672");
            institution.NipCode.ShouldBe("090267");
            institution.Name.ShouldBe("Kuda Bank");
            item.Customer.ShouldBe("682b96680a74b6af4de736ee");
            item.Narration.ShouldBe("Testing");
            item.RedirectUrl.ShouldBe("https://mono.co");
            item.FeeBearer.ShouldBe("business");
            item.StartDate.ShouldBe(new DateTimeOffset(2025, 5, 21, 0, 0, 0, TimeSpan.Zero));
            item.EndDate.ShouldBe(new DateTimeOffset(2026, 8, 4, 22, 59, 59, 999, TimeSpan.Zero));
            item.Date.ShouldBe(new DateTimeOffset(2025, 5, 19, 21, 2, 16, 342, TimeSpan.Zero));
            item.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("2026-08-01", null, "/v3/payments/mandates?limit=10&page=2&from=2026-08-01")]
        [InlineData(null, "2026-09-01", "/v3/payments/mandates?limit=10&page=2&to=2026-09-01")]
        [InlineData("2026-08-01", "2026-09-01", "/v3/payments/mandates?limit=10&page=2&from=2026-08-01&to=2026-09-01")]
        public async Task GetAllMandatesAsync_sends_the_date_filters(string? from, string? to, string expected)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetAllMandatesJson);

            await client.DirectDebit.GetAllMandatesAsync(new GetAllMandatesQuery { Limit = 10, Page = 2, From = from, To = to });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe(expected);
            request.Body.ShouldBeNull();
        }

        [Fact]
        public async Task GetAllMandatesAsync_requires_limit_and_page()
        {
            var (client, http) = MonoTestClient.Create();

            var noQuery = await Should.ThrowAsync<ArgumentException>(() => client.DirectDebit.GetAllMandatesAsync());
            noQuery.ParamName.ShouldBe("query");
            noQuery.Message.ShouldBe("limit is required. (Parameter 'query')");

            var noPage = await Should.ThrowAsync<ArgumentException>(
                () => client.DirectDebit.GetAllMandatesAsync(new GetAllMandatesQuery { Limit = 10 }));
            noPage.ParamName.ShouldBe("query");
            noPage.Message.ShouldBe("page is required. (Parameter 'query')");

            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task GetAllMandatesAsync_maps_the_fields_returned_by_the_sandbox()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                  "status": "successful",
                  "message": "request completed successfully",
                  "data": [
                    {
                      "id": "mmc_0001",
                      "status": "approved",
                      "reference": "ref_0001",
                      "amount": 5000000,
                      "balance": 5000000,
                      "mandate_type": "emandate",
                      "debit_type": "variable",
                      "account_name": "Test Account",
                      "account_number": "0000000001",
                      "live_mode": false,
                      "approved": true,
                      "ready_to_debit": true,
                      "nibss_code": "RC/0000/0000000001",
                      "institution": { "bank_code": "044", "nip_code": "000014", "name": "Test Bank" },
                      "customer": "cus_0001",
                      "narration": "Test narration",
                      "fee_bearer": "customer",
                      "start_date": "2026-01-01T00:00:00.000Z",
                      "end_date": "2026-06-30T22:59:59.999Z",
                      "date": "2025-12-31T23:50:58.141Z",
                      "verification_method": "transfer_verification",
                      "allow_partial_sweep": false
                    }
                  ]
                }
                """);

            var response = await client.DirectDebit.GetAllMandatesAsync(new GetAllMandatesQuery { Limit = 10, Page = 1 });

            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.VerificationMethod.ShouldBe("transfer_verification");
            item.AllowPartialSweep.ShouldBe(false);
            item.RedirectUrl.ShouldBeNull();
            item.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Get Banks

        // "200" from https://docs.mono.co/api/direct-debit/mandate/get-banks
        // (the docs end the array with a literal "..." placeholder, removed here).
        private const string GetBanksJson = """
            {
              "status": "successful",
              "message": "request completed successfully",
              "data": {
                "banks": [
                  {
                    "name": "NIBSS",
                    "bank_code": "999",
                    "nip_code": "999999",
                    "direct_debit": false
                  },
                  {
                    "name": "CBN",
                    "bank_code": "001",
                    "nip_code": "000028",
                    "direct_debit": false
                  },
                  {
                    "name": "ACCESS BANK PLC",
                    "bank_code": "044",
                    "nip_code": "000014",
                    "direct_debit": true
                  }
                ]
              }
            }
            """;

        [Fact]
        public async Task GetBanksAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetBanksJson);

            var response = await client.DirectDebit.GetBanksAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/banks/list");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("request completed successfully");
            var banks = response.Data.ShouldNotBeNull().Banks.ShouldNotBeNull();
            banks.Count.ShouldBe(3);
            banks[0].Name.ShouldBe("NIBSS");
            banks[0].BankCode.ShouldBe("999");
            banks[0].NipCode.ShouldBe("999999");
            banks[0].DirectDebit.ShouldBe(false);
            banks[1].Name.ShouldBe("CBN");
            banks[1].BankCode.ShouldBe("001");
            banks[1].NipCode.ShouldBe("000028");
            banks[2].Name.ShouldBe("ACCESS BANK PLC");
            banks[2].BankCode.ShouldBe("044");
            banks[2].NipCode.ShouldBe("000014");
            banks[2].DirectDebit.ShouldBe(true);
            banks[2].AdditionalProperties.ShouldBeEmpty();
            response.Data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Initiate Mandate Authorisation

        // "200 - Variable Mandate" from https://docs.mono.co/api/direct-debit/mandate/initiate-mandate-authorisation
        private const string InitiateVariableJson = """
            {
                "status": "successful",
                "message": "Payment Initiated Successfully",
                "data": {
                    "mono_url": "https://authorise.mono.co/RD3044259",
                    "mandate_id": "mmc_682b977203c0b7360787b460",
                    "type": "recurring-debit",
                    "method": "mandate",
                    "mandate_type": "emandate",
                    "amount": 9190030,
                    "description": "Repayment for samuel@neem.com",
                    "reference": "test-O2b9O9EF903-949493432",
                    "customer": "65eb623b0000900009e5c1f21cd",
                    "redirect_url": "https://mono.co",
                    "created_at": "2024-03-12T14:17:31.548Z",
                    "updated_at": "2024-03-12T14:17:31.548Z",
                    "start_date": "2024-03-19",
                    "end_date": "2024-08-04"
                }
            }
            """;

        // "200 - Fixed Mandate" from the same page (the docs' `// or "sweep"` comment is removed).
        private const string InitiateFixedJson = """
            {
                "status": "successful",
                "message": "Payment Initiated Successfully",
                "data": {
                    "mono_url": "https://authorise.mono.co/RD9152019674",
                    "mandate_id": "mmc_682b977203c0b7360787b460",
                    "type": "recurring-debit",
                    "mandate_type": "emandate",
                    "amount": 200000,
                    "description": "nomo Mandate Test",
                    "reference": "nomo-test-24-04-24-02",
                    "customer": "6629259fe903b1",
                    "redirect_url": "https://mono.co",
                    "created_at": "2024-04-24T17:44:17.833Z",
                    "updated_at": "2024-04-24T17:44:17.833Z",
                    "start_date": "2024-04-29",
                    "end_date": "2024-05-30"
                }
            }
            """;

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_sends_the_variable_mandate_body_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateVariableJson);

            var response = await client.DirectDebit.InitiateMandateAuthorisationAsync(
                new InitiateMandateAuthorisationVariableRequest
                {
                    Amount = 9190030m,
                    MandateType = "emandate",
                    AccountNumber = "12345678901",
                    BankCode = "023",
                    Description = "Repayment for samuel@neem.com",
                    Reference = "testO2b9O9EF903949493432",
                    RedirectUrl = "https://mono.co",
                    Customer = new InitiateMandateAuthorisationCustomer { Id = "65eb623b0000900009e5c1f21cd" },
                    StartDate = "2024-03-29",
                    EndDate = "2024-08-04",
                    Meta = new Dictionary<string, object>(),
                });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/payments/initiate");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            // The docs' example request, without its comments.
            request.ShouldHaveJsonBody("""
                {
                  "amount": 9190030,
                  "type": "recurring-debit",
                  "method": "mandate",
                  "mandate_type": "emandate",
                  "debit_type": "variable",
                  "account_number": "12345678901",
                  "bank_code": "023",
                  "description": "Repayment for samuel@neem.com",
                  "reference": "testO2b9O9EF903949493432",
                  "redirect_url": "https://mono.co",
                  "customer": {
                      "id": "65eb623b0000900009e5c1f21cd"
                  },
                  "start_date": "2024-03-29",
                  "end_date": "2024-08-04",
                  "meta": {}
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Payment Initiated Successfully");
            var data = response.Data.ShouldNotBeNull();
            data.MonoUrl.ShouldBe("https://authorise.mono.co/RD3044259");
            data.MandateId.ShouldBe("mmc_682b977203c0b7360787b460");
            data.Type.ShouldBe("recurring-debit");
            data.Method.ShouldBe("mandate");
            data.MandateType.ShouldBe("emandate");
            data.Amount.ShouldBe(9190030m);
            data.Description.ShouldBe("Repayment for samuel@neem.com");
            data.Reference.ShouldBe("test-O2b9O9EF903-949493432");
            data.Customer.ShouldBe("65eb623b0000900009e5c1f21cd");
            data.RedirectUrl.ShouldBe("https://mono.co");
            data.CreatedAt.ShouldBe(new DateTimeOffset(2024, 3, 12, 14, 17, 31, 548, TimeSpan.Zero));
            data.UpdatedAt.ShouldBe(new DateTimeOffset(2024, 3, 12, 14, 17, 31, 548, TimeSpan.Zero));
            data.StartDate.ShouldBe("2024-03-19");
            data.EndDate.ShouldBe("2024-08-04");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_sends_the_sweep_options_of_a_variable_mandate()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateVariableJson);

            await client.DirectDebit.InitiateMandateAuthorisationAsync(
                new InitiateMandateAuthorisationVariableRequest
                {
                    Amount = 9190030m,
                    MandateType = "sweep",
                    AllowPartialSweep = true,
                    FeeBearer = "customer",
                    MaxLinkedAccounts = 3,
                    Description = "Repayment",
                    Reference = "testO2b9O9EF903949493432",
                    Customer = new InitiateMandateAuthorisationCustomer { Id = "65eb623b0000900009e5c1f21cd" },
                    StartDate = "2024-03-29",
                    EndDate = "2024-08-04",
                });

            http.SingleRequest.ShouldHaveJsonBody("""
                {
                  "amount": 9190030,
                  "type": "recurring-debit",
                  "method": "mandate",
                  "mandate_type": "sweep",
                  "debit_type": "variable",
                  "allow_partial_sweep": true,
                  "description": "Repayment",
                  "reference": "testO2b9O9EF903949493432",
                  "customer": { "id": "65eb623b0000900009e5c1f21cd" },
                  "fee_bearer": "customer",
                  "max_linked_accounts": 3,
                  "start_date": "2024-03-29",
                  "end_date": "2024-08-04"
                }
                """);
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_sends_the_fixed_mandate_body_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateFixedJson);

            var response = await client.DirectDebit.InitiateMandateAuthorisationAsync(
                new InitiateMandateAuthorisationFixedRequest
                {
                    Customer = new InitiateMandateAuthorisationCustomer { Id = "6629259fe903b1" },
                    MandateType = "emandate",
                    Amount = 200000m,
                    Reference = "nomo-test-24-04-24-02",
                    Description = "nomo Mandate Test",
                    AccountNumber = "2034332445",
                    BankCode = "001",
                    RedirectUrl = "https://mono.co",
                    StartDate = "2024-04-29",
                    EndDate = "2024-05-30",
                    RetrialFrequency = 1,
                    Frequency = "weekly",
                    InitialDebitDate = "2024-04-30",
                    GracePeriod = 6,
                    MinimumDue = 20000m,
                    InitialDebitAmount = 30000m,
                    Meta = new Dictionary<string, object>(),
                });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/payments/initiate");
            // Sample request of the fixed mandate guide (without its comments), plus the "method" the API page requires.
            request.ShouldHaveJsonBody("""
                {
                    "type": "recurring-debit",
                    "method": "mandate",
                    "debit_type": "fixed",
                    "customer": {
                        "id": "6629259fe903b1"
                    },
                    "mandate_type": "emandate",
                    "amount": 200000,
                    "reference": "nomo-test-24-04-24-02",
                    "description": "nomo Mandate Test",
                    "account_number": "2034332445",
                    "bank_code": "001",
                    "redirect_url": "https://mono.co",
                    "start_date": "2024-04-29",
                    "end_date": "2024-05-30",
                    "retrial_frequency": 1,
                    "frequency": "weekly",
                    "initial_debit_date": "2024-04-30",
                    "grace_period": 6,
                    "minimum_due": 20000,
                    "initial_debit_amount": 30000,
                    "meta": {}
                }
                """);

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.MonoUrl.ShouldBe("https://authorise.mono.co/RD9152019674");
            data.MandateId.ShouldBe("mmc_682b977203c0b7360787b460");
            data.Type.ShouldBe("recurring-debit");
            data.Method.ShouldBeNull();
            data.MandateType.ShouldBe("emandate");
            data.Amount.ShouldBe(200000m);
            data.Description.ShouldBe("nomo Mandate Test");
            data.Reference.ShouldBe("nomo-test-24-04-24-02");
            data.Customer.ShouldBe("6629259fe903b1");
            data.RedirectUrl.ShouldBe("https://mono.co");
            data.CreatedAt.ShouldBe(new DateTimeOffset(2024, 4, 24, 17, 44, 17, 833, TimeSpan.Zero));
            data.UpdatedAt.ShouldBe(new DateTimeOffset(2024, 4, 24, 17, 44, 17, 833, TimeSpan.Zero));
            data.StartDate.ShouldBe("2024-04-29");
            data.EndDate.ShouldBe("2024-05-30");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_surfaces_the_documented_validation_error()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Validation error",
                    "data": [
                        {
                            "field": "start_date",
                            "message": "The date should be at least today or later when mandate_type is emandate."
                        },
                        {
                            "field": "reference",
                            "message": "reference must be shorter than or equal to 24 characters"
                        }
                    ]
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.DirectDebit.InitiateMandateAuthorisationAsync(
                new InitiateMandateAuthorisationVariableRequest
                {
                    Amount = 200000m,
                    Description = "Rent",
                    Reference = "testO2b9O9EF903949493432-too-long",
                    Customer = new InitiateMandateAuthorisationCustomer { Id = "cus_1" },
                    MandateType = "emandate",
                    StartDate = "2023-12-15",
                    EndDate = "2024-05-25",
                }));

            ex.ApiMessage.ShouldBe("Validation error");
            ex.Status.ShouldBe("failed");
            var errors = ex.Json.ShouldNotBeNull()["data"].ShouldBeOfType<JArray>();
            errors.Count.ShouldBe(2);
            errors[0]["field"]!.Value<string>().ShouldBe("start_date");
            errors[1]["field"]!.Value<string>().ShouldBe("reference");
            http.Requests.Count.ShouldBe(1);
        }

        // Base data of the Python initiate_mandate_authorisation tests.
        private static InitiateMandateAuthorisationFixedRequest CompleteFixedAuthorisation() => new()
        {
            Amount = 200000m,
            Description = "Rent",
            Reference = "ref1234567890",
            Customer = new InitiateMandateAuthorisationCustomer { Id = "cus_1" },
            MandateType = "emandate",
            StartDate = "2023-12-15",
            EndDate = "2024-05-25",
            Frequency = "monthly",
            RetrialFrequency = 3,
            GracePeriod = 5,
            MinimumDue = 10000m,
            InitialDebitDate = "2024-01-25",
            InitialDebitAmount = 50000m,
        };

        private static void ClearAuthorisationScheduleField(InitiateMandateAuthorisationFixedRequest request, string field)
        {
            switch (field)
            {
                case "frequency": request.Frequency = null; break;
                case "retrial_frequency": request.RetrialFrequency = null; break;
                case "initial_debit_date": request.InitialDebitDate = null; break;
                case "initial_debit_amount": request.InitialDebitAmount = null; break;
                case "grace_period": request.GracePeriod = null; break;
                case "minimum_due": request.MinimumDue = null; break;
                default: throw new ArgumentOutOfRangeException(nameof(field));
            }
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_sends_the_python_fixed_sweep_golden_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateFixedJson);
            var request = CompleteFixedAuthorisation();
            request.MandateType = "sweep";
            request.FeeBearer = "customer";
            request.MaxLinkedAccounts = 3;
            request.Frequency = "months";
            request.Interval = "2";

            await client.DirectDebit.InitiateMandateAuthorisationAsync(request);

            var sent = http.SingleRequest;
            sent.Method.ShouldBe(HttpMethod.Post);
            sent.PathAndQuery.ShouldBe("/v2/payments/initiate");
            // Python sends "retrial_frequency": "3" and "allow_partial_sweep": false; the .NET fixed DTO types
            // retrial_frequency as an integer and does not declare allow_partial_sweep.
            sent.ShouldHaveJsonBody("""
                {"amount": 200000, "type": "recurring-debit", "method": "mandate", "mandate_type": "sweep", "debit_type": "fixed", "description": "Rent", "reference": "ref1234567890", "customer": {"id": "cus_1"}, "start_date": "2023-12-15", "end_date": "2024-05-25", "fee_bearer": "customer", "max_linked_accounts": 3, "frequency": "months", "interval": "2", "retrial_frequency": 3, "initial_debit_date": "2024-01-25", "initial_debit_amount": 50000, "grace_period": 5, "minimum_due": 10000}
                """);
        }

        [Theory]
        [InlineData("amount")]
        [InlineData("description")]
        [InlineData("reference")]
        [InlineData("customer")]
        [InlineData("mandate_type")]
        [InlineData("debit_type")]
        [InlineData("start_date")]
        [InlineData("end_date")]
        public async Task InitiateMandateAuthorisationAsync_rejects_a_missing_required_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteFixedAuthorisation();
            switch (field)
            {
                case "amount": request.Amount = null; break;
                case "description": request.Description = null; break;
                case "reference": request.Reference = null; break;
                case "customer": request.Customer = null; break;
                case "mandate_type": request.MandateType = null; break;
                case "debit_type": request.DebitType = null; break;
                case "start_date": request.StartDate = null; break;
                case "end_date": request.EndDate = null; break;
            }

            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.InitiateMandateAuthorisationAsync(request));

            ex.Message.ShouldBe($"{field} is required. (Parameter 'request')");
        }

        [Theory]
        [InlineData("frequency")]
        [InlineData("retrial_frequency")]
        [InlineData("initial_debit_date")]
        [InlineData("initial_debit_amount")]
        [InlineData("grace_period")]
        [InlineData("minimum_due")]
        public async Task InitiateMandateAuthorisationAsync_rejects_a_fixed_mandate_without_a_schedule_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteFixedAuthorisation();
            ClearAuthorisationScheduleField(request, field);

            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.InitiateMandateAuthorisationAsync(request));

            ex.Message.ShouldBe(
                $"initiate_mandate_authorisation is missing {field} (required when debit_type is \"fixed\") (Parameter 'request')");
        }

        [Theory]
        [InlineData("frequency", "\"monthly\"")]
        [InlineData("retrial_frequency", "3")]
        [InlineData("initial_debit_date", "\"2024-01-25\"")]
        [InlineData("initial_debit_amount", "50000")]
        [InlineData("grace_period", "5")]
        [InlineData("minimum_due", "10000")]
        public async Task InitiateMandateAuthorisationAsync_accepts_a_schedule_field_in_AdditionalProperties(string field, string json)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateFixedJson);
            var request = CompleteFixedAuthorisation();
            ClearAuthorisationScheduleField(request, field);
            request.AdditionalProperties[field] = JToken.Parse(json);

            await client.DirectDebit.InitiateMandateAuthorisationAsync(request);

            JToken.DeepEquals(http.SingleRequest.JsonBody[field], JToken.Parse(json)).ShouldBeTrue();
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_accepts_a_zero_minimum_due()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateFixedJson);
            var request = CompleteFixedAuthorisation();
            request.MinimumDue = 0m;

            await client.DirectDebit.InitiateMandateAuthorisationAsync(request);

            http.SingleRequest.JsonBody["minimum_due"]!.Type.ShouldBe(JTokenType.Integer);
            http.SingleRequest.JsonBody["minimum_due"]!.Value<int>().ShouldBe(0);
        }

        [Theory]
        [InlineData("days")]
        [InlineData("weeks")]
        [InlineData("months")]
        public async Task InitiateMandateAuthorisationAsync_requires_interval_for_a_custom_frequency(string frequency)
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteFixedAuthorisation();
            request.Frequency = frequency;

            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.InitiateMandateAuthorisationAsync(request));
            ex.Message.ShouldBe(
                $"initiate_mandate_authorisation is missing interval (required when frequency is \"{frequency}\") (Parameter 'request')");

            http.EnqueueJson(InitiateFixedJson);
            request.Interval = "2";
            await client.DirectDebit.InitiateMandateAuthorisationAsync(request);

            http.SingleRequest.JsonBody["interval"]!.Type.ShouldBe(JTokenType.String);
            http.SingleRequest.JsonBody["interval"]!.Value<string>().ShouldBe("2");
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_does_not_check_an_unknown_debit_type()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateFixedJson);
            var request = CompleteFixedAuthorisation();
            request.DebitType = "Fixed";
            foreach (var field in new[] { "frequency", "retrial_frequency", "initial_debit_date", "initial_debit_amount", "grace_period", "minimum_due" })
            {
                ClearAuthorisationScheduleField(request, field);
            }

            await client.DirectDebit.InitiateMandateAuthorisationAsync(request);

            http.SingleRequest.JsonBody["debit_type"]!.Value<string>().ShouldBe("Fixed");
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_checks_a_variable_dto_set_to_fixed()
        {
            var (client, http) = MonoTestClient.Create();
            var request = new InitiateMandateAuthorisationVariableRequest
            {
                Amount = 200000m,
                Description = "Rent",
                Reference = "ref1234567890",
                Customer = new InitiateMandateAuthorisationCustomer { Id = "cus_1" },
                MandateType = "emandate",
                DebitType = "fixed",
                StartDate = "2023-12-15",
                EndDate = "2024-05-25",
            };

            var ex = await ShouldRejectBeforeSending(http, () => client.DirectDebit.InitiateMandateAuthorisationAsync(request));

            ex.Message.ShouldBe(
                "initiate_mandate_authorisation is missing frequency, retrial_frequency, initial_debit_date, initial_debit_amount, "
                + "grace_period, minimum_due (required when debit_type is \"fixed\") (Parameter 'request')");
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_sends_verification_method_only_when_set()
        {
            var (client, http) = MonoTestClient.Create();
            var variable = new InitiateMandateAuthorisationVariableRequest
            {
                Amount = 9190030m,
                Description = "Repayment",
                Reference = "testO2b9O9EF903949493432",
                Customer = new InitiateMandateAuthorisationCustomer { Id = "cus_1" },
                MandateType = "emandate",
                StartDate = "2024-03-29",
                EndDate = "2024-08-04",
            };
            var fixedMandate = CompleteFixedAuthorisation();

            http.EnqueueJson(InitiateVariableJson);
            http.EnqueueJson(InitiateFixedJson);
            await client.DirectDebit.InitiateMandateAuthorisationAsync(variable);
            await client.DirectDebit.InitiateMandateAuthorisationAsync(fixedMandate);

            variable.VerificationMethod = "selfie_verification";
            fixedMandate.VerificationMethod = "selfie_verification";
            http.EnqueueJson(InitiateVariableJson);
            http.EnqueueJson(InitiateFixedJson);
            await client.DirectDebit.InitiateMandateAuthorisationAsync(variable);
            await client.DirectDebit.InitiateMandateAuthorisationAsync(fixedMandate);

            http.Requests.Count.ShouldBe(4);
            http.Requests[0].JsonBody["verification_method"].ShouldBeNull();
            http.Requests[1].JsonBody["verification_method"].ShouldBeNull();
            http.Requests[2].JsonBody["verification_method"]!.Value<string>().ShouldBe("selfie_verification");
            http.Requests[3].JsonBody["verification_method"]!.Value<string>().ShouldBe("selfie_verification");
        }

        [Fact]
        public async Task InitiateMandateAuthorisationAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var variable = await Should.ThrowAsync<ArgumentNullException>(
                () => client.DirectDebit.InitiateMandateAuthorisationAsync((InitiateMandateAuthorisationVariableRequest)null!));
            var fixedMandate = await Should.ThrowAsync<ArgumentNullException>(
                () => client.DirectDebit.InitiateMandateAuthorisationAsync((InitiateMandateAuthorisationFixedRequest)null!));

            variable.ParamName.ShouldBe("request");
            fixedMandate.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Cancel / Pause / Reinstate

        [Fact]
        public async Task CancelAMandateAsync_sends_the_documented_request_and_maps_the_response()
        {
            // "200" from https://docs.mono.co/api/direct-debit/mandate/cancel-mandate
            const string json = """
                {
                    "status": "success",
                    "response_code": "200",
                    "message": "This mandate is now cancelled and deleted, and can't be used again",
                    "timestamp": "2025-05-19T22:15:56.343Z",
                    "documentation": "https://mono.co/docs/error-codes/200",
                    "data": null
                }
                """;
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(json);

            var response = await client.DirectDebit.CancelAMandateAsync("mmc_682b9c5803c0b736078889a3");

            var request = http.SingleRequest;
            request.Method.ShouldBe(Patch);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/cancel");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("success");
            response.ResponseCode.ShouldBe("200");
            response.Message.ShouldBe("This mandate is now cancelled and deleted, and can't be used again");
            response.Timestamp.ShouldBe(new DateTimeOffset(2025, 5, 19, 22, 15, 56, 343, TimeSpan.Zero));
            response.Json.ShouldNotBeNull()["documentation"]!.Value<string>().ShouldBe("https://mono.co/docs/error-codes/200");
            response.Data.ShouldBeNull();
            response.RawBody.ShouldBe(json);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CancelAMandateAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "response_code": "50",
                    "message": "The Mono mandate code provided is incorrect, invalid, or does not exist. Please verify the code and try again.",
                    "timestamp": "2025-05-19T22:19:23.583Z",
                    "documentation": "https://mono.co/docs/error-codes/50",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.DirectDebit.CancelAMandateAsync("mmc_missing"));

            ex.ApiMessage.ShouldBe(
                "The Mono mandate code provided is incorrect, invalid, or does not exist. Please verify the code and try again.");
            ex.ResponseCode.ShouldBe("50");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task PauseAMandateAsync_sends_the_documented_request_and_maps_the_response()
        {
            // "200" from https://docs.mono.co/api/direct-debit/mandate/pause-mandate, verbatim: note "status": "success"
            // and the "timestamps" key.
            const string json = """
                {
                    "status": "success",
                    "response_code": "200",
                    "message": "This mandate is now paused and can't be used for debit or balance inquiry, but you can reinstate it back.",
                    "timestamps": "2023-12-13T20:23:07.074Z",
                    "documentation": "https://mono.co/docs/error-codes/400",
                    "data": null
                }
                """;
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(json);

            var response = await client.DirectDebit.PauseAMandateAsync("mmc_682b9c5803c0b736078889a3");

            var request = http.SingleRequest;
            request.Method.ShouldBe(Patch);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/pause");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("success");
            response.ResponseCode.ShouldBe("200");
            response.Message.ShouldBe(
                "This mandate is now paused and can't be used for debit or balance inquiry, but you can reinstate it back.");
            // The documented key is "timestamps", which the envelope reads as a fallback for "timestamp".
            response.Timestamp.ShouldBe(new DateTimeOffset(2023, 12, 13, 20, 23, 7, 74, TimeSpan.Zero));
            response.Json.ShouldNotBeNull()["timestamps"]!.Value<string>().ShouldBe("2023-12-13T20:23:07.074Z");
            response.Json["documentation"]!.Value<string>().ShouldBe("https://mono.co/docs/error-codes/400");
            response.Data.ShouldBeNull();
            response.RawBody.ShouldBe(json);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task PauseAMandateAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "response_code": "400",
                    "message": "This mandate is already paused, but you can reinstate it back.",
                    "timestamp": "2025-05-19T21:30:38.195Z",
                    "documentation": "https://mono.co/docs/error-codes/400",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.DirectDebit.PauseAMandateAsync("mmc_1"));

            ex.ApiMessage.ShouldBe("This mandate is already paused, but you can reinstate it back.");
            ex.ResponseCode.ShouldBe("400");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task ReinstateAMandateAsync_sends_the_documented_request_and_maps_the_response()
        {
            // "200" from https://docs.mono.co/api/direct-debit/mandate/reinstate-mandate
            const string json = """
                {
                    "status": "success",
                    "response_code": "200",
                    "message": "The mandate has been reinstated successfully and is now active for debit and balance inquiry",
                    "timestamp": "2025-05-19T21:37:50.430Z",
                    "documentation": "https://mono.co/docs/error-codes/200",
                    "data": null
                }
                """;
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(json);

            var response = await client.DirectDebit.ReinstateAMandateAsync("mmc_682b9c5803c0b736078889a3");

            var request = http.SingleRequest;
            request.Method.ShouldBe(Patch);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/reinstate");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("success");
            response.ResponseCode.ShouldBe("200");
            response.Message.ShouldBe("The mandate has been reinstated successfully and is now active for debit and balance inquiry");
            response.Timestamp.ShouldBe(new DateTimeOffset(2025, 5, 19, 21, 37, 50, 430, TimeSpan.Zero));
            response.Json.ShouldNotBeNull()["documentation"]!.Value<string>().ShouldBe("https://mono.co/docs/error-codes/200");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task ReinstateAMandateAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "response_code": "400",
                    "message": "This mandate is already active, but you can pause or cancel it.",
                    "timestamp": "2025-05-19T21:40:53.095Z",
                    "documentation": "https://mono.co/docs/error-codes/400",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.DirectDebit.ReinstateAMandateAsync("mmc_1"));

            ex.ApiMessage.ShouldBe("This mandate is already active, but you can pause or cancel it.");
            ex.ResponseCode.ShouldBe("400");
        }

        // ------------------------------------------------------------------ Retrieve a Mandate

        // "200" from https://docs.mono.co/api/direct-debit/mandate/retrieve-a-mandate
        private const string RetrieveAMandateJson = """
            {
                "status": "successful",
                "message": "request completed successfully",
                "data": {
                    "id": "mmc_682b9c5803c0b736078889a3",
                    "status": "approved",
                    "reference": "refO2b9O9E03m",
                    "amount": 80030,
                    "balance": 80030,
                    "mandate_type": "emandate",
                    "debit_type": "variable",
                    "account_name": "SAMUEL OLAMIDE",
                    "account_number": "0123456789",
                    "live_mode": true,
                    "approved": true,
                    "ready_to_debit": false,
                    "nibss_code": "RC227914/1580/0008721216",
                    "institution": {
                        "bank_code": "672",
                        "nip_code": "090267",
                        "name": "Kuda Bank"
                    },
                    "customer": "682b96680a74b6af4de736ee",
                    "narration": "Subscriptions",
                    "redirect_url": "https://mono.co",
                    "start_date": "2025-05-21T00:00:00.000Z",
                    "end_date": "2026-08-04T22:59:59.999Z",
                    "date": "2025-05-19T21:02:16.342Z"
                }
            }
            """;

        // "200 - Sweep Mandate" from the same page
        private const string RetrieveASweepMandateJson = """
            {
                "status": "successful",
                "message": "request completed successfully",
                "data": {
                    "id": "mmc_6a858d90dac2ecf403646c56",
                    "status": "approved",
                    "reference": "1ddd47101257d9034",
                    "amount": 5000000,
                    "balance": 4780000,
                    "mandate_type": "sweep",
                    "debit_type": "variable",
                    "account_name": "JANE DOE",
                    "account_number": "0123456789",
                    "live_mode": true,
                    "approved": true,
                    "ready_to_debit": true,
                    "nibss_code": "RC227914/1580/0027048563",
                    "institution": {
                        "id": "6467aad147ccd75fc766fd43",
                        "name": "Opay",
                        "bank_code": "305",
                        "nip_code": "100004"
                    },
                    "customer": "66c4d34b75cabcb965f9475d",
                    "narration": "Loan repayment",
                    "redirect_url": "https://mono.co",
                    "fee_bearer": "business",
                    "start_date": "2026-08-20T00:00:00.000Z",
                    "end_date": "2026-11-02T22:59:59.999Z",
                    "date": "2026-08-19T11:03:44.153Z",
                    "verification_method": "transfer_verification",
                    "allow_partial_sweep": false,
                    "primary_mandate": null,
                    "linked_mandates": [
                        {
                            "id": "mmc_6a858e04fe7de7410623c963",
                            "status": "approved",
                            "ready_to_debit": false,
                            "account_name": "JANE DOE",
                            "account_number": "0123456791",
                            "institution": {
                                "name": "Wema Bank",
                                "bank_code": "035",
                                "nip_code": "000017"
                            }
                        },
                        {
                            "id": "mmc_6a858e04fe7de7410623c964",
                            "status": "approved",
                            "ready_to_debit": true,
                            "account_name": "JANE DOE",
                            "account_number": "0123456792",
                            "institution": {
                                "name": "First Bank",
                                "bank_code": "011",
                                "nip_code": "000016"
                            }
                        },
                        {
                            "id": "mmc_6a858e04fe7de7410623c965",
                            "status": "approved",
                            "ready_to_debit": true,
                            "account_name": "JANE DOE",
                            "account_number": "0123456793",
                            "institution": {
                                "name": "GTBank",
                                "bank_code": "058",
                                "nip_code": "000013"
                            }
                        }
                    ]
                }
            }
            """;

        // "200 - Sweep Linked Mandate" from the same page
        private const string RetrieveASweepLinkedMandateJson = """
            {
                "status": "successful",
                "message": "request completed successfully",
                "data": {
                    "id": "mmc_6a9fc4b2a3491bec554ce4d6",
                    "status": "approved",
                    "reference": "gfcuxDTfpneLIo857x0o",
                    "amount": 1000000,
                    "balance": 1000000,
                    "mandate_type": "sweep",
                    "debit_type": "variable",
                    "account_name": "JANE DOE",
                    "account_number": "0123456791",
                    "live_mode": true,
                    "approved": true,
                    "ready_to_debit": false,
                    "nibss_code": "RC227914/1580/0027879680",
                    "institution": {
                        "name": "Wema Bank",
                        "nip_code": "000017",
                        "bank_code": "035",
                        "direct_debit": true,
                        "logo": "https://mono-public-bucket.s3.eu-west-2.amazonaws.com/images/wema-bank-icon.png"
                    },
                    "customer": "66c4d34b75cabcb965f9475d",
                    "narration": "Loan repayment",
                    "redirect_url": "",
                    "fee_bearer": "business",
                    "start_date": "2026-09-08T00:00:00.000Z",
                    "end_date": "2026-09-30T22:59:59.999Z",
                    "date": "2026-09-08T08:15:31.840Z",
                    "verification_method": "transfer_verification",
                    "allow_partial_sweep": false,
                    "primary_mandate": "6a9fc423c6f96426291e0e5a",
                    "linked_mandates": []
                }
            }
            """;

        [Fact]
        public async Task RetrieveAMandateAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveAMandateJson);

            var response = await client.DirectDebit.RetrieveAMandateAsync("mmc_682b9c5803c0b736078889a3");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("mmc_682b9c5803c0b736078889a3");
            data.Status.ShouldBe("approved");
            data.Reference.ShouldBe("refO2b9O9E03m");
            data.Amount.ShouldBe(80030m);
            data.Balance.ShouldBe(80030m);
            data.MandateType.ShouldBe("emandate");
            data.DebitType.ShouldBe("variable");
            data.AccountName.ShouldBe("SAMUEL OLAMIDE");
            data.AccountNumber.ShouldBe("0123456789");
            data.LiveMode.ShouldBe(true);
            data.Approved.ShouldBe(true);
            data.ReadyToDebit.ShouldBe(false);
            data.NibssCode.ShouldBe("RC227914/1580/0008721216");
            var institution = data.Institution.ShouldNotBeNull();
            institution.BankCode.ShouldBe("672");
            institution.NipCode.ShouldBe("090267");
            institution.Name.ShouldBe("Kuda Bank");
            institution.Id.ShouldBeNull();
            data.Customer.ShouldBe("682b96680a74b6af4de736ee");
            data.Narration.ShouldBe("Subscriptions");
            data.RedirectUrl.ShouldBe("https://mono.co");
            data.FeeBearer.ShouldBeNull();
            data.StartDate.ShouldBe(new DateTimeOffset(2025, 5, 21, 0, 0, 0, TimeSpan.Zero));
            data.EndDate.ShouldBe(new DateTimeOffset(2026, 8, 4, 22, 59, 59, 999, TimeSpan.Zero));
            data.Date.ShouldBe(new DateTimeOffset(2025, 5, 19, 21, 2, 16, 342, TimeSpan.Zero));
            data.LinkedMandates.ShouldBeNull();
            data.PrimaryMandate.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task RetrieveAMandateAsync_maps_the_sweep_mandate_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveASweepMandateJson);

            var response = await client.DirectDebit.RetrieveAMandateAsync("mmc_6a858d90dac2ecf403646c56");

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("mmc_6a858d90dac2ecf403646c56");
            data.Reference.ShouldBe("1ddd47101257d9034");
            data.Amount.ShouldBe(5000000m);
            data.Balance.ShouldBe(4780000m);
            data.MandateType.ShouldBe("sweep");
            data.ReadyToDebit.ShouldBe(true);
            var institution = data.Institution.ShouldNotBeNull();
            institution.Id.ShouldBe("6467aad147ccd75fc766fd43");
            institution.Name.ShouldBe("Opay");
            institution.BankCode.ShouldBe("305");
            institution.NipCode.ShouldBe("100004");
            data.FeeBearer.ShouldBe("business");
            data.VerificationMethod.ShouldBe("transfer_verification");
            data.AllowPartialSweep.ShouldBe(false);
            data.PrimaryMandate.ShouldBeNull();
            var linked = data.LinkedMandates.ShouldNotBeNull();
            linked.Count.ShouldBe(3);
            linked[0].Id.ShouldBe("mmc_6a858e04fe7de7410623c963");
            linked[0].Status.ShouldBe("approved");
            linked[0].ReadyToDebit.ShouldBe(false);
            linked[0].AccountName.ShouldBe("JANE DOE");
            linked[0].AccountNumber.ShouldBe("0123456791");
            var linkedInstitution = linked[0].Institution.ShouldNotBeNull();
            linkedInstitution.Name.ShouldBe("Wema Bank");
            linkedInstitution.BankCode.ShouldBe("035");
            linkedInstitution.NipCode.ShouldBe("000017");
            linked[1].Id.ShouldBe("mmc_6a858e04fe7de7410623c964");
            linked[1].ReadyToDebit.ShouldBe(true);
            linked[2].Institution.ShouldNotBeNull().Name.ShouldBe("GTBank");
            linked[2].AdditionalProperties.ShouldBeEmpty();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task RetrieveAMandateAsync_maps_the_sweep_linked_mandate_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveASweepLinkedMandateJson);

            var response = await client.DirectDebit.RetrieveAMandateAsync("mmc_6a9fc4b2a3491bec554ce4d6");

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("mmc_6a9fc4b2a3491bec554ce4d6");
            data.MandateType.ShouldBe("sweep");
            data.RedirectUrl.ShouldBe(string.Empty);
            var institution = data.Institution.ShouldNotBeNull();
            institution.Name.ShouldBe("Wema Bank");
            institution.NipCode.ShouldBe("000017");
            institution.BankCode.ShouldBe("035");
            institution.DirectDebit.ShouldBe(true);
            institution.Logo.ShouldBe("https://mono-public-bucket.s3.eu-west-2.amazonaws.com/images/wema-bank-icon.png");
            institution.AdditionalProperties.ShouldBeEmpty();
            data.AllowPartialSweep.ShouldBe(false);
            data.PrimaryMandate.ShouldBe("6a9fc423c6f96426291e0e5a");
            data.LinkedMandates.ShouldNotBeNull().ShouldBeEmpty();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task RetrieveAMandateViaReferenceAsync_sends_the_reference_in_the_mandate_path_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveAMandateJson);

            var response = await client.DirectDebit.RetrieveAMandateViaReferenceAsync("refO2b9O9E03m");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/refO2b9O9E03m");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("mmc_682b9c5803c0b736078889a3");
            data.Status.ShouldBe("approved");
            data.Reference.ShouldBe("refO2b9O9E03m");
            data.Amount.ShouldBe(80030m);
            data.Balance.ShouldBe(80030m);
            data.MandateType.ShouldBe("emandate");
            data.DebitType.ShouldBe("variable");
            data.AccountName.ShouldBe("SAMUEL OLAMIDE");
            data.AccountNumber.ShouldBe("0123456789");
            data.LiveMode.ShouldBe(true);
            data.Approved.ShouldBe(true);
            data.ReadyToDebit.ShouldBe(false);
            data.NibssCode.ShouldBe("RC227914/1580/0008721216");
            data.Institution.ShouldNotBeNull().Name.ShouldBe("Kuda Bank");
            data.Customer.ShouldBe("682b96680a74b6af4de736ee");
            data.Narration.ShouldBe("Subscriptions");
            data.RedirectUrl.ShouldBe("https://mono.co");
            data.StartDate.ShouldBe(new DateTimeOffset(2025, 5, 21, 0, 0, 0, TimeSpan.Zero));
            data.EndDate.ShouldBe(new DateTimeOffset(2026, 8, 4, 22, 59, 59, 999, TimeSpan.Zero));
            data.Date.ShouldBe(new DateTimeOffset(2025, 5, 19, 21, 2, 16, 342, TimeSpan.Zero));
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task RetrieveAMandateViaReferenceAsync_maps_the_sweep_fields_and_escapes_the_reference()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveASweepMandateJson);

            var response = await client.DirectDebit.RetrieveAMandateViaReferenceAsync("ref/1 a");

            http.SingleRequest.PathAndQuery.ShouldBe("/v3/payments/mandates/ref%2F1%20a");
            var data = response.Data.ShouldNotBeNull();
            data.MandateType.ShouldBe("sweep");
            data.AllowPartialSweep.ShouldBe(false);
            data.LinkedMandates.ShouldNotBeNull().Count.ShouldBe(3);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task RetrieveAMandateViaReferenceAsync_rejects_a_missing_reference(string? reference)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.DirectDebit.RetrieveAMandateViaReferenceAsync(reference!));

            ex.ParamName.ShouldBe("reference");
            http.Requests.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Retrieve Biometric Verification Data

        [Fact]
        public async Task RetrieveBiometricVerificationDataAsync_sends_a_get_without_payments_in_the_path()
        {
            // Synthetic reply: the values are made up, not Mono's documented example.
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Verification data retrieved","data":{"image":"aW1hZ2U="}}""");

            var response = await client.DirectDebit.RetrieveBiometricVerificationDataAsync("mmc_682b9c5803c0b736078889a3");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/mandates/mmc_682b9c5803c0b736078889a3/verification_data");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();
            var data = response.Data.ShouldBeOfType<JObject>();
            data["image"]!.Value<string>().ShouldBe("aW1hZ2U=");
        }

        [Fact]
        public async Task RetrieveBiometricVerificationDataAsync_escapes_the_mandate_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":{}}""");

            await client.DirectDebit.RetrieveBiometricVerificationDataAsync("a/b c");

            http.SingleRequest.PathAndQuery.ShouldBe("/v3/mandates/a%2Fb%20c/verification_data");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(".")]
        [InlineData("..")]
        public async Task RetrieveBiometricVerificationDataAsync_rejects_a_missing_mandate_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.DirectDebit.RetrieveBiometricVerificationDataAsync(id!));

            if (id == null)
            {
                ex.ShouldBeOfType<ArgumentNullException>();
            }

            ex.ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Toggle Partial Sweep

        [Theory]
        [InlineData(true, """{"allow_partial_sweep":true}""")]
        [InlineData(false, """{"allow_partial_sweep":false}""")]
        public async Task TogglePartialSweepAsync_sends_the_documented_request_and_maps_the_response(bool allow, string expectedBody)
        {
            // "200" from https://docs.mono.co/api/direct-debit/mandate/toggle-partial-sweep, verbatim ("timestamps").
            const string json = """
                {
                    "status": "success",
                    "response_code": "200",
                    "message": "Partial sweep has been enabled for this mandate",
                    "timestamps": "2026-06-20T14:55:58.000Z",
                    "documentation": "https://mono.co/docs/error-codes/400",
                    "data": null
                }
                """;
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(json);

            var response = await client.DirectDebit.TogglePartialSweepAsync(
                "mmc_6a858d90dac2ecf403646c56", new TogglePartialSweepRequest { AllowPartialSweep = allow });

            var request = http.SingleRequest;
            request.Method.ShouldBe(Patch);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_6a858d90dac2ecf403646c56/partial-sweep/toggle");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody(expectedBody);

            response.Status.ShouldBe("success");
            response.ResponseCode.ShouldBe("200");
            response.Message.ShouldBe("Partial sweep has been enabled for this mandate");
            response.Timestamp.ShouldBe(new DateTimeOffset(2026, 6, 20, 14, 55, 58, TimeSpan.Zero));
            response.Json.ShouldNotBeNull()["timestamps"]!.Value<string>().ShouldBe("2026-06-20T14:55:58.000Z");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(true, """{"allow_partial_sweep":true}""")]
        [InlineData(false, """{"allow_partial_sweep":false}""")]
        public async Task TogglePartialSweepAsync_sends_the_python_golden_request(bool allow, string expectedBody)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"success","message":"ok","data":null}""");

            await client.DirectDebit.TogglePartialSweepAsync(
                "mmc_682b9c5803c0b736078889a3", new TogglePartialSweepRequest { AllowPartialSweep = allow });

            var request = http.SingleRequest;
            request.Method.ShouldBe(Patch);
            request.PathAndQuery.ShouldBe("/v3/payments/mandates/mmc_682b9c5803c0b736078889a3/partial-sweep/toggle");
            request.ShouldHaveJsonBody(expectedBody);
        }

        [Fact]
        public async Task TogglePartialSweepAsync_rejects_a_missing_required_field()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.DirectDebit.TogglePartialSweepAsync(
                "mmc_682b9c5803c0b736078889a3", new TogglePartialSweepRequest()));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldBe("allow_partial_sweep is required. (Parameter 'request')");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TogglePartialSweepAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "response_code": "400",
                    "message": "Partial sweep is only available for variable debit sweep mandates",
                    "timestamp": "2026-06-20T14:55:58.000Z",
                    "documentation": "https://mono.co/docs/error-codes/400",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.DirectDebit.TogglePartialSweepAsync(
                "mmc_1", new TogglePartialSweepRequest { AllowPartialSweep = true }));

            ex.ApiMessage.ShouldBe("Partial sweep is only available for variable debit sweep mandates");
            ex.ResponseCode.ShouldBe("400");
        }

        [Fact]
        public async Task TogglePartialSweepAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.DirectDebit.TogglePartialSweepAsync("mmc_1", null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Mandate id validation and escaping

        public static TheoryData<string, Func<IMonoClient, string, Task>> MandateIdOperations() => new()
        {
            { "BalanceInquiry", (c, id) => c.DirectDebit.BalanceInquiryAsync(id) },
            { "DebitAccount", (c, id) => c.DirectDebit.DebitAccountAsync(id, new DebitAccountRequest { Amount = 20000, Reference = "btD03191D118", Narration = "Subscription" }) },
            { "RetrieveADebit", (c, id) => c.DirectDebit.RetrieveADebitAsync(id, "ref") },
            { "FetchAllDebitsForAMandate", (c, id) => c.DirectDebit.FetchAllDebitsForAMandateAsync(id) },
            { "CancelAMandate", (c, id) => c.DirectDebit.CancelAMandateAsync(id) },
            { "PauseAMandate", (c, id) => c.DirectDebit.PauseAMandateAsync(id) },
            { "ReinstateAMandate", (c, id) => c.DirectDebit.ReinstateAMandateAsync(id) },
            { "RetrieveAMandate", (c, id) => c.DirectDebit.RetrieveAMandateAsync(id) },
            { "TogglePartialSweep", (c, id) => c.DirectDebit.TogglePartialSweepAsync(id, new TogglePartialSweepRequest { AllowPartialSweep = true }) },
        };

        [Theory]
        [MemberData(nameof(MandateIdOperations))]
        public async Task Operations_reject_a_missing_mandate_id(string operation, Func<IMonoClient, string, Task> call)
        {
            operation.ShouldNotBeNullOrEmpty();
            foreach (var id in new string?[] { null, "", " ", ".." })
            {
                var (client, http) = MonoTestClient.Create();

                var ex = await Should.ThrowAsync<ArgumentException>(() => call(client, id!));

                ex.ParamName.ShouldBe("id");
                http.Requests.ShouldBeEmpty();
            }
        }

        [Theory]
        [MemberData(nameof(MandateIdOperations))]
        public async Task Operations_escape_the_mandate_id(string operation, Func<IMonoClient, string, Task> call)
        {
            operation.ShouldNotBeNullOrEmpty();
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");

            await call(client, "a/b c");

            http.SingleRequest.Uri.AbsolutePath.ShouldStartWith("/v3/payments/mandates/a%2Fb%20c");
        }
    }
}
