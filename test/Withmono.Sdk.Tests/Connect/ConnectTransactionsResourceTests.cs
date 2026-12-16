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
    public class ConnectTransactionsResourceTests
    {
        // Example from https://docs.mono.co/api/bank-data/credits (the docs' "..." placeholder item removed).
        private const string CreditsJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2025-07-23T07:17:24.840Z",
                "data": {
                    "total": 2227366732,
                    "history": [
                        {
                            "period": "05-2025",
                            "amount": 362410000
                        },
                        {
                            "period": "04-2025",
                            "amount": 836872489
                        },
                        {
                            "period": "03-2025",
                            "amount": 568895599
                        }
                    ]
                }
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/debits (the docs' "..." placeholder item removed).
        private const string DebitsJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2025-07-23T11:27:53.978Z",
                "data": {
                    "total": 1688105103,
                    "history": [
                        {
                            "period": "05-2025",
                            "amount": 562543755
                        },
                        {
                            "period": "04-2025",
                            "amount": 627561487
                        }
                    ]
               }
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/transactions (the docs' trailing comma removed).
        private const string TransactionsJson = """
            {
                "status": "successful",
                "message": "Transaction retrieved successfully",
                "timestamp": "2024-04-12T06:18:17.117Z",
                "data": [
                    {
                        "id": "66141bbff58d2687e7d91234",
                        "narration": "PG00001",
                        "amount": 500,
                        "type": "debit",
                        "balance": 1500,
                        "date": "2023-12-14T00:02:00.500Z",
                        "category": "unknown"
                    },
                    {
                        "id": "66141bbff58d2687e7d91235",
                        "narration": "0000132312091322123456789012345 NIP TRANSFER",
                        "amount": 1000,
                        "type": "debit",
                        "balance": 2000,
                        "date": "2023-12-09T13:23:00.100Z",
                        "category": "bank_charges"
                    }
                ],
                "meta": {
                    "total": 307,
                    "page": 1,
                    "previous": null,
                    "next": "https://api.withmono.com/v2/66141b98aaa34e17e8cfdb76/transactions?page=2"
                }
            }
            """;

        [Fact]
        public async Task CreditsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreditsJson);

            var response = await client.Connect.Transactions.CreditsAsync("acc_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/credits");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Total.ShouldBe(2227366732m);
            var history = data.History.ShouldNotBeNull();
            history.Count.ShouldBe(3);
            history[0].Period.ShouldBe("05-2025");
            history[0].Amount.ShouldBe(362410000m);
            history[2].Period.ShouldBe("03-2025");
            history[2].Amount.ShouldBe(568895599m);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task DebitsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DebitsJson);

            var response = await client.Connect.Transactions.DebitsAsync("acc_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/debits");
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Total.ShouldBe(1688105103m);
            var history = data.History.ShouldNotBeNull();
            history.Count.ShouldBe(2);
            history[1].Period.ShouldBe("04-2025");
            history[1].Amount.ShouldBe(627561487m);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TransactionsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            var response = await client.Connect.Transactions.TransactionsAsync("acc_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/transactions");
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Transaction retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Count.ShouldBe(2);
            data[0].Id.ShouldBe("66141bbff58d2687e7d91234");
            data[0].Narration.ShouldBe("PG00001");
            data[0].Amount.ShouldBe(500m);
            data[0].Type.ShouldBe("debit");
            data[0].Balance.ShouldBe(1500m);
            data[0].Date.ShouldBe("2023-12-14T00:02:00.500Z");
            data[0].Category.ShouldBe("unknown");
            data[0].AdditionalProperties.ShouldBeEmpty();
            data[1].Id.ShouldBe("66141bbff58d2687e7d91235");
            data[1].Category.ShouldBe("bank_charges");
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(307);
            pagination.Page.ShouldBe(1);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("https://api.withmono.com/v2/66141b98aaa34e17e8cfdb76/transactions?page=2");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TransactionsAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Connect.Transactions.TransactionsAsync("acc_1", new TransactionsQuery
            {
                Start = "01-10-2020",
                End = "07-10-2020",
                Narration = "Uber",
                Type = "debit",
                Paginate = false,
                Limit = 20,
                Page = 2,
            });

            http.SingleRequest.PathAndQuery.ShouldBe(
                "/v2/accounts/acc_1/transactions?start=01-10-2020&end=07-10-2020&narration=Uber&type=debit&paginate=false&limit=20&page=2");
        }

        [Fact]
        public async Task TransactionsAsync_sends_the_python_golden_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Connect.Transactions.TransactionsAsync(
                "65c4c03aa66a95b572cb5a86",
                new TransactionsQuery
                {
                    Start = "01-10-2020",
                    End = "07-10-2020",
                    Narration = "Uber",
                    Type = "debit",
                    Paginate = false,
                    Limit = 50,
                },
                new RequestOptions { Realtime = true });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe(
                "/v2/accounts/65c4c03aa66a95b572cb5a86/transactions?start=01-10-2020&end=07-10-2020&narration=Uber&type=debit&paginate=false&limit=50");
            request.Header("x-realtime").ShouldBe("true");
            request.Body.ShouldBeNull();
        }

        [Fact]
        public async Task TransactionsAsync_sends_no_query_and_no_realtime_without_arguments()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Connect.Transactions.TransactionsAsync("65c4c03aa66a95b572cb5a86");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/65c4c03aa66a95b572cb5a86/transactions");
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();
        }

        [Theory]
        [InlineData("no options")]
        [InlineData("extra limit")]
        [InlineData("null extra end")]
        public async Task TransactionsAsync_rejects_start_without_end(string variant)
        {
            var (client, http) = MonoTestClient.Create();
            RequestOptions? options = null;
            if (variant == "extra limit")
            {
                options = new RequestOptions();
                options.QueryParameters["limit"] = "5";
            }
            else if (variant == "null extra end")
            {
                options = new RequestOptions();
                options.QueryParameters["end"] = null!;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Transactions.TransactionsAsync(
                "acc_1", new TransactionsQuery { Start = "01-10-2020" }, options));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("query");
            ex.Message.ShouldStartWith("transactions is missing end (required when start is given)");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null, "07-10-2020", null, null, "/v2/accounts/acc_1/transactions?end=07-10-2020")]
        [InlineData("01-10-2020", "07-10-2020", null, null, "/v2/accounts/acc_1/transactions?start=01-10-2020&end=07-10-2020")]
        [InlineData("01-10-2020", null, "07-10-2020", null, "/v2/accounts/acc_1/transactions?start=01-10-2020&end=07-10-2020")]
        [InlineData(null, null, null, "01-10-2020", "/v2/accounts/acc_1/transactions?start=01-10-2020")]
        public async Task TransactionsAsync_accepts_the_python_date_combinations(
            string? start, string? end, string? extraEnd, string? extraStart, string expectedPathAndQuery)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);
            var options = new RequestOptions();
            if (extraEnd != null)
            {
                options.QueryParameters["end"] = extraEnd;
            }

            if (extraStart != null)
            {
                options.QueryParameters["start"] = extraStart;
            }

            await client.Connect.Transactions.TransactionsAsync(
                "acc_1", new TransactionsQuery { Start = start, End = end }, options);

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe(expectedPathAndQuery);
        }

        [Fact]
        public async Task TransactionsAsync_sends_only_the_page_when_only_the_page_is_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Connect.Transactions.TransactionsAsync("acc_1", new TransactionsQuery { Page = 3 });

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/accounts/acc_1/transactions?page=3");
        }

        [Fact]
        public async Task TransactionsAsync_supports_realtime()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                TransactionsJson,
                HttpStatusCode.OK,
                ("x-has-new-data", "false"), ("x-job-id", "job_9"), ("x-job-status", "finished"));

            var response = await client.Connect.Transactions.TransactionsAsync("acc_1", options: new RequestOptions { Realtime = true });

            http.SingleRequest.Header("x-realtime").ShouldBe("true");
            response.HasNewData.ShouldBe(false);
            response.JobId.ShouldBe("job_9");
            response.JobStatus.ShouldBe("finished");
        }

        [Fact]
        public async Task TransactionsAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"This account does not exist.","data":null}""", HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Connect.Transactions.TransactionsAsync("missing"));

            ex.ApiMessage.ShouldBe("This account does not exist.");
        }

        [Fact]
        public async Task CreditsAsync_surfaces_the_documented_empty_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("{}", HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Connect.Transactions.CreditsAsync("acc_1"));

            ex.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task Operations_reject_a_missing_account_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();
            var transactions = client.Connect.Transactions;

            (await Should.ThrowAsync<ArgumentException>(() => transactions.CreditsAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => transactions.DebitsAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => transactions.TransactionsAsync(id!))).ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }
    }
}
