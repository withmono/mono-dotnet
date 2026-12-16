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
    /// <summary>
    /// The Connect.Accounts operations other than Account Balance (which is covered by
    /// <see cref="ConnectAccountsResourceTests"/>).
    /// </summary>
    public class ConnectAccountsResourceOperationsTests
    {
        private const string NotFoundJson = """
            {
                "status": "failed",
                "message": "This account does not exist.",
                "data": null
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/accounts/credit-worthiness
        private const string CreditWorthinessJson = """
            {
                "status": "successful",
                "message": "The creditworthiness of SAMUEL, OLAMIDE NOMO is currently being processed. Once completed, the data will be sent to your webhook.",
                "timestamp": "2024-03-15T15:14:28.679Z",
                "data": null
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/accounts/details
        private const string AccountDetailsJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2026-01-27T12:30:22.399Z",
                "data": {
                    "account": {
                        "id": "6972325w62ta67u33f88840a",
                        "name": "Samuel Olamide",
                        "account_number": "1234567890",
                        "currency": "NGN",
                        "balance": 73573,
                        "type": "SAVINGS",
                        "bvn": "6115",
                        "institution": {
                            "name": "GTBank",
                            "bank_code": "058",
                            "type": "PERSONAL_BANKING"
                        }
                    },
                    "customer": {
                        "id": "682dd53a74682beb490a0ed4"
                    },
                    "meta": {
                        "data_status": "AVAILABLE",
                        "auth_method": "internet_banking",
                        "retrieved_data": [
                            "identity",
                            "balance",
                            "transactions"
                        ],
                        "ref": "4055877-T"
                    }
                }
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/accounts/get-accounts
        private const string GetCustomerAccountsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2024-04-12T09:55:07.980Z",
                "data": [
                    {
                        "id": "61e54d10073257",
                        "name": "SAMUEL, OLAMIDE NOMO",
                        "account_number": "1100000899",
                        "currency": "NGN",
                        "balance": 35232,
                        "auth_method": "mobile_banking",
                        "status": "AVAILABLE",
                        "bvn": "2200000019",
                        "type": "SAVINGS ACCOUNT",
                        "institution": {
                            "id": "5f2d088287702",
                            "name": "GTBank",
                            "bank_code": "058",
                            "type": "PERSONAL_BANKING"
                        },
                        "customer": {
                            "id": "61e54d41007325b",
                            "name": "SAMUEL, OLAMIDE NOMO"
                        }
                    },
                    {
                        "id": "61e5fe0ee39f7a",
                        "name": "OLAMIDE SAMUEL",
                        "account_number": "780000069",
                        "currency": "NGN",
                        "balance": 365222,
                        "auth_method": "internet_banking",
                        "status": "AVAILABLE",
                        "bvn": "22000000022",
                        "type": "WALLET_ACCOUNT",
                        "institution": {
                            "id": "5f2d088828770d",
                            "name": "Barter",
                            "bank_code": null,
                            "type": "PERSONAL_BANKING"
                        },
                        "customer": {
                            "id": "61e5fa9c9dc6a0150ee2c5a1",
                            "name": "OLAMIDE SAMUEL"
                        }
                    },
                    {
                        "id": "61e6d880105d1",
                        "name": "NOMO OLAMIDE",
                        "account_number": "23000000034",
                        "currency": "NGN",
                        "balance": 3655,
                        "auth_method": "internet_banking",
                        "status": "AVAILABLE",
                        "bvn": "N/A",
                        "type": "WALLET_ACCOUNT",
                        "institution": {
                            "id": "5f2d088828770d",
                            "name": "Barter",
                            "bank_code": null,
                            "type": "PERSONAL_BANKING"
                        },
                        "customer": {
                            "id": "61e69cf0b79e5323d3c335e7",
                            "name": "NOMO OLAMIDE"
                        }
                    }
                ],
                "meta": {
                    "total": 1571,
                    "pages": 158,
                    "previous": null,
                    "next": "https://api.withmono.com/v2/accounts/?page=2"
                }
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/accounts/identity
        private const string AccountIdentityJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2024-05-22T06:38:27.799Z",
                "data": {
                    "full_name": "SAMUEL OLAMIDE NOMO",
                    "bvn": "22000000012",
                    "phone": "08012345678",
                    "gender": "Male",
                    "dob": "1997-08-07",
                    "address_line1": "Ikeja",
                    "state_of_origin": "Ogun State",
                    "lga_of_origin": "Abeokuta South",
                    "marital_status": "Single",
                    "verified": true,
                    "created_at": "2024-05-16T17:05:07.357Z",
                    "updated_at": "2024-05-16T17:05:07.357Z"
                }
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/accounts/income
        private const string IncomeJson = """
            {
                "status": "successful",
                "message": "The income of ${account.name} is currently being  processed, and the data will be sent to you through your webhook",
                "timestamp": "2024-05-21T10:38:02.376Z",
                "data": null
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/accounts/unlink
        private const string UnlinkJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2024-03-15T15:20:27.732Z"
            }
            """;

        // Shaped like Mono's sandbox reply to Income Records (data is a single object, not the list the docs show);
        // all values are synthetic.
        private const string IncomeRecordsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2026-01-02T03:04:05.678Z",
                "data": {
                    "income": {
                        "account": "acc_income_1",
                        "app": "app_1",
                        "business": "biz_1",
                        "account_name": "Test Account Holder",
                        "account_number": "0000000001",
                        "income_summary": {
                            "total_income": 600000,
                            "employer": "Example Employer Ltd"
                        },
                        "income_streams": [
                            {
                                "income_type": "SALARY",
                                "frequency": "MONTHLY",
                                "monthly_average": 3000,
                                "average_income_amount": 3000,
                                "currency": "NGN",
                                "stability": 1,
                                "first_income_date": "2025-01-10",
                                "last_income_date": "2025-09-10",
                                "last_income_amount": 3000,
                                "last_income_description": "test salary credit",
                                "periods_with_income": 1,
                                "number_of_incomes": 1,
                                "number_of_months": 8
                            },
                            {
                                "income_type": "WAGES",
                                "frequency": "VARIABLE",
                                "monthly_average": 1500,
                                "average_income_amount": 1500,
                                "currency": "NGN",
                                "stability": 0.5,
                                "first_income_date": "2025-01-10",
                                "last_income_date": "2025-09-10",
                                "last_income_amount": 1500,
                                "last_income_description": "test freelance credit",
                                "periods_with_income": 1,
                                "number_of_incomes": 1,
                                "number_of_months": 8
                            }
                        ],
                        "income_source_type": "BANK",
                        "first_transaction_date": "2025-01-10",
                        "last_transaction_date": "2025-09-10",
                        "period": "8 months",
                        "number_of_income_streams": 2,
                        "total_income": 600000,
                        "annual_income": 600000,
                        "monthly_income": 3000,
                        "aggregated_monthly_average": 4500,
                        "aggregated_monthly_average_regular": 3000,
                        "aggregated_monthly_average_irregular": 1500,
                        "total_regular_income_amount": 24000,
                        "total_irregular_income_amount": 0
                    },
                    "app": "app_1",
                    "created_at": "2026-01-01T00:00:00.000Z",
                    "updated_at": "2026-01-01T00:00:01.000Z"
                }
            }
            """;

        [Fact]
        public async Task CreditWorthinessAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreditWorthinessJson);

            var response = await client.Connect.Accounts.CreditWorthinessAsync("acc_1", new CreditWorthinessRequest
            {
                Bvn = "12345678901",
                Principal = 30000000,
                InterestRate = 5,
                Term = 12,
                RunCreditCheck = true,
                ExistingLoans = new List<CreditWorthinessExistingLoan>
                {
                    new CreditWorthinessExistingLoan
                    {
                        Tenor = 10,
                        DateOpened = "2023-10-31",
                        ClosedDate = "2024-09-27",
                        Institution = "PROVIDUS BANK PLC",
                        Currency = "NGN",
                        RepaymentAmount = 65408100,
                        OpeningBalance = 1200000000,
                        RepaymentSchedule = new List<IDictionary<string, string>>
                        {
                            new Dictionary<string, string> { ["10-2023"] = "paid", ["11-2023"] = "paid", ["12-2023"] = "failed" },
                        },
                    },
                },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/creditworthiness");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                  "bvn": "12345678901",
                  "principal": 30000000,
                  "interest_rate": 5,
                  "term": 12,
                  "run_credit_check": true,
                  "existing_loans": [
                    {
                       "tenor": 10,
                       "date_opened": "2023-10-31",
                       "closed_date": "2024-09-27",
                       "institution": "PROVIDUS BANK PLC",
                       "currency": "NGN",
                       "repayment_amount": 65408100,
                       "opening_balance": 1200000000,
                       "repayment_schedule": [
                         {
                           "10-2023": "paid",
                           "11-2023": "paid",
                           "12-2023": "failed"
                         }
                      ]
                    }
                  ]
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldNotBeNull().ShouldStartWith("The creditworthiness of SAMUEL, OLAMIDE NOMO is currently being processed.");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreditWorthinessAsync_omits_optional_fields_that_are_not_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreditWorthinessJson);

            await client.Connect.Accounts.CreditWorthinessAsync("acc_1", new CreditWorthinessRequest
            {
                Bvn = "12345678901",
                Principal = 30000000,
                InterestRate = 5.5m,
                Term = 12,
                RunCreditCheck = false,
            });

            http.SingleRequest.ShouldHaveJsonBody(
                """{"bvn":"12345678901","principal":30000000,"interest_rate":5.5,"term":12,"run_credit_check":false}""");
        }

        [Fact]
        public async Task CreditWorthinessAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(
                () => client.Connect.Accounts.CreditWorthinessAsync("missing", NewCreditWorthiness()));

            ex.ApiMessage.ShouldBe("This account does not exist.");
        }

        [Fact]
        public async Task CreditWorthinessAsync_sends_the_python_golden_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreditWorthinessJson);

            await client.Connect.Accounts.CreditWorthinessAsync("65c4c03aa66a95b572cb5a86", new CreditWorthinessRequest
            {
                Bvn = "12345678901",
                Principal = 30000000,
                InterestRate = 5,
                Term = 12,
                RunCreditCheck = false,
                ExistingLoans = new List<CreditWorthinessExistingLoan>
                {
                    new CreditWorthinessExistingLoan
                    {
                        Tenor = 10,
                        DateOpened = "2023-10-31",
                        Institution = "PROVIDUS BANK PLC",
                        ClosedDate = null,
                        RepaymentSchedule = new List<IDictionary<string, string>>
                        {
                            new Dictionary<string, string> { ["10-2023"] = "paid", ["12-2023"] = "failed" },
                        },
                    },
                },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/accounts/65c4c03aa66a95b572cb5a86/creditworthiness");
            request.ShouldHaveJsonBody("""
                {"bvn": "12345678901", "principal": 30000000, "interest_rate": 5, "term": 12, "run_credit_check": false, "existing_loans": [{"tenor": 10, "date_opened": "2023-10-31", "institution": "PROVIDUS BANK PLC", "repayment_schedule": [{"10-2023": "paid", "12-2023": "failed"}]}]}
                """);
        }

        [Fact]
        public async Task CreditWorthinessAsync_sends_a_fractional_term()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreditWorthinessJson).EnqueueJson(CreditWorthinessJson);

            var body = new CreditWorthinessRequest
            {
                Bvn = "1",
                Principal = 100,
                InterestRate = 2.5m,
                Term = 3,
                RunCreditCheck = true,
            };
            await client.Connect.Accounts.CreditWorthinessAsync("acc_1", body);
            body.Term = 1.5m;
            await client.Connect.Accounts.CreditWorthinessAsync("acc_1", body);

            http.Requests.Count.ShouldBe(2);
            http.Requests[0].Method.ShouldBe(HttpMethod.Post);
            http.Requests[0].PathAndQuery.ShouldBe("/v2/accounts/acc_1/creditworthiness");
            http.Requests[0].ShouldHaveJsonBody(
                """{"bvn": "1", "principal": 100, "interest_rate": 2.5, "term": 3, "run_credit_check": true}""");
            http.Requests[0].Body.ShouldNotBeNull().ShouldContain("\"term\":3,");
            http.Requests[1].ShouldHaveJsonBody(
                """{"bvn": "1", "principal": 100, "interest_rate": 2.5, "term": 1.5, "run_credit_check": true}""");
            http.Requests[1].Body.ShouldNotBeNull().ShouldContain("\"term\":1.5");
        }

        [Theory]
        [InlineData("bvn")]
        [InlineData("principal")]
        [InlineData("interest_rate")]
        [InlineData("term")]
        [InlineData("run_credit_check")]
        public async Task CreditWorthinessAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = NewCreditWorthiness();
            switch (wireName)
            {
                case "bvn": body.Bvn = null; break;
                case "principal": body.Principal = null; break;
                case "interest_rate": body.InterestRate = null; break;
                case "term": body.Term = null; break;
                case "run_credit_check": body.RunCreditCheck = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Accounts.CreditWorthinessAsync("acc_1", body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        private static CreditWorthinessRequest NewCreditWorthiness() => new()
        {
            Bvn = "12345678901",
            Principal = 30000000,
            InterestRate = 5,
            Term = 12,
            RunCreditCheck = false,
        };

        [Fact]
        public async Task CreditWorthinessAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Accounts.CreditWorthinessAsync("acc_1", null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task AccountDetailsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AccountDetailsJson);

            var response = await client.Connect.Accounts.AccountDetailsAsync("6972325w62ta67u33f88840a");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/6972325w62ta67u33f88840a");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            var account = data.Account.ShouldNotBeNull();
            account.Id.ShouldBe("6972325w62ta67u33f88840a");
            account.Name.ShouldBe("Samuel Olamide");
            account.AccountNumber.ShouldBe("1234567890");
            account.Currency.ShouldBe("NGN");
            account.Balance.ShouldBe(73573m);
            account.Type.ShouldBe("SAVINGS");
            account.Bvn.ShouldBe("6115");
            var institution = account.Institution.ShouldNotBeNull();
            institution.Id.ShouldBeNull();
            institution.Name.ShouldBe("GTBank");
            institution.BankCode.ShouldBe("058");
            institution.Type.ShouldBe("PERSONAL_BANKING");
            data.Customer.ShouldNotBeNull().Id.ShouldBe("682dd53a74682beb490a0ed4");
            var meta = data.Meta.ShouldNotBeNull();
            meta.DataStatus.ShouldBe("AVAILABLE");
            meta.AuthMethod.ShouldBe("internet_banking");
            meta.RetrievedData.ShouldBe(new[] { "identity", "balance", "transactions" });
            meta.Ref.ShouldBe("4055877-T");
            data.AdditionalProperties.ShouldBeEmpty();
            account.AdditionalProperties.ShouldBeEmpty();
            meta.AdditionalProperties.ShouldBeEmpty();
            response.Pagination.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task AccountDetailsAsync_supports_realtime()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                AccountDetailsJson,
                HttpStatusCode.OK,
                ("x-has-new-data", "true"), ("x-job-id", "job_1"), ("x-job-status", "finished"));

            var response = await client.Connect.Accounts.AccountDetailsAsync("acc_1", new RequestOptions { Realtime = true });

            http.SingleRequest.Header("x-realtime").ShouldBe("true");
            response.HasNewData.ShouldBe(true);
            response.JobId.ShouldBe("job_1");
            response.JobStatus.ShouldBe("finished");
        }

        [Fact]
        public async Task AccountDetailsAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Connect.Accounts.AccountDetailsAsync("missing"));

            ex.ApiMessage.ShouldBe("This account does not exist.");
        }

        [Fact]
        public async Task GetCustomerAccountsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetCustomerAccountsJson);

            var response = await client.Connect.Accounts.GetCustomerAccountsAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Count.ShouldBe(3);
            var first = data[0];
            first.Id.ShouldBe("61e54d10073257");
            first.Name.ShouldBe("SAMUEL, OLAMIDE NOMO");
            first.AccountNumber.ShouldBe("1100000899");
            first.Currency.ShouldBe("NGN");
            first.Balance.ShouldBe(35232m);
            first.AuthMethod.ShouldBe("mobile_banking");
            first.Status.ShouldBe("AVAILABLE");
            first.Bvn.ShouldBe("2200000019");
            first.Type.ShouldBe("SAVINGS ACCOUNT");
            var institution = first.Institution.ShouldNotBeNull();
            institution.Id.ShouldBe("5f2d088287702");
            institution.Name.ShouldBe("GTBank");
            institution.BankCode.ShouldBe("058");
            institution.Type.ShouldBe("PERSONAL_BANKING");
            var customer = first.Customer.ShouldNotBeNull();
            customer.Id.ShouldBe("61e54d41007325b");
            customer.Name.ShouldBe("SAMUEL, OLAMIDE NOMO");
            first.AdditionalProperties.ShouldBeEmpty();
            data[1].Type.ShouldBe("WALLET_ACCOUNT");
            data[1].Institution.ShouldNotBeNull().BankCode.ShouldBeNull();
            data[2].Bvn.ShouldBe("N/A");
            data[2].Balance.ShouldBe(3655m);
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(1571);
            pagination.Pages.ShouldBe(158);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("https://api.withmono.com/v2/accounts/?page=2");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task GetCustomerAccountsAsync_sends_the_page_from_the_query()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetCustomerAccountsJson);
            http.EnqueueJson(GetCustomerAccountsJson);
            http.EnqueueJson(GetCustomerAccountsJson);

            await client.Connect.Accounts.GetCustomerAccountsAsync(new GetCustomerAccountsQuery { Page = 2 });
            await client.Connect.Accounts.GetCustomerAccountsAsync(new GetCustomerAccountsQuery());
            await client.Connect.Accounts.GetCustomerAccountsAsync(options: new RequestOptions { Realtime = false });

            http.Requests[0].PathAndQuery.ShouldBe("/v2/accounts?page=2");
            http.Requests[1].PathAndQuery.ShouldBe("/v2/accounts");
            http.Requests[2].PathAndQuery.ShouldBe("/v2/accounts");
        }

        [Fact]
        public async Task AccountIdentityAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AccountIdentityJson);

            var response = await client.Connect.Accounts.AccountIdentityAsync("acc_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/identity");
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.FullName.ShouldBe("SAMUEL OLAMIDE NOMO");
            data.Email.ShouldBeNull();
            data.Bvn.ShouldBe("22000000012");
            data.Phone.ShouldBe("08012345678");
            data.Gender.ShouldBe("Male");
            data.Dob.ShouldBe("1997-08-07");
            data.AddressLine1.ShouldBe("Ikeja");
            data.StateOfOrigin.ShouldBe("Ogun State");
            data.LgaOfOrigin.ShouldBe("Abeokuta South");
            data.MaritalStatus.ShouldBe("Single");
            data.Verified.ShouldBe(true);
            data.CreatedAt.ShouldBe("2024-05-16T17:05:07.357Z");
            data.UpdatedAt.ShouldBe("2024-05-16T17:05:07.357Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task AccountIdentityAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NotFoundJson, HttpStatusCode.NotFound);

            await Should.ThrowAsync<MonoNotFoundException>(() => client.Connect.Accounts.AccountIdentityAsync("missing"));
        }

        [Fact]
        public async Task IncomeAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(IncomeJson);
            http.EnqueueJson(IncomeJson);

            var response = await client.Connect.Accounts.IncomeAsync("acc_1");
            await client.Connect.Accounts.IncomeAsync("acc_1", new IncomeQuery { Period = "6" });

            var request = http.Requests[0];
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/income");
            request.Body.ShouldBeNull();
            http.Requests[1].PathAndQuery.ShouldBe("/v2/accounts/acc_1/income?period=6");

            response.Status.ShouldBe("successful");
            response.Message.ShouldNotBeNull().ShouldContain("is currently being  processed");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task IncomeAsync_surfaces_the_documented_401()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "subscription plan does not cover endpoint",
                    "timestamp": "2024-06-06T10:54:45.786Z",
                    "data": null
                }
                """,
                HttpStatusCode.Unauthorized);

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(() => client.Connect.Accounts.IncomeAsync("acc_1"));

            ex.ApiMessage.ShouldBe("subscription plan does not cover endpoint");
        }

        [Fact]
        public async Task IncomeRecordsAsync_sends_the_documented_request_and_maps_the_sandbox_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(IncomeRecordsJson);
            http.EnqueueJson(IncomeRecordsJson);

            var response = await client.Connect.Accounts.IncomeRecordsAsync("acc_1");
            await client.Connect.Accounts.IncomeRecordsAsync("acc_1", new IncomeRecordsQuery { Page = 2 });

            var request = http.Requests[0];
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/income-records");
            request.Body.ShouldBeNull();
            http.Requests[1].PathAndQuery.ShouldBe("/v2/accounts/acc_1/income-records?page=2");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.App.ShouldBe("app_1");
            data.CreatedAt.ShouldBe("2026-01-01T00:00:00.000Z");
            data.UpdatedAt.ShouldBe("2026-01-01T00:00:01.000Z");
            data.AdditionalProperties.ShouldBeEmpty();
            var income = data.Income.ShouldNotBeNull();
            income.Account.ShouldBe("acc_income_1");
            income.App.ShouldBe("app_1");
            income.Business.ShouldBe("biz_1");
            income.AccountName.ShouldBe("Test Account Holder");
            income.AccountNumber.ShouldBe("0000000001");
            income.IncomeSummary.ShouldNotBeNull().TotalIncome.ShouldBe(600000m);
            income.IncomeSummary.Employer.ShouldBe("Example Employer Ltd");
            income.IncomeSummary.AdditionalProperties.ShouldBeEmpty();
            income.IncomeSourceType.ShouldBe("BANK");
            income.FirstTransactionDate.ShouldBe("2025-01-10");
            income.LastTransactionDate.ShouldBe("2025-09-10");
            income.Period.ShouldBe("8 months");
            income.NumberOfIncomeStreams.ShouldBe(2);
            income.TotalIncome.ShouldBe(600000m);
            income.AnnualIncome.ShouldBe(600000m);
            income.MonthlyIncome.ShouldBe(3000m);
            income.AggregatedMonthlyAverage.ShouldBe(4500m);
            income.AggregatedMonthlyAverageRegular.ShouldBe(3000m);
            income.AggregatedMonthlyAverageIrregular.ShouldBe(1500m);
            income.TotalRegularIncomeAmount.ShouldBe(24000m);
            income.TotalIrregularIncomeAmount.ShouldBe(0m);
            income.AdditionalProperties.ShouldBeEmpty();
            var streams = income.IncomeStreams.ShouldNotBeNull();
            streams.Count.ShouldBe(2);
            streams[0].IncomeType.ShouldBe("SALARY");
            streams[0].Frequency.ShouldBe("MONTHLY");
            streams[0].MonthlyAverage.ShouldBe(3000m);
            streams[0].AverageIncomeAmount.ShouldBe(3000m);
            streams[0].Currency.ShouldBe("NGN");
            streams[0].Stability.ShouldBe(1m);
            streams[0].FirstIncomeDate.ShouldBe("2025-01-10");
            streams[0].LastIncomeDate.ShouldBe("2025-09-10");
            streams[0].LastIncomeAmount.ShouldBe(3000m);
            streams[0].LastIncomeDescription.ShouldBe("test salary credit");
            streams[0].PeriodsWithIncome.ShouldBe(1);
            streams[0].NumberOfIncomes.ShouldBe(1);
            streams[0].NumberOfMonths.ShouldBe(8);
            streams[0].AdditionalProperties.ShouldBeEmpty();
            streams[1].IncomeType.ShouldBe("WAGES");
            streams[1].Frequency.ShouldBe("VARIABLE");
            streams[1].Stability.ShouldBe(0.5m);
            response.Pagination.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task IncomeRecordsAsync_reports_a_warning_for_the_documented_list_shape()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Data retrieved successfully","data":[{"income":{"account":"acc_1"}}]}""");

            var response = await client.Connect.Accounts.IncomeRecordsAsync("acc_1");

            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldNotBeNull().ShouldNotBeEmpty();
            response.Json.ShouldNotBeNull()["data"].ShouldBeOfType<JArray>();
        }

        [Fact]
        public async Task IncomeRecordsAsync_surfaces_the_documented_401()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "error": "failed",
                    "error_description": "invalid request"
                }
                """,
                HttpStatusCode.Unauthorized);

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(() => client.Connect.Accounts.IncomeRecordsAsync("acc_1"));

            ex.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
            ex.RawBody.ShouldContain("invalid request");
        }

        [Fact]
        public async Task UnlinkAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(UnlinkJson);

            var response = await client.Connect.Accounts.UnlinkAsync("acc_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/unlink");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request was successfully completed");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task UnlinkAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NotFoundJson, HttpStatusCode.NotFound);

            await Should.ThrowAsync<MonoNotFoundException>(() => client.Connect.Accounts.UnlinkAsync("missing"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task Operations_reject_a_missing_account_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();
            var accounts = client.Connect.Accounts;

            (await Should.ThrowAsync<ArgumentException>(() => accounts.CreditWorthinessAsync(id!, new CreditWorthinessRequest()))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => accounts.AccountDetailsAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => accounts.AccountIdentityAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => accounts.IncomeAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => accounts.IncomeRecordsAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => accounts.UnlinkAsync(id!))).ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }
    }
}
