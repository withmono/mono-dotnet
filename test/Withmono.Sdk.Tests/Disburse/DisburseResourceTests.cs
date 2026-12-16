using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Disburse;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Disburse
{
    // Example requests and responses are copied from https://docs.mono.co/api/disburse/*.
    public class DisburseResourceTests
    {
        private const string Base = "/v3/payments/disburse";

        private const string OkJson = """{"status":"successful","message":"ok","data":{}}""";

        // The documented 400 example shared by every Disburse page.
        private const string ErrorJson = """
            {
                "status": "failed",
                "message": "Error message",
                "timestamp": "2025-08-01T09:42:59.668Z",
                "data": null
            }
            """;

        private static readonly HttpMethod Patch = new HttpMethod("PATCH");

        private static void ShouldBeAPlainAuthenticatedRequest(RecordedRequest request)
        {
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
        }

        private static CreateSourceAccountRequest CompleteSourceAccount() => new()
        {
            App = "62229d670c34e0c3b9139f44",
            AccountNumber = "1122334455",
            BankCode = "044",
            Email = "support@merchant.co",
        };

        private static CreateInstantDisbursementRequest CompleteInstantDisbursement() => new()
        {
            Reference = "disburse_ref_12345",
            Source = "mandate",
            Account = "688a0b672f88771f77d05cf5",
            TotalAmount = 500000,
            Description = "instant disbursement payment",
            Distribution = new List<CreateInstantDisbursementDistribution>
            {
                new CreateInstantDisbursementDistribution
                {
                    Reference = "dist_ref_abcde",
                    RecipientEmail = "olamide@neem.com",
                    Account = new DisburseRecipientAccount { AccountNumber = "0012345678", BankCode = "044" },
                    Amount = 250000,
                    Narration = "salary payment",
                },
            },
        };

        private static CreateScheduledDisbursementRequest CompleteScheduledDisbursement() => new()
        {
            Reference = "disburse_ref_67890",
            Source = "mandate",
            Account = "688a0b672f88771f77d05cf5",
            TotalAmount = 1000000,
            Description = "monthly payroll disbursement",
            Distribution = new List<CreateScheduledDisbursementDistribution>
            {
                new CreateScheduledDisbursementDistribution
                {
                    Reference = "dist_ref_abcde",
                    RecipientEmail = "olamide@neem.com",
                    Account = new DisburseRecipientAccount { AccountNumber = "0012345678", BankCode = "044" },
                    Amount = 250000,
                    Narration = "salary payment",
                },
            },
        };

        private static AddDistributionsToBatchRequest CompleteAddDistributions() => new()
        {
            Distribution = new List<AddDistributionsToBatchDistribution>
            {
                new() { AccountNumber = "9876543210", BankCode = "058", Amount = 50000, Narration = "vendor settlement", Reference = "vendor_settlement_002" },
            },
        };

        private static async Task ShouldRejectAMissingField(FakeHttpMessageHandler http, Func<Task> call, string field)
        {
            var ex = await Should.ThrowAsync<ArgumentException>(call);
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldBe($"{field} is required. (Parameter 'request')");
            http.Requests.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Create Source Account

        [Fact]
        public async Task CreateSourceAccountAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Source account created successfully",
                    "timestamp": "2026-02-04T10:55:56.434Z",
                    "data": {
                        "id": "6980b77bba344a0c29b447d8",
                        "mandate_activation_url": "https://authorise.mono.co/RD0021933111"
                    }
                }
                """);

            var response = await client.Disburse.CreateSourceAccountAsync(new CreateSourceAccountRequest
            {
                App = "62229d670c34e0c3b9139f44",
                AccountNumber = "1122334455",
                BankCode = "044",
                Email = "support@merchant.co",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe($"{Base}/source-accounts");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.ShouldHaveJsonBody("""
                {
                    "app": "62229d670c34e0c3b9139f44",
                    "account_number": "1122334455",
                    "bank_code": "044",
                    "email": "support@merchant.co"
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Source account created successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("6980b77bba344a0c29b447d8");
            data.MandateActivationUrl.ShouldBe("https://authorise.mono.co/RD0021933111");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Fetch All Source Accounts

        [Theory]
        [InlineData("app")]
        [InlineData("account_number")]
        [InlineData("bank_code")]
        [InlineData("email")]
        public async Task CreateSourceAccountAsync_rejects_a_missing_required_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteSourceAccount();
            switch (field)
            {
                case "app": request.App = null; break;
                case "account_number": request.AccountNumber = null; break;
                case "bank_code": request.BankCode = null; break;
                case "email": request.Email = null; break;
            }

            await ShouldRejectAMissingField(http, () => client.Disburse.CreateSourceAccountAsync(request), field);
        }

        [Fact]
        public async Task FetchAllSourceAccountsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Source accounts fetched successfully",
                    "timestamp": "2026-02-10T11:15:32.850Z",
                    "data": {
                        "accounts": [
                            {
                                "id": "69ab05c4ba345b0d29c448e8",
                                "app": "62229d670c34e0c3b9139f44",
                                "account_name": "TECHSTART SOLUTIONS LIMITED",
                                "account_number": "2028765432",
                                "bank_code": "033",
                                "ready_to_debit": true,
                                "status": "enabled",
                                "created_at": "2026-02-02T15:19:30.487Z",
                                "updated_at": "2026-02-08T10:49:22.171Z"
                            },
                            {
                                "id": "69ab05d8cd456c1e30d559f9",
                                "app": "62229d670c34e0c3b9139f44",
                                "account_name": "ENTERPRISE CORP AFRICA",
                                "account_number": "2037654321",
                                "bank_code": "058",
                                "ready_to_debit": true,
                                "status": "enabled",
                                "created_at": "2026-02-03T14:40:59.620Z",
                                "updated_at": "2026-02-10T10:55:56.337Z"
                            }
                        ],
                        "pagination": {
                            "total": 2,
                            "page": 1,
                            "limit": 10,
                            "pages": 1
                        }
                    }
                }
                """);

            var response = await client.Disburse.FetchAllSourceAccountsAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe($"{Base}/source-accounts");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            var accounts = data.Accounts.ShouldNotBeNull();
            accounts.Count.ShouldBe(2);
            accounts[0].Id.ShouldBe("69ab05c4ba345b0d29c448e8");
            accounts[0].App.ShouldBe("62229d670c34e0c3b9139f44");
            accounts[0].AccountName.ShouldBe("TECHSTART SOLUTIONS LIMITED");
            accounts[0].AccountNumber.ShouldBe("2028765432");
            accounts[0].BankCode.ShouldBe("033");
            accounts[0].ReadyToDebit.ShouldBe(true);
            accounts[0].Status.ShouldBe("enabled");
            accounts[0].CreatedAt.ShouldBe("2026-02-02T15:19:30.487Z");
            accounts[0].UpdatedAt.ShouldBe("2026-02-08T10:49:22.171Z");
            accounts[0].AdditionalProperties.ShouldBeEmpty();
            accounts[1].Id.ShouldBe("69ab05d8cd456c1e30d559f9");
            accounts[1].AccountName.ShouldBe("ENTERPRISE CORP AFRICA");
            accounts[1].BankCode.ShouldBe("058");
            var pagination = data.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(2);
            pagination.Page.ShouldBe(1);
            pagination.Limit.ShouldBe(10);
            pagination.Pages.ShouldBe(1);
            var envelopePagination = response.Pagination.ShouldNotBeNull(); // the same data.pagination object
            envelopePagination.Total.ShouldBe(2);
            envelopePagination.Page.ShouldBe(1);
            envelopePagination.Limit.ShouldBe(10);
            envelopePagination.Pages.ShouldBe(1);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Fetch Source Account

        [Fact]
        public async Task FetchSourceAccountAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Source account retrieved successfully",
                    "timestamp": "2025-08-14T15:32:29.600Z",
                    "data": {
                        "id": "686e4d8eaca31c1b8204b4db",
                        "app": "63249e670b34d0c3a9139b98",
                        "account_name": "JOHN DOE",
                        "account_number": "0069871234",
                        "bank_code": "044",
                        "ready_to_debit": true,
                        "status": "enabled",
                        "created_at": "2025-07-09T11:07:58.217Z",
                        "updated_at": "2025-08-14T15:30:11.497Z"
                    }
                }
                """);

            var response = await client.Disburse.FetchSourceAccountAsync("686e4d8eaca31c1b8204b4db");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe($"{Base}/source-accounts/686e4d8eaca31c1b8204b4db");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.Body.ShouldBeNull();

            response.Message.ShouldBe("Source account retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("686e4d8eaca31c1b8204b4db");
            data.App.ShouldBe("63249e670b34d0c3a9139b98");
            data.AccountName.ShouldBe("JOHN DOE");
            data.AccountNumber.ShouldBe("0069871234");
            data.BankCode.ShouldBe("044");
            data.ReadyToDebit.ShouldBe(true);
            data.Status.ShouldBe("enabled");
            data.CreatedAt.ShouldBe("2025-07-09T11:07:58.217Z");
            data.UpdatedAt.ShouldBe("2025-08-14T15:30:11.497Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Update Source Account

        [Fact]
        public async Task UpdateSourceAccountAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Account status updated successfully",
                    "timestamp": "2026-02-10T10:22:48.340Z",
                    "data": {
                        "id": "69ab05c4ba345b0d29c448e9",
                        "account_number": "2028765432",
                        "bank_code": "033",
                        "app": "62229d670c34e0c3b9139f44",
                        "status": "enabled",
                        "created_at": "2026-02-02T15:19:30.487Z",
                        "updated_at": "2026-02-10T10:22:48.300Z"
                    }
                }
                """);

            var response = await client.Disburse.UpdateSourceAccountAsync(
                "69ab05c4ba345b0d29c448e9", new UpdateSourceAccountRequest { Action = "disable" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Put);
            request.PathAndQuery.ShouldBe($"{Base}/source-accounts/69ab05c4ba345b0d29c448e9/status");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.ShouldHaveJsonBody("""{"action": "disable"}""");

            response.Message.ShouldBe("Account status updated successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("69ab05c4ba345b0d29c448e9");
            data.AccountNumber.ShouldBe("2028765432");
            data.BankCode.ShouldBe("033");
            data.App.ShouldBe("62229d670c34e0c3b9139f44");
            data.Status.ShouldBe("enabled");
            data.CreatedAt.ShouldBe("2026-02-02T15:19:30.487Z");
            data.UpdatedAt.ShouldBe("2026-02-10T10:22:48.300Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task UpdateSourceAccountAsync_sends_the_python_golden_requests()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);
            http.EnqueueJson(OkJson);

            await client.Disburse.UpdateSourceAccountAsync("69ab05c4", new UpdateSourceAccountRequest { Action = "disable" });
            await client.Disburse.UpdateSourceAccountAsync("a/b c", new UpdateSourceAccountRequest { Action = "enable" });

            http.Requests.Count.ShouldBe(2);
            http.Requests[0].Method.ShouldBe(HttpMethod.Put);
            http.Requests[0].PathAndQuery.ShouldBe($"{Base}/source-accounts/69ab05c4/status");
            http.Requests[0].ShouldHaveJsonBody("""{"action": "disable"}""");
            http.Requests[1].Method.ShouldBe(HttpMethod.Put);
            http.Requests[1].PathAndQuery.ShouldBe($"{Base}/source-accounts/a%2Fb%20c/status");
            http.Requests[1].ShouldHaveJsonBody("""{"action": "enable"}""");
        }

        [Fact]
        public async Task UpdateSourceAccountAsync_rejects_a_missing_required_field()
        {
            var (client, http) = MonoTestClient.Create();

            await ShouldRejectAMissingField(
                http, () => client.Disburse.UpdateSourceAccountAsync("69ab05c4", new UpdateSourceAccountRequest()), "action");
        }

        // ---------------------------------------------------------------- Create Instant Disbursement

        [Fact]
        public async Task CreateInstantDisbursementAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Disbursement request received",
                    "timestamp": "2025-08-01T09:42:59.668Z",
                    "data": {
                        "id": "688c8c23b947fac1455fa48f",
                        "reference": "disburse_ref_12345",
                        "status": "pending"
                    }
                }
                """);

            var response = await client.Disburse.CreateInstantDisbursementAsync(new CreateInstantDisbursementRequest
            {
                Reference = "disburse_ref_12345",
                Source = "mandate",
                Account = "688a0b672f88771f77d05cf5",
                TotalAmount = 500000,
                Description = "instant disbursement payment",
                Distribution = new List<CreateInstantDisbursementDistribution>
                {
                    new CreateInstantDisbursementDistribution
                    {
                        Reference = "dist_ref_abcde",
                        RecipientEmail = "olamide@neem.com",
                        Account = new DisburseRecipientAccount { AccountNumber = "0012345678", BankCode = "044" },
                        Amount = 250000,
                        Narration = "salary payment",
                    },
                    new CreateInstantDisbursementDistribution
                    {
                        Reference = "dist_ref_fghij",
                        RecipientEmail = "jane@example.com",
                        Account = new DisburseRecipientAccount { AccountNumber = "0098765432", BankCode = "033" },
                        Amount = 250000,
                        Narration = "bonus payment",
                    },
                },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.ShouldHaveJsonBody("""
                {
                    "reference": "disburse_ref_12345",
                    "source": "mandate",
                    "account": "688a0b672f88771f77d05cf5",
                    "type": "instant",
                    "total_amount": 500000,
                    "description": "instant disbursement payment",
                    "distribution": [
                        {
                            "reference": "dist_ref_abcde",
                            "recipient_email": "olamide@neem.com",
                            "account": {
                              "account_number": "0012345678",
                              "bank_code": "044"
                            },
                            "amount": 250000,
                            "narration": "salary payment"
                        },
                        {
                            "reference": "dist_ref_fghij",
                            "recipient_email": "jane@example.com",
                            "account": {
                              "account_number": "0098765432",
                              "bank_code": "033"
                            },
                            "amount": 250000,
                            "narration": "bonus payment"
                        }
                    ]
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Disbursement request received");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("688c8c23b947fac1455fa48f");
            data.Reference.ShouldBe("disburse_ref_12345");
            data.Status.ShouldBe("pending");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateInstantDisbursementAsync_sends_amounts_unchanged_and_omits_unset_fields()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);

            await client.Disburse.CreateInstantDisbursementAsync(new CreateInstantDisbursementRequest
            {
                Reference = "r1",
                Source = "mandate",
                Account = "acc_1",
                TotalAmount = 1050.75m,
                Distribution = new List<CreateInstantDisbursementDistribution>
                {
                    new CreateInstantDisbursementDistribution { Reference = "d1", Amount = 1050.75m },
                },
            });

            http.SingleRequest.ShouldHaveJsonBody("""
                {"reference":"r1","source":"mandate","account":"acc_1","type":"instant","total_amount":1050.75,"distribution":[{"reference":"d1","amount":1050.75}]}
                """);
        }

        [Fact]
        public async Task CreateInstantDisbursementAsync_sends_the_python_golden_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);
            http.EnqueueJson(OkJson);
            var withoutDescription = CompleteInstantDisbursement();
            withoutDescription.Description = null;

            await client.Disburse.CreateInstantDisbursementAsync(CompleteInstantDisbursement());
            await client.Disburse.CreateInstantDisbursementAsync(withoutDescription);

            http.Requests.Count.ShouldBe(2);
            var request = http.Requests[0];
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements");
            request.ShouldHaveJsonBody("""
                {"reference": "disburse_ref_12345", "source": "mandate", "account": "688a0b672f88771f77d05cf5", "type": "instant", "total_amount": 500000, "description": "instant disbursement payment", "distribution": [{"reference": "dist_ref_abcde", "recipient_email": "olamide@neem.com", "account": {"account_number": "0012345678", "bank_code": "044"}, "amount": 250000, "narration": "salary payment"}]}
                """);
            http.Requests[1].JsonBody["description"].ShouldBeNull();
        }

        [Theory]
        [InlineData("reference")]
        [InlineData("source")]
        [InlineData("account")]
        [InlineData("total_amount")]
        [InlineData("distribution")]
        public async Task CreateInstantDisbursementAsync_rejects_a_missing_required_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteInstantDisbursement();
            switch (field)
            {
                case "reference": request.Reference = null; break;
                case "source": request.Source = null; break;
                case "account": request.Account = null; break;
                case "total_amount": request.TotalAmount = null; break;
                case "distribution": request.Distribution = null; break;
            }

            await ShouldRejectAMissingField(http, () => client.Disburse.CreateInstantDisbursementAsync(request), field);
        }

        // ---------------------------------------------------------------- Create Scheduled Disbursement

        [Fact]
        public async Task CreateScheduledDisbursementAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Scheduled disbursement created",
                    "timestamp": "2025-08-01T09:48:39.131Z",
                    "data": {
                        "id": "688c8d77b947fac1455fa4c4",
                        "reference": "disburse_ref_67890",
                        "status": "created"
                    }
                }
                """);

            var response = await client.Disburse.CreateScheduledDisbursementAsync(new CreateScheduledDisbursementRequest
            {
                Reference = "disburse_ref_67890",
                Source = "mandate",
                Account = "688a0b672f88771f77d05cf5",
                TotalAmount = 1000000,
                Description = "monthly payroll disbursement",
                Distribution = new List<CreateScheduledDisbursementDistribution>
                {
                    new CreateScheduledDisbursementDistribution
                    {
                        Reference = "dist_ref_abcde",
                        RecipientEmail = "olamide@neem.com",
                        Account = new DisburseRecipientAccount { AccountNumber = "0012345678", BankCode = "044" },
                        Amount = 250000,
                        Narration = "salary payment",
                    },
                },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.ShouldHaveJsonBody("""
                {
                    "reference": "disburse_ref_67890",
                    "source": "mandate",
                    "account": "688a0b672f88771f77d05cf5",
                    "type": "scheduled",
                    "total_amount": 1000000,
                    "description": "monthly payroll disbursement",
                    "distribution": [
                        {
                            "reference": "dist_ref_abcde",
                            "recipient_email": "olamide@neem.com",
                            "account": {
                                "account_number": "0012345678",
                                "bank_code": "044"
                            },
                            "amount": 250000,
                            "narration": "salary payment"
                        }
                    ]
                }
                """);

            response.Message.ShouldBe("Scheduled disbursement created");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("688c8d77b947fac1455fa4c4");
            data.Reference.ShouldBe("disburse_ref_67890");
            data.Status.ShouldBe("created");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateScheduledDisbursementAsync_allows_the_optional_distribution_to_be_omitted()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);

            await client.Disburse.CreateScheduledDisbursementAsync(new CreateScheduledDisbursementRequest
            {
                Reference = "r1",
                Source = "mandate",
                Account = "acc_1",
                TotalAmount = 1000000,
            });

            http.SingleRequest.ShouldHaveJsonBody(
                """{"reference":"r1","source":"mandate","account":"acc_1","type":"scheduled","total_amount":1000000}""");
        }

        [Fact]
        public async Task CreateScheduledDisbursementAsync_sends_the_python_golden_body_without_optionals()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);

            await client.Disburse.CreateScheduledDisbursementAsync(new CreateScheduledDisbursementRequest
            {
                Reference = "r2",
                Source = "mandate",
                Account = "acc",
                TotalAmount = 10,
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements");
            request.ShouldHaveJsonBody("""{"reference": "r2", "source": "mandate", "account": "acc", "type": "scheduled", "total_amount": 10}""");
        }

        [Theory]
        [InlineData("reference")]
        [InlineData("source")]
        [InlineData("account")]
        [InlineData("total_amount")]
        public async Task CreateScheduledDisbursementAsync_rejects_a_missing_required_field(string field)
        {
            var (client, http) = MonoTestClient.Create();
            var request = CompleteScheduledDisbursement();
            switch (field)
            {
                case "reference": request.Reference = null; break;
                case "source": request.Source = null; break;
                case "account": request.Account = null; break;
                case "total_amount": request.TotalAmount = null; break;
            }

            await ShouldRejectAMissingField(http, () => client.Disburse.CreateScheduledDisbursementAsync(request), field);
        }

        // ---------------------------------------------------------------- Fetch All Disbursements

        [Fact]
        public async Task FetchAllDisbursementsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Disbursements retrieved successfully",
                    "timestamp": "2026-02-10T14:30:15.200Z",
                    "data": {
                        "disbursements": [
                            {
                                "id": "69ab12f4f9caff82e46a80cd",
                                "reference": "salary_batch_feb_01",
                                "source": "mandate",
                                "status": "completed",
                                "total_amount": 150000,
                                "total_fee": 3500,
                                "created_at": "2026-02-05T09:15:22.110Z"
                            },
                            {
                                "id": "69ab15c2f9caff82e46a81ef",
                                "reference": "vendor_payouts_weekly",
                                "source": "mandate",
                                "status": "processing",
                                "total_amount": 250000,
                                "total_fee": 5000,
                                "created_at": "2026-02-08T16:45:33.450Z"
                            }
                        ],
                        "pagination": {
                            "total": 47,
                            "page": 1,
                            "limit": 10,
                            "pages": 5
                        }
                    }
                }
                """);

            var response = await client.Disburse.FetchAllDisbursementsAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.Body.ShouldBeNull();

            response.Message.ShouldBe("Disbursements retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            var items = data.Disbursements.ShouldNotBeNull();
            items.Count.ShouldBe(2);
            items[0].Id.ShouldBe("69ab12f4f9caff82e46a80cd");
            items[0].Reference.ShouldBe("salary_batch_feb_01");
            items[0].Source.ShouldBe("mandate");
            items[0].Status.ShouldBe("completed");
            items[0].TotalAmount.ShouldBe(150000m);
            items[0].TotalFee.ShouldBe(3500m);
            items[0].CreatedAt.ShouldBe("2026-02-05T09:15:22.110Z");
            items[0].AdditionalProperties.ShouldBeEmpty();
            items[1].Id.ShouldBe("69ab15c2f9caff82e46a81ef");
            items[1].Status.ShouldBe("processing");
            items[1].TotalAmount.ShouldBe(250000m);
            items[1].TotalFee.ShouldBe(5000m);
            var pagination = data.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(47);
            pagination.Page.ShouldBe(1);
            pagination.Limit.ShouldBe(10);
            pagination.Pages.ShouldBe(5);
            var envelopePagination = response.Pagination.ShouldNotBeNull(); // the same data.pagination object
            envelopePagination.Total.ShouldBe(47);
            envelopePagination.Page.ShouldBe(1);
            envelopePagination.Limit.ShouldBe(10);
            envelopePagination.Pages.ShouldBe(5);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Fetch a Disbursement

        [Fact]
        public async Task FetchADisbursementAsync_sends_the_documented_request_and_maps_the_scheduled_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Disbursement fetched successfully",
                    "timestamp": "2026-02-10T08:22:15.340Z",
                    "data": {
                        "id": "69ab1e7c89a9fk5g3d2h8ijl",
                        "reference": "payroll_q1_batch_001",
                        "status": "initiated",
                        "description": "Q1 employee compensation",
                        "type": "scheduled",
                        "total_amount": 500000,
                        "distributions_count": 5,
                        "approved_by": "Finance Manager",
                        "approval_date": "2026-02-09T11:30:45.200Z",
                        "total_records_count": 5,
                        "total_successful_amount": "500000",
                        "successful_transactions_count": 5,
                        "total_failed_amount": "0",
                        "failed_transactions_count": 0,
                        "created_at": "2026-02-09T10:15:22.500Z",
                        "updated_at": "2026-02-10T08:20:00.120Z"
                    }
                }
                """);

            var response = await client.Disburse.FetchADisbursementAsync("69ab1e7c89a9fk5g3d2h8ijl");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements/69ab1e7c89a9fk5g3d2h8ijl");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.Body.ShouldBeNull();

            response.Message.ShouldBe("Disbursement fetched successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("69ab1e7c89a9fk5g3d2h8ijl");
            data.Reference.ShouldBe("payroll_q1_batch_001");
            data.Status.ShouldBe("initiated");
            data.Description.ShouldBe("Q1 employee compensation");
            data.Type.ShouldBe("scheduled");
            data.TotalAmount.ShouldBe(500000m);
            data.DistributionsCount.ShouldBe(5);
            data.ApprovedBy.ShouldBe("Finance Manager");
            data.ApprovalDate.ShouldBe("2026-02-09T11:30:45.200Z");
            data.TotalRecordsCount.ShouldBe(5);
            data.TotalSuccessfulAmount.ShouldBe("500000");
            data.SuccessfulTransactionsCount.ShouldBe(5);
            data.TotalFailedAmount.ShouldBe("0");
            data.FailedTransactionsCount.ShouldBe(0);
            data.CreatedAt.ShouldBe("2026-02-09T10:15:22.500Z");
            data.UpdatedAt.ShouldBe("2026-02-10T08:20:00.120Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchADisbursementAsync_maps_the_instant_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Disbursement fetched successfully",
                    "timestamp": "2026-02-10T14:22:30.580Z",
                    "data": {
                        "id": "69ab20a5f9caff82e46a8234",
                        "reference": "instant_payout_market_234",
                        "status": "completed",
                        "description": "vendor instant payout",
                        "type": "instant",
                        "total_amount": 750000,
                        "distributions_count": 3,
                        "approved_by": "John Doe",
                        "approval_date": "2026-02-10T14:18:45.200Z",
                        "total_records_count": 3,
                        "total_successful_amount": "750000",
                        "successful_transactions_count": 3,
                        "total_failed_amount": "0",
                        "failed_transactions_count": 0,
                        "created_at": "2026-02-10T14:18:45.340Z",
                        "updated_at": "2026-02-10T14:21:15.680Z"
                    }
                }
                """);

            var response = await client.Disburse.FetchADisbursementAsync("69ab20a5f9caff82e46a8234");

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("69ab20a5f9caff82e46a8234");
            data.Reference.ShouldBe("instant_payout_market_234");
            data.Status.ShouldBe("completed");
            data.Description.ShouldBe("vendor instant payout");
            data.Type.ShouldBe("instant");
            data.TotalAmount.ShouldBe(750000m);
            data.DistributionsCount.ShouldBe(3);
            data.ApprovedBy.ShouldBe("John Doe");
            data.ApprovalDate.ShouldBe("2026-02-10T14:18:45.200Z");
            data.TotalRecordsCount.ShouldBe(3);
            data.TotalSuccessfulAmount.ShouldBe("750000");
            data.SuccessfulTransactionsCount.ShouldBe(3);
            data.TotalFailedAmount.ShouldBe("0");
            data.FailedTransactionsCount.ShouldBe(0);
            data.CreatedAt.ShouldBe("2026-02-10T14:18:45.340Z");
            data.UpdatedAt.ShouldBe("2026-02-10T14:21:15.680Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Transition Disbursement

        [Fact]
        public async Task TransitionDisbursementAsync_sends_the_documented_request_and_maps_the_trigger_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Disbursement updated successfully",
                    "timestamp": "2026-02-10T15:45:22.150Z",
                    "data": {
                        "status": "processing",
                        "id": "69ab25d1f9caff82e46a8567"
                    }
                }
                """);

            var response = await client.Disburse.TransitionDisbursementAsync(
                "69ab25d1f9caff82e46a8567", new TransitionDisbursementRequest { Action = "trigger" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements/69ab25d1f9caff82e46a8567/transition");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.ShouldHaveJsonBody("""{"action": "trigger"}""");

            response.Message.ShouldBe("Disbursement updated successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Status.ShouldBe("processing");
            data.Id.ShouldBe("69ab25d1f9caff82e46a8567");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TransitionDisbursementAsync_maps_the_cancel_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Disbursement updated successfully",
                    "timestamp": "2026-02-10T16:10:38.420Z",
                    "data": {
                        "status": "cancelled",
                        "id": "69ab2e4af9caff82e46a8789"
                    }
                }
                """);

            var response = await client.Disburse.TransitionDisbursementAsync(
                "69ab2e4af9caff82e46a8789", new TransitionDisbursementRequest { Action = "cancel" });

            http.SingleRequest.ShouldHaveJsonBody("""{"action": "cancel"}""");
            var data = response.Data.ShouldNotBeNull();
            data.Status.ShouldBe("cancelled");
            data.Id.ShouldBe("69ab2e4af9caff82e46a8789");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TransitionDisbursementAsync_sends_the_python_golden_requests()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);
            http.EnqueueJson(OkJson);

            await client.Disburse.TransitionDisbursementAsync("69ab25d1", new TransitionDisbursementRequest { Action = "trigger" });
            await client.Disburse.TransitionDisbursementAsync("b/1", new TransitionDisbursementRequest { Action = "cancel" });

            http.Requests.Count.ShouldBe(2);
            http.Requests[0].Method.ShouldBe(HttpMethod.Post);
            http.Requests[0].PathAndQuery.ShouldBe($"{Base}/disbursements/69ab25d1/transition");
            http.Requests[0].ShouldHaveJsonBody("""{"action": "trigger"}""");
            http.Requests[1].Method.ShouldBe(HttpMethod.Post);
            http.Requests[1].PathAndQuery.ShouldBe($"{Base}/disbursements/b%2F1/transition");
            http.Requests[1].ShouldHaveJsonBody("""{"action": "cancel"}""");
        }

        [Fact]
        public async Task TransitionDisbursementAsync_rejects_a_missing_required_field()
        {
            var (client, http) = MonoTestClient.Create();

            await ShouldRejectAMissingField(
                http, () => client.Disburse.TransitionDisbursementAsync("69ab25d1", new TransitionDisbursementRequest()), "action");
        }

        // ---------------------------------------------------------------- Add Distributions to Batch

        [Fact]
        public async Task AddDistributionsToBatchAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Distribution added successfully",
                    "timestamp": "2026-02-04T21:28:36.286Z",
                    "data": {
                        "status": "successful",
                        "summary": {
                            "valid": 0,
                            "invalid": 1
                        },
                        "valid_accounts": [],
                        "invalid_accounts": [
                            {
                                "account_number": "9876543210",
                                "bank_code": "058",
                                "email": "payments@acmetech.com",
                                "reference": "vendor_settlement_002"
                            }
                        ]
                    }
                }
                """);

            var response = await client.Disburse.AddDistributionsToBatchAsync("batch_1", new AddDistributionsToBatchRequest
            {
                Distribution = new List<AddDistributionsToBatchDistribution>
                {
                    new AddDistributionsToBatchDistribution
                    {
                        AccountNumber = "9876543210",
                        BankCode = "058",
                        RecipientEmail = "payments@acmetech.com",
                        Amount = 50000,
                        Narration = "vendor settlement",
                        Reference = "vendor_settlement_002",
                    },
                },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements/batch_1/distributions");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.ShouldHaveJsonBody("""
                {
                    "distribution": [
                        {
                            "account_number": "9876543210",
                            "bank_code": "058",
                            "recipient_email": "payments@acmetech.com",
                            "amount": 50000,
                            "narration": "vendor settlement",
                            "reference": "vendor_settlement_002"
                        }
                    ]
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Distribution added successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Status.ShouldBe("successful");
            var summary = data.Summary.ShouldNotBeNull();
            summary.Valid.ShouldBe(0);
            summary.Invalid.ShouldBe(1);
            data.ValidAccounts.ShouldNotBeNull().ShouldBeEmpty();
            var invalid = data.InvalidAccounts.ShouldNotBeNull().ShouldHaveSingleItem();
            invalid.AccountNumber.ShouldBe("9876543210");
            invalid.BankCode.ShouldBe("058");
            invalid.Email.ShouldBe("payments@acmetech.com");
            invalid.Reference.ShouldBe("vendor_settlement_002");
            invalid.Id.ShouldBeNull();
            invalid.AdditionalProperties.ShouldBeEmpty();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Fetch All Distributions in Batch

        [Fact]
        public async Task AddDistributionsToBatchAsync_sends_the_python_golden_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);
            http.EnqueueJson(OkJson);
            var request = CompleteAddDistributions();
            request.Distribution![0].RecipientEmail = "payments@acmetech.com";

            await client.Disburse.AddDistributionsToBatchAsync("batch1", request);
            await client.Disburse.AddDistributionsToBatchAsync("b 1", request);

            http.Requests.Count.ShouldBe(2);
            http.Requests[0].Method.ShouldBe(HttpMethod.Post);
            http.Requests[0].PathAndQuery.ShouldBe($"{Base}/disbursements/batch1/distributions");
            http.Requests[0].ShouldHaveJsonBody("""
                {"distribution": [{"account_number": "9876543210", "bank_code": "058", "recipient_email": "payments@acmetech.com", "amount": 50000, "narration": "vendor settlement", "reference": "vendor_settlement_002"}]}
                """);
            http.Requests[1].PathAndQuery.ShouldBe($"{Base}/disbursements/b%201/distributions");
        }

        [Fact]
        public async Task AddDistributionsToBatchAsync_rejects_a_missing_required_field()
        {
            var (client, http) = MonoTestClient.Create();

            await ShouldRejectAMissingField(
                http, () => client.Disburse.AddDistributionsToBatchAsync("batch1", new AddDistributionsToBatchRequest()), "distribution");
        }

        [Fact]
        public async Task FetchAllDistributionsInBatchAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Transactions retrieved successfully",
                    "timestamp": "2026-02-10T12:35:44.220Z",
                    "data": {
                        "batch_id": "69ab12f4f9caff82e46a80ab",
                        "distributions": [
                            {
                                "id": "69ab12f5f9caff82e46a80ac",
                                "reference": "dist_salary_emp_001",
                                "account_number": "2028765432",
                                "bank_code": "044",
                                "amount": 200000,
                                "narration": "monthly salary",
                                "status": "completed",
                                "recipient_email": "employee1@company.com"
                            }
                        ],
                        "pagination": {
                            "total": 5,
                            "page": 1,
                            "limit": 50,
                            "pages": 1
                        }
                    }
                }
                """);

            var response = await client.Disburse.FetchAllDistributionsInBatchAsync("69ab12f4f9caff82e46a80ab");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements/69ab12f4f9caff82e46a80ab/distributions");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.Body.ShouldBeNull();

            response.Message.ShouldBe("Transactions retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.BatchId.ShouldBe("69ab12f4f9caff82e46a80ab");
            var item = data.Distributions.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Id.ShouldBe("69ab12f5f9caff82e46a80ac");
            item.Reference.ShouldBe("dist_salary_emp_001");
            item.AccountNumber.ShouldBe("2028765432");
            item.BankCode.ShouldBe("044");
            item.Amount.ShouldBe(200000m);
            item.Narration.ShouldBe("monthly salary");
            item.Status.ShouldBe("completed");
            item.RecipientEmail.ShouldBe("employee1@company.com");
            item.AdditionalProperties.ShouldBeEmpty();
            var pagination = data.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(5);
            pagination.Page.ShouldBe(1);
            pagination.Limit.ShouldBe(50);
            pagination.Pages.ShouldBe(1);
            var envelopePagination = response.Pagination.ShouldNotBeNull(); // the same data.pagination object
            envelopePagination.Total.ShouldBe(5);
            envelopePagination.Page.ShouldBe(1);
            envelopePagination.Limit.ShouldBe(50);
            envelopePagination.Pages.ShouldBe(1);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchSourceAccountAsync_maps_the_fields_returned_by_the_sandbox()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Business account fetched successfully",
                    "timestamp": "2026-01-01T00:00:00.000Z",
                    "data": {
                        "account_number": "0000000001",
                        "bank_code": "044",
                        "business": "biz_0001",
                        "id": "src_0001",
                        "status": "enabled",
                        "app": "app_0001",
                        "ready_to_debit": false,
                        "mandate_ids": ["mmc_0001", "mmc_0002"],
                        "created_at": "2026-01-01T00:00:00.000Z",
                        "updated_at": "2026-01-02T00:00:00.000Z"
                    }
                }
                """);

            var response = await client.Disburse.FetchSourceAccountAsync("src_0001");

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("src_0001");
            data.Business.ShouldBe("biz_0001");
            data.App.ShouldBe("app_0001");
            data.MandateIds.ShouldNotBeNull().ShouldBe(new[] { "mmc_0001", "mmc_0002" });
            data.ReadyToDebit.ShouldBe(false);
            data.AccountName.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Fetch a Single Distribution

        [Fact]
        public async Task FetchASingleDistributionAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Transaction retrieved successfully",
                    "timestamp": "2026-02-10T12:40:15.560Z",
                    "data": {
                        "id": "69ab12f5f9caff82e46a80ad",
                        "batch_id": "69ab12f4f9caff82e46a80ab",
                        "reference": "dist_salary_emp_002",
                        "account_number": "2028765432",
                        "bank_code": "058",
                        "amount": 250000,
                        "narration": "monthly salary",
                        "status": "completed",
                        "recipient_email": "employee2@company.com"
                    }
                }
                """);

            var response = await client.Disburse.FetchASingleDistributionAsync(
                "69ab12f4f9caff82e46a80ab", "69ab12f5f9caff82e46a80ad");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe(
                $"{Base}/disbursements/69ab12f4f9caff82e46a80ab/distributions/69ab12f5f9caff82e46a80ad");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.Body.ShouldBeNull();

            response.Message.ShouldBe("Transaction retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("69ab12f5f9caff82e46a80ad");
            data.BatchId.ShouldBe("69ab12f4f9caff82e46a80ab");
            data.Reference.ShouldBe("dist_salary_emp_002");
            data.AccountNumber.ShouldBe("2028765432");
            data.BankCode.ShouldBe("058");
            data.Amount.ShouldBe(250000m);
            data.Narration.ShouldBe("monthly salary");
            data.Status.ShouldBe("completed");
            data.RecipientEmail.ShouldBe("employee2@company.com");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchASingleDistributionAsync_maps_the_fields_returned_by_the_sandbox()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Transaction retrieved successfully",
                    "timestamp": "2026-01-01T00:00:00.000Z",
                    "data": {
                        "id": "dist_0002",
                        "batch_id": "batch_0002",
                        "reference": "ref_0002",
                        "account_number": "0000000002",
                        "bank_code": "058",
                        "amount": 300000,
                        "narration": "Vendor payment",
                        "status": "pending",
                        "recipient_email": null,
                        "session_id": null
                    }
                }
                """);

            var response = await client.Disburse.FetchASingleDistributionAsync("batch_0002", "dist_0002");

            var data = response.Data.ShouldNotBeNull();
            data.Status.ShouldBe("pending");
            data.RecipientEmail.ShouldBeNull();
            data.SessionId.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchASingleDistributionAsync_maps_a_session_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":{"id":"dist_0003","status":"completed","session_id":"000000000000000000000000000001"}}""");

            var response = await client.Disburse.FetchASingleDistributionAsync("batch_0003", "dist_0003");

            var data = response.Data.ShouldNotBeNull();
            data.SessionId.ShouldBe("000000000000000000000000000001");
            data.AdditionalProperties.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Update Distribution In Batch

        [Fact]
        public async Task UpdateDistributionInBatchAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Distribution added successfully",
                    "timestamp": "2026-02-10T13:55:22.480Z",
                    "data": {
                        "status": "successful",
                        "summary": {
                            "valid": 1,
                            "invalid": 0
                        },
                        "valid_accounts": [
                            {
                                "id": "7284Bc5dKLMvIYodeFg9",
                                "bank_code": "033",
                                "account_number": "2028765432",
                                "account_name": "MERCHANT BUSINESS LTD",
                                "beneficiary_id": "69ab2f5e88gb8e2b3c4d5e6f",
                                "email": "payments@merchant.com",
                                "reference": "vendor_update_req_001"
                            }
                        ],
                        "invalid_accounts": []
                    }
                }
                """);

            var response = await client.Disburse.UpdateDistributionInBatchAsync(
                "batch_1",
                "dist_1",
                new UpdateDistributionInBatchRequest
                {
                    RecipientEmail = "updated.email@example.com",
                    BankCode = "058",
                    Narration = "Updated monthly salary",
                    AccountNumber = "0987654321",
                    Amount = 6000000,
                    Reference = "testingdisbursement",
                });

            var request = http.SingleRequest;
            request.Method.ShouldBe(Patch);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements/batch_1/distributions/dist_1");
            ShouldBeAPlainAuthenticatedRequest(request);
            // Mono's sandbox rejects a "distribution" wrapper ("property distribution should not exist"):
            // the fields go at the top level of the body.
            request.ShouldHaveJsonBody("""
                {
                    "recipient_email": "updated.email@example.com",
                    "bank_code": "058",
                    "narration": "Updated monthly salary",
                    "account_number": "0987654321",
                    "amount": 6000000,
                    "reference": "testingdisbursement"
                }
                """);

            response.Message.ShouldBe("Distribution added successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Status.ShouldBe("successful");
            var summary = data.Summary.ShouldNotBeNull();
            summary.Valid.ShouldBe(1);
            summary.Invalid.ShouldBe(0);
            var valid = data.ValidAccounts.ShouldNotBeNull().ShouldHaveSingleItem();
            valid.Id.ShouldBe("7284Bc5dKLMvIYodeFg9");
            valid.BankCode.ShouldBe("033");
            valid.AccountNumber.ShouldBe("2028765432");
            valid.AccountName.ShouldBe("MERCHANT BUSINESS LTD");
            valid.BeneficiaryId.ShouldBe("69ab2f5e88gb8e2b3c4d5e6f");
            valid.Email.ShouldBe("payments@merchant.com");
            valid.Reference.ShouldBe("vendor_update_req_001");
            valid.AdditionalProperties.ShouldBeEmpty();
            data.InvalidAccounts.ShouldNotBeNull().ShouldBeEmpty();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task UpdateDistributionInBatchAsync_sends_only_the_fields_that_are_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);

            await client.Disburse.UpdateDistributionInBatchAsync(
                "batch_1",
                "dist_1",
                new UpdateDistributionInBatchRequest { Amount = 280000, Narration = "Updated narration" });

            http.SingleRequest.ShouldHaveJsonBody("""{"amount":280000,"narration":"Updated narration"}""");
        }

        [Fact]
        public async Task UpdateDistributionInBatchAsync_sends_the_python_golden_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);
            http.EnqueueJson(OkJson);
            http.EnqueueJson(OkJson);

            await client.Disburse.UpdateDistributionInBatchAsync("batch1", "dist1", new UpdateDistributionInBatchRequest
            {
                RecipientEmail = "accounts@example.com",
                BankCode = "058",
                AccountNumber = "0987654321",
                Amount = 6000000,
                Narration = "Updated monthly salary",
                Reference = "salary-0042",
            });
            await client.Disburse.UpdateDistributionInBatchAsync(
                "batch1", "dist1", new UpdateDistributionInBatchRequest { Amount = 6000000 });
            await client.Disburse.UpdateDistributionInBatchAsync(
                "b/1", "d#2", new UpdateDistributionInBatchRequest { Narration = "Haulage fee" });

            http.Requests.Count.ShouldBe(3);
            foreach (var request in http.Requests)
            {
                request.Method.ShouldBe(Patch);
            }

            http.Requests[0].PathAndQuery.ShouldBe($"{Base}/disbursements/batch1/distributions/dist1");
            http.Requests[0].ShouldHaveJsonBody("""
                {"recipient_email": "accounts@example.com", "bank_code": "058", "account_number": "0987654321", "amount": 6000000, "narration": "Updated monthly salary", "reference": "salary-0042"}
                """);
            http.Requests[1].ShouldHaveJsonBody("""{"amount": 6000000}""");
            http.Requests[2].PathAndQuery.ShouldBe($"{Base}/disbursements/b%2F1/distributions/d%232");
            http.Requests[2].ShouldHaveJsonBody("""{"narration": "Haulage fee"}""");
        }

        [Fact]
        public async Task UpdateDistributionInBatchAsync_maps_the_sandbox_reply()
        {
            // Synthetic: the shape Mono's sandbox returns; the inner message was not recorded.
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Distribution updated successfully","data":{"success":true,"message":"Distribution updated successfully"}}""");

            var response = await client.Disburse.UpdateDistributionInBatchAsync(
                "batch1", "dist1", new UpdateDistributionInBatchRequest { Amount = 6000000, Narration = "Updated monthly salary" });

            var data = response.Data.ShouldNotBeNull();
            data.Success.ShouldBe(true);
            data.Message.ShouldBe("Distribution updated successfully");
            data.Status.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Delete Distribution in Batch

        [Fact]
        public async Task DeleteDistributionInBatchAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Distribution deleted successfully",
                    "timestamp": "2026-02-10T13:55:22.480Z",
                    "data": null
                }
                """);

            var response = await client.Disburse.DeleteDistributionInBatchAsync("batch_1", "dist_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Delete);
            request.PathAndQuery.ShouldBe($"{Base}/disbursements/batch_1/distributions/dist_1");
            ShouldBeAPlainAuthenticatedRequest(request);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Distribution deleted successfully");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Batch_lookups_send_the_python_golden_requests()
        {
            var (client, http) = MonoTestClient.Create();
            for (var i = 0; i < 7; i++)
            {
                http.EnqueueJson(OkJson);
            }

            await client.Disburse.FetchAllSourceAccountsAsync();
            await client.Disburse.FetchSourceAccountAsync("686e4d8e");
            await client.Disburse.FetchAllDisbursementsAsync();
            await client.Disburse.FetchADisbursementAsync("69ab1e7c");
            await client.Disburse.FetchAllDistributionsInBatchAsync("batch1");
            await client.Disburse.FetchASingleDistributionAsync("batch1", "dist1");
            await client.Disburse.DeleteDistributionInBatchAsync("batch1", "dist1");

            var expected = new[]
            {
                (HttpMethod.Get, $"{Base}/source-accounts"),
                (HttpMethod.Get, $"{Base}/source-accounts/686e4d8e"),
                (HttpMethod.Get, $"{Base}/disbursements"),
                (HttpMethod.Get, $"{Base}/disbursements/69ab1e7c"),
                (HttpMethod.Get, $"{Base}/disbursements/batch1/distributions"),
                (HttpMethod.Get, $"{Base}/disbursements/batch1/distributions/dist1"),
                (HttpMethod.Delete, $"{Base}/disbursements/batch1/distributions/dist1"),
            };
            http.Requests.Count.ShouldBe(expected.Length);
            for (var i = 0; i < expected.Length; i++)
            {
                http.Requests[i].Method.ShouldBe(expected[i].Item1);
                http.Requests[i].PathAndQuery.ShouldBe(expected[i].Item2);
                http.Requests[i].Body.ShouldBeNull();
            }
        }

        // ---------------------------------------------------------------- Path arguments

        public static TheoryData<string, Func<IMonoClient, string, string, Task>> PathOperations()
        {
            var transition = new TransitionDisbursementRequest { Action = "trigger" };
            var add = new AddDistributionsToBatchRequest
            {
                Distribution = new List<AddDistributionsToBatchDistribution>
                {
                    new() { AccountNumber = "9876543210", BankCode = "058", Amount = 50000, Narration = "vendor settlement", Reference = "vendor_settlement_002" },
                },
            };
            var update = new UpdateDistributionInBatchRequest();
            var status = new UpdateSourceAccountRequest { Action = "enable" };
            return new TheoryData<string, Func<IMonoClient, string, string, Task>>
            {
                { "/source-accounts/{0}", (c, a, _) => c.Disburse.FetchSourceAccountAsync(a) },
                { "/source-accounts/{0}/status", (c, a, _) => c.Disburse.UpdateSourceAccountAsync(a, status) },
                { "/disbursements/{0}", (c, a, _) => c.Disburse.FetchADisbursementAsync(a) },
                { "/disbursements/{0}/transition", (c, a, _) => c.Disburse.TransitionDisbursementAsync(a, transition) },
                { "/disbursements/{0}/distributions", (c, a, _) => c.Disburse.AddDistributionsToBatchAsync(a, add) },
                { "/disbursements/{0}/distributions", (c, a, _) => c.Disburse.FetchAllDistributionsInBatchAsync(a) },
                { "/disbursements/{0}/distributions/{1}", (c, a, b) => c.Disburse.FetchASingleDistributionAsync(a, b) },
                { "/disbursements/{0}/distributions/{1}", (c, a, b) => c.Disburse.UpdateDistributionInBatchAsync(a, b, update) },
                { "/disbursements/{0}/distributions/{1}", (c, a, b) => c.Disburse.DeleteDistributionInBatchAsync(a, b) },
            };
        }

        [Theory]
        [MemberData(nameof(PathOperations))]
        public async Task Path_arguments_are_escaped(string template, Func<IMonoClient, string, string, Task> call)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OkJson);

            await call(client, "a/b c", "d?e#f");

            http.SingleRequest.PathAndQuery.ShouldBe(Base + string.Format(template, "a%2Fb%20c", "d%3Fe%23f"));
        }

        [Theory]
        [MemberData(nameof(PathOperations))]
        public async Task A_missing_first_path_argument_is_rejected(string template, Func<IMonoClient, string, string, Task> call)
        {
            var expected = template.StartsWith("/source-accounts", StringComparison.Ordinal) ? "accountId" : "batchId";
            foreach (var bad in new string?[] { null, "", " ", "..", "." })
            {
                var (client, http) = MonoTestClient.Create();

                var ex = await Should.ThrowAsync<ArgumentException>(() => call(client, bad!, "dist_1"));

                ex.ParamName.ShouldBe(expected);
                http.Requests.ShouldBeEmpty();
            }
        }

        [Theory]
        [MemberData(nameof(PathOperations))]
        public async Task A_missing_distribution_id_is_rejected(string template, Func<IMonoClient, string, string, Task> call)
        {
            if (!template.Contains("{1}"))
            {
                return;
            }

            foreach (var bad in new string?[] { null, "", " ", "..", "." })
            {
                var (client, http) = MonoTestClient.Create();

                var ex = await Should.ThrowAsync<ArgumentException>(() => call(client, "batch_1", bad!));

                ex.ParamName.ShouldBe("distributionId");
                http.Requests.ShouldBeEmpty();
            }
        }

        // ---------------------------------------------------------------- Null request DTOs

        public static TheoryData<Func<IMonoClient, Task>> NullRequestCalls() => new TheoryData<Func<IMonoClient, Task>>
        {
            c => c.Disburse.CreateSourceAccountAsync(null!),
            c => c.Disburse.UpdateSourceAccountAsync("acc_1", null!),
            c => c.Disburse.CreateInstantDisbursementAsync(null!),
            c => c.Disburse.CreateScheduledDisbursementAsync(null!),
            c => c.Disburse.TransitionDisbursementAsync("batch_1", null!),
            c => c.Disburse.AddDistributionsToBatchAsync("batch_1", null!),
            c => c.Disburse.UpdateDistributionInBatchAsync("batch_1", "dist_1", null!),
        };

        [Theory]
        [MemberData(nameof(NullRequestCalls))]
        public async Task A_null_request_is_rejected(Func<IMonoClient, Task> call)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => call(client));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---------------------------------------------------------------- Errors and no-retry

        public static TheoryData<Func<IMonoClient, Task>> AllCalls() => new TheoryData<Func<IMonoClient, Task>>
        {
            c => c.Disburse.CreateSourceAccountAsync(CompleteSourceAccount()),
            c => c.Disburse.FetchAllSourceAccountsAsync(),
            c => c.Disburse.FetchSourceAccountAsync("acc_1"),
            c => c.Disburse.UpdateSourceAccountAsync("acc_1", new UpdateSourceAccountRequest { Action = "enable" }),
            c => c.Disburse.CreateInstantDisbursementAsync(CompleteInstantDisbursement()),
            c => c.Disburse.CreateScheduledDisbursementAsync(CompleteScheduledDisbursement()),
            c => c.Disburse.FetchAllDisbursementsAsync(),
            c => c.Disburse.FetchADisbursementAsync("batch_1"),
            c => c.Disburse.TransitionDisbursementAsync("batch_1", new TransitionDisbursementRequest { Action = "cancel" }),
            c => c.Disburse.AddDistributionsToBatchAsync("batch_1", CompleteAddDistributions()),
            c => c.Disburse.FetchAllDistributionsInBatchAsync("batch_1"),
            c => c.Disburse.FetchASingleDistributionAsync("batch_1", "dist_1"),
            c => c.Disburse.UpdateDistributionInBatchAsync("batch_1", "dist_1", new UpdateDistributionInBatchRequest()),
            c => c.Disburse.DeleteDistributionInBatchAsync("batch_1", "dist_1"),
        };

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task The_documented_400_is_surfaced_as_a_MonoApiException(Func<IMonoClient, Task> call)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(ErrorJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoApiException>(() => call(client));

            ex.ApiMessage.ShouldBe("Error message");
            ex.Status.ShouldBe("failed");
            http.Requests.Count.ShouldBe(1);
        }

        [Theory]
        [MemberData(nameof(AllCalls))]
        public async Task A_server_error_is_never_retried(Func<IMonoClient, Task> call)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Internal server error","data":null}""", HttpStatusCode.InternalServerError);

            await Should.ThrowAsync<MonoApiException>(() => call(client));

            http.Requests.Count.ShouldBe(1);
        }

        [Fact]
        public async Task A_transport_failure_while_creating_a_disbursement_is_never_retried()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueException(new HttpRequestException("connection reset"));

            await Should.ThrowAsync<Exception>(() =>
                client.Disburse.CreateInstantDisbursementAsync(CompleteInstantDisbursement()));

            http.Requests.Count.ShouldBe(1);
        }

        [Fact]
        public void Create_requests_default_the_documented_type()
        {
            new CreateInstantDisbursementRequest().Type.ShouldBe("instant");
            new CreateScheduledDisbursementRequest().Type.ShouldBe("scheduled");
        }
    }
}
