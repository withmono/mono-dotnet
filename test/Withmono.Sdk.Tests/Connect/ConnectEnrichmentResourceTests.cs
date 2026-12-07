using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Connect;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Connect
{
    public class ConnectEnrichmentResourceTests
    {
        // https://docs.mono.co/api/bank-data/enrichment/enrichment-records
        // The docs' example is not valid JSON: it elides values ("{...}", "[...]") and has a stray closing brace
        // after "activity_insights". This is the same example with the elisions replaced by small values and
        // the stray brace removed (transaction_details, inflow, outflow and recurring_transactions inside insights).
        private const string EnrichmentRecordsInsightsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2024-05-31T10:33:30.819Z",
                "data": [
                    {
                        "insights": {
                            "account": "6656ee88b4385629bf9f7954",
                            "start_date": "2023-05-26T15:25:00.400Z",
                            "end_date": "2024-05-13T22:08:00.400Z",
                            "transaction_length": 353,
                            "transaction_count": 280,
                            "balance_after_expense": -341689,
                            "account_summary": { "opening_balance": 1000 },
                            "activity_insights": { "rare_findings": {} },
                            "transaction_details": {
                                "highest_debits": [ { "amount": 500 } ],
                                "highest_credits": []
                            },
                            "inflow": {
                                "all_transaction": {
                                    "average_per_month": {
                                        "last_12_months": 14917354.92,
                                        "since_first_transaction": 14967424.92
                                    },
                                    "monthly_sum": []
                                },
                                "repeat_transactions": {
                                    "average_per_month": {
                                        "last_12_months": 12893885.83,
                                        "since_first_transaction": 12893885.83
                                    },
                                    "monthly_sum": []
                                }
                            },
                            "outflow": {
                                "all_transaction": {
                                    "average_per_month": {
                                        "last_12_months": 3386899.9299999997,
                                        "since_first_transaction": 3393621.26
                                    },
                                    "monthly_sum": []
                                },
                                "repeat_transactions": {
                                    "average_per_month": {
                                        "last_12_months": 947893.2499999999,
                                        "since_first_transaction": 957968.25
                                    },
                                    "monthly_sum": []
                                }
                            },
                            "recurring_transactions": []
                        },
                        "app": "620fbe59d908a616311f8b16",
                        "created_at": "2024-05-29T09:23:11.421Z",
                        "updated_at": "2024-05-29T09:23:11.576Z"
                    }
                ],
                "meta": {
                    "total": 1,
                    "pages": 1,
                    "previous": null,
                    "next": null
                }
            }
            """;

        // Enrichment Records for an uploaded categorisation job, from the transaction categorisation guide,
        // with one transaction in the shape of the transaction metadata guide added.
        private const string EnrichmentRecordsTransactionsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2024-06-06T08:39:52.380Z",
                "data": [
                    {
                        "transactions": [
                            {
                                "id": "1",
                                "type": "debit",
                                "narration": "VIA GTWORLD ZAKAT",
                                "category": "personal_transfer"
                            },
                            {
                                "id": "3",
                                "type": "debit",
                                "narration": "000002 vat on nip transfer for 000000001 via gtworld",
                                "metadata": {
                                    "category": "bank_charge",
                                    "channel": "N/A",
                                    "payee": "N/A",
                                    "payment_method": "N/A",
                                    "ref_num": "N/A",
                                    "payment_processor": "N/A",
                                    "location": "N/A",
                                    "reason": "vat"
                                }
                            }
                        ],
                        "app": "65f1890bf39b56b",
                        "created_at": "2024-06-06T08:26:35.788Z",
                        "updated_at": "2024-06-06T08:26:35.995Z"
                    }
                ],
                "meta": {
                    "total": 3,
                    "pages": 1,
                    "previous": null,
                    "next": null
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/enrichment/job-tracker
        private const string JobTrackerJson = """
            {
                "status": "successful",
                "message": "Job is still processing",
                "timestamp": "2024-11-25T09:17:28.347Z",
                "data": {
                    "id": "6744409ff821e2afdea4c749",
                    "job_status": "processing",
                    "name": "jobs.enrichment.statement_insights",
                    "type": "statement_insights",
                    "account": "67405d074b87be75af8f8358"
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/enrichment/statement-insights
        private const string StatementInsightsJson = """
            {
                "status": "processing",
                "message": "Statement insights is currently being processed, you will receive a webhook when insight is ready",
                "timestamp": "2024-11-19T10:34:37.535Z",
                "data": {
                    "jobId": "673c69bd98d8df63d9934de8",
                    "jobStatus": "processing"
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/enrichment/transaction-categorisation
        private const string TransactionCategorisationJson = """
            {
                "status": "processing",
                "message": "Categorisation is currently being processed, you will receive a webhook when all transactions have been categorised",
                "timestamp": "2024-11-15T13:28:33.665Z",
                "data": {
                    "jobId": "67374c81bc5d5f97f526bbc6",
                    "jobStatus": "processing"
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/enrichment/transaction-categorisation-upload
        private const string TransactionCategorisationUploadJson = """
            {
                "status": "processing",
                "message": "Categorisation is currently being processed, you will receive a webhook when all transactions have been categorised",
                "timestamp": "2024-11-19T07:51:44.641Z",
                "data": {
                    "jobId": "673c439098d8df63d99335b9",
                    "jobStatus": "processing"
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/enrichment/transaction-metadata
        private const string TransactionMetadataJson = """
            {
                "status": "processing",
                "message": "Transaction metadata is currently being processed, you will receive a webhook when all transactions have been categorised",
                "timestamp": "2024-11-19T09:01:46.727Z",
                "data": {
                    "jobId": "673c53fa98d8df63d993361f",
                    "jobStatus": "processing"
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/enrichment/transaction-metadata-upload
        private const string TransactionMetadataUploadJson = """
            {
                "status": "processing",
                "message": "Transaction metadata is currently being processed, you will receive a webhook when all transactions are ready",
                "timestamp": "2024-11-19T09:21:19.750Z",
                "data": {
                    "jobId": "673c588f98d8df63d99341cf",
                    "jobStatus": "processing"
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/enrichment/transaction-categorisation-records
        private const string TransactionCategorisationRecordsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2024-06-06T08:39:52.380Z",
                "data": [
                    {
                        "transactions": [
                            {
                                "id": "1",
                                "type": "debit",
                                "narration": "via gtworld zakat ref:2522303281113 from hassan to khadijah",
                                "category": "transfer"
                            },
                            {
                                "id": "2",
                                "type": "debit",
                                "narration": "0000130074892117 via gtworld to barakat anuoluwapo shuaib /53.75/ref:gw252239760023032812",
                                "category": "transfer"
                            },
                            {
                                "id": "3",
                                "type": "debit",
                                "narration": "0000132308595410 vat on nip transfer for 00001323048595410 via gtworld txd_s-directpay demo to mono(relentless labsref:gw252239767000000002002303201456",
                                "category": "bank_charge"
                            },
                            {
                                "id": "4",
                                "type": "credit",
                                "narration": "000023230308214|mono settlement for 29/03/2023|mono_tech-po_n7ewf9dd8azphoxj||mono settlement ref:0000005053208214",
                                "category": "transfer"
                            },
                            {
                                "id": "5",
                                "type": "credit",
                                "narration": "1100062303209366201|currency exchange 10890.74 at the rate of 960 for 1 balancebrass technologies inc|0026609366201||paystack ref:11000626609366201",
                                "category": "transfer"
                            }
                        ],
                        "app": "65f1890bf39b56b",
                        "created_at": "2024-06-06T08:26:35.788Z",
                        "updated_at": "2024-06-06T08:26:35.995Z"
                    }
                ],
                "meta": {
                    "total": 3,
                    "pages": 1,
                    "previous": null,
                    "next": null
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/enrichment/transaction-metadata-records
        // Shortened to the first, third and fourth transactions; the docs' trailing comma after the record
        // (not valid JSON) is removed.
        private const string TransactionMetadataRecordsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2024-06-06T09:39:11.101Z",
                "data": [
                    {
                        "transactions": [
                            {
                                "id": "1",
                                "type": "debit",
                                "narration": "via gtworld zakat ref:2522397603281113 from hassan to sanni",
                                "metadata": {
                                    "category": "transfer",
                                    "channel": "N/A",
                                    "payee": "sanni",
                                    "payment_method": "N/A",
                                    "ref_num": "N/A",
                                    "payment_processor": "N/A",
                                    "location": "N/A",
                                    "reason": "N/A"
                                }
                            },
                            {
                                "id": "3",
                                "type": "debit",
                                "narration": "000002 vat on nip transfer for 000000001 via gtworld",
                                "metadata": {
                                    "category": "bank_charge",
                                    "channel": "N/A",
                                    "payee": "N/A",
                                    "payment_method": "N/A",
                                    "ref_num": "N/A",
                                    "payment_processor": "N/A",
                                    "location": "N/A",
                                    "reason": "vat"
                                }
                            },
                            {
                                "id": "4",
                                "type": "credit",
                                "narration": "222|mono settlement for 12/12/2021|mono_tech-543||mono settlement ref:333",
                                "metadata": {
                                    "category": "transfer",
                                    "channel": "N/A",
                                    "payee": "N/A",
                                    "payment_method": "N/A",
                                    "ref_num": "N/A",
                                    "payment_processor": "N/A",
                                    "location": "N/A",
                                    "reason": "N/A"
                                }
                            }
                        ],
                        "app": "620fbe5f8b16",
                        "created_at": "2024-06-03T14:53:25.592Z",
                        "updated_at": "2024-06-03T14:53:26.030Z"
                    }
                ],
                "meta": {
                    "total": 3,
                    "pages": 1,
                    "previous": null,
                    "next": null
                }
            }
            """;

        private const string NoWebhookJson = """
            {
                "status": "failed",
                "message": "No webhook found for app",
                "timestamp": "2024-05-21T10:38:02.376Z",
                "data": null
            }
            """;

        private const string NoFileJson = """
            {
                "status": "failed",
                "message": "No file uploaded",
                "timestamp": "2024-05-21T10:38:02.376Z",
                "data": null
            }
            """;

        private const string Csv = "Id,Type,Narration\n1,debit,VIA GTWORLD ZAKAT\n";

        private static MonoFile CsvFile() => MonoFile.FromBytes(Encoding.UTF8.GetBytes(Csv), "transactions.csv", "text/csv");

        private static void ShouldBeBodylessRequest(RecordedRequest request, HttpMethod method, string pathAndQuery)
        {
            request.Method.ShouldBe(method);
            request.PathAndQuery.ShouldBe(pathAndQuery);
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBeNull();
            request.Header("x-realtime").ShouldBeNull();
            (request.Body ?? string.Empty).ShouldBeEmpty();
        }

        private static void ShouldBeJob(MonoResponse<ConnectEnrichmentJobData> response, string jobId, string message)
        {
            response.Status.ShouldBe("processing");
            response.Message.ShouldBe(message);
            var data = response.Data.ShouldNotBeNull();
            data.JobId.ShouldBe(jobId);
            data.JobStatus.ShouldBe("processing");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---- Enrichment Records ----

        [Fact]
        public async Task EnrichmentRecordsAsync_sends_the_documented_request_and_maps_statement_insights()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(EnrichmentRecordsInsightsJson);

            var response = await client.Connect.Enrichment.EnrichmentRecordsAsync("673c69bd98d8df63d9934de8");

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Get, "/v2/enrichments/record/673c69bd98d8df63d9934de8");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(1);
            pagination.Pages.ShouldBe(1);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBeNull();

            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.App.ShouldBe("620fbe59d908a616311f8b16");
            item.CreatedAt.ShouldBe("2024-05-29T09:23:11.421Z");
            item.UpdatedAt.ShouldBe("2024-05-29T09:23:11.576Z");
            item.Transactions.ShouldBeNull();
            item.AdditionalProperties.ShouldBeEmpty();

            var insights = item.Insights.ShouldNotBeNull();
            insights.Account.ShouldBe("6656ee88b4385629bf9f7954");
            insights.StartDate.ShouldBe("2023-05-26T15:25:00.400Z");
            insights.EndDate.ShouldBe("2024-05-13T22:08:00.400Z");
            insights.TransactionLength.ShouldBe(353);
            insights.TransactionCount.ShouldBe(280);
            insights.BalanceAfterExpense.ShouldBe(-341689m);
            insights.AccountSummary.ShouldNotBeNull()["opening_balance"]!.Value<int>().ShouldBe(1000);
            insights.ActivityInsights.ShouldNotBeNull()["rare_findings"].ShouldBeOfType<JObject>();
            var details = insights.TransactionDetails.ShouldNotBeNull();
            details.HighestDebits.ShouldBeOfType<JArray>().Count.ShouldBe(1);
            details.HighestCredits.ShouldBeOfType<JArray>().ShouldBeEmpty();
            var inflow = insights.Inflow.ShouldNotBeNull();
            inflow.AllTransaction.ShouldNotBeNull().AveragePerMonth.ShouldNotBeNull().Last12Months.ShouldBe(14917354.92m);
            inflow.AllTransaction.AveragePerMonth!.SinceFirstTransaction.ShouldBe(14967424.92m);
            inflow.AllTransaction.MonthlySum.ShouldBeOfType<JArray>();
            inflow.RepeatTransactions.ShouldNotBeNull().AveragePerMonth.ShouldNotBeNull().Last12Months.ShouldBe(12893885.83m);
            inflow.RepeatTransactions.AveragePerMonth!.SinceFirstTransaction.ShouldBe(12893885.83m);
            var outflow = insights.Outflow.ShouldNotBeNull();
            outflow.AllTransaction.ShouldNotBeNull().AveragePerMonth.ShouldNotBeNull().Last12Months.ShouldBe(3386899.9299999997m);
            outflow.AllTransaction.AveragePerMonth!.SinceFirstTransaction.ShouldBe(3393621.26m);
            outflow.RepeatTransactions.ShouldNotBeNull().AveragePerMonth.ShouldNotBeNull().Last12Months.ShouldBe(947893.2499999999m);
            outflow.RepeatTransactions.AveragePerMonth!.SinceFirstTransaction.ShouldBe(957968.25m);
            insights.RecurringTransactions.ShouldBeOfType<JArray>();
            insights.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task EnrichmentRecordsAsync_maps_categorised_and_metadata_transactions()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(EnrichmentRecordsTransactionsJson);

            var response = await client.Connect.Enrichment.EnrichmentRecordsAsync("job_1");

            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Insights.ShouldBeNull();
            item.App.ShouldBe("65f1890bf39b56b");
            var transactions = item.Transactions.ShouldNotBeNull();
            transactions.Count.ShouldBe(2);
            transactions[0].Id.ShouldBe("1");
            transactions[0].Type.ShouldBe("debit");
            transactions[0].Narration.ShouldBe("VIA GTWORLD ZAKAT");
            transactions[0].Category.ShouldBe("personal_transfer");
            transactions[0].Metadata.ShouldBeNull();
            transactions[1].Category.ShouldBeNull();
            var metadata = transactions[1].Metadata.ShouldNotBeNull();
            metadata.Category.ShouldBe("bank_charge");
            metadata.Reason.ShouldBe("vat");
            response.Pagination.ShouldNotBeNull().Total.ShouldBe(3);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task EnrichmentRecordsAsync_surfaces_the_documented_401()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NoWebhookJson, HttpStatusCode.Unauthorized);

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(
                () => client.Connect.Enrichment.EnrichmentRecordsAsync("job_1"));

            ex.ApiMessage.ShouldBe("No webhook found for app");
            ex.Status.ShouldBe("failed");
        }

        // ---- Job Tracker ----

        [Fact]
        public async Task JobTrackerAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(JobTrackerJson);

            var response = await client.Connect.Enrichment.JobTrackerAsync("6744409ff821e2afdea4c749");

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Get, "/v2/accounts/jobs/6744409ff821e2afdea4c749");
            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Job is still processing");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("6744409ff821e2afdea4c749");
            data.JobStatus.ShouldBe("processing");
            data.Name.ShouldBe("jobs.enrichment.statement_insights");
            data.Type.ShouldBe("statement_insights");
            data.Account.ShouldBe("67405d074b87be75af8f8358");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---- Statement Insights ----

        [Fact]
        public async Task StatementInsightsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(StatementInsightsJson);

            var response = await client.Connect.Enrichment.StatementInsightsAsync("67405d074b87be75af8f8358");

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Get, "/v2/accounts/67405d074b87be75af8f8358/statement/insights");
            ShouldBeJob(
                response,
                "673c69bd98d8df63d9934de8",
                "Statement insights is currently being processed, you will receive a webhook when insight is ready");
        }

        [Fact]
        public async Task StatementInsightsAsync_surfaces_the_documented_401()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NoWebhookJson, HttpStatusCode.Unauthorized);

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(
                () => client.Connect.Enrichment.StatementInsightsAsync("acc_1"));

            ex.ApiMessage.ShouldBe("No webhook found for app");
        }

        // ---- Statement Insights Records (no reference page) ----

        [Fact]
        public async Task StatementInsightsRecordsAsync_sends_the_mapped_request_and_returns_raw_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Data retrieved successfully","data":[{"insights":{"account":"acc_1"}}],"meta":{"total":1,"pages":1,"previous":null,"next":null}}""");

            var response = await client.Connect.Enrichment.StatementInsightsRecordsAsync("acc_1");

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Get, "/v2/enrichments/acc_1/statement-insights/records");
            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldBeOfType<JArray>();
            data[0]["insights"]!["account"]!.Value<string>().ShouldBe("acc_1");
            response.Pagination.ShouldNotBeNull().Total.ShouldBe(1);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---- Transaction Categorisation ----

        [Fact]
        public async Task TransactionCategorisationAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionCategorisationJson);

            var response = await client.Connect.Enrichment.TransactionCategorisationAsync("673c62d9a31bfc41da06c21c");

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Post, "/v2/accounts/673c62d9a31bfc41da06c21c/transactions/categorise");
            ShouldBeJob(
                response,
                "67374c81bc5d5f97f526bbc6",
                "Categorisation is currently being processed, you will receive a webhook when all transactions have been categorised");
        }

        [Fact]
        public async Task TransactionCategorisationAsync_surfaces_the_documented_401()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NoWebhookJson, HttpStatusCode.Unauthorized);

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(
                () => client.Connect.Enrichment.TransactionCategorisationAsync("acc_1"));

            ex.ApiMessage.ShouldBe("No webhook found for app");
        }

        // ---- Transaction Categorisation Records ----

        [Fact]
        public async Task TransactionCategorisationRecordsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionCategorisationRecordsJson);

            var response = await client.Connect.Enrichment.TransactionCategorisationRecordsAsync();

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Get, "/v1/enrichments/transaction-categorisation/records");
            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(3);
            pagination.Pages.ShouldBe(1);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBeNull();

            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.App.ShouldBe("65f1890bf39b56b");
            item.CreatedAt.ShouldBe("2024-06-06T08:26:35.788Z");
            item.UpdatedAt.ShouldBe("2024-06-06T08:26:35.995Z");
            item.AdditionalProperties.ShouldBeEmpty();
            var transactions = item.Transactions.ShouldNotBeNull();
            transactions.Count.ShouldBe(5);
            transactions[0].Id.ShouldBe("1");
            transactions[0].Type.ShouldBe("debit");
            transactions[0].Narration.ShouldBe("via gtworld zakat ref:2522303281113 from hassan to khadijah");
            transactions[0].Category.ShouldBe("transfer");
            transactions[0].AdditionalProperties.ShouldBeEmpty();
            transactions[2].Category.ShouldBe("bank_charge");
            transactions[3].Id.ShouldBe("4");
            transactions[3].Type.ShouldBe("credit");
            transactions[4].Narration.ShouldNotBeNull().ShouldStartWith("1100062303209366201|currency exchange");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---- Transaction Categorisation (Upload) ----

        [Fact]
        public async Task TransactionCategorisationUploadAsync_sends_the_file_as_multipart_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionCategorisationUploadJson);
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Csv));

            var response = await client.Connect.Enrichment.TransactionCategorisationUploadAsync(
                new MonoFile(stream, "transactions.csv", "text/csv"));

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/enrichments/transaction-categorisation");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("Content-Type").ShouldNotBeNull().ShouldStartWith("multipart/form-data; boundary=");
            var body = request.Body.ShouldNotBeNull();
            body.ShouldContain("name=transactions; filename=transactions.csv");
            body.ShouldContain("Content-Type: text/csv");
            body.ShouldContain("1,debit,VIA GTWORLD ZAKAT");
            stream.CanRead.ShouldBeTrue();

            ShouldBeJob(
                response,
                "673c439098d8df63d99335b9",
                "Categorisation is currently being processed, you will receive a webhook when all transactions have been categorised");
        }

        [Fact]
        public async Task TransactionCategorisationUploadAsync_rejects_a_null_file()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(
                () => client.Connect.Enrichment.TransactionCategorisationUploadAsync(null!));

            ex.ParamName.ShouldBe("file");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TransactionCategorisationUploadAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NoFileJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Connect.Enrichment.TransactionCategorisationUploadAsync(CsvFile()));

            ex.ApiMessage.ShouldBe("No file uploaded");
            ex.Status.ShouldBe("failed");
        }

        // ---- Transaction Metadata ----

        [Fact]
        public async Task TransactionMetadataAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionMetadataJson);

            var response = await client.Connect.Enrichment.TransactionMetadataAsync("673c4115a31bfc41da06c17d");

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Post, "/v2/accounts/673c4115a31bfc41da06c17d/transactions/metadata");
            ShouldBeJob(
                response,
                "673c53fa98d8df63d993361f",
                "Transaction metadata is currently being processed, you will receive a webhook when all transactions have been categorised");
        }

        [Fact]
        public async Task TransactionMetadataAsync_surfaces_the_documented_401()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NoWebhookJson, HttpStatusCode.Unauthorized);

            var ex = await Should.ThrowAsync<MonoAuthenticationException>(
                () => client.Connect.Enrichment.TransactionMetadataAsync("acc_1"));

            ex.ApiMessage.ShouldBe("No webhook found for app");
        }

        // ---- Transaction Metadata Records ----

        [Fact]
        public async Task TransactionMetadataRecordsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionMetadataRecordsJson);

            var response = await client.Connect.Enrichment.TransactionMetadataRecordsAsync();

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Get, "/v1/enrichments/transaction-metadata/records");
            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(3);
            pagination.Pages.ShouldBe(1);

            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.App.ShouldBe("620fbe5f8b16");
            item.CreatedAt.ShouldBe("2024-06-03T14:53:25.592Z");
            item.UpdatedAt.ShouldBe("2024-06-03T14:53:26.030Z");
            item.AdditionalProperties.ShouldBeEmpty();
            var transactions = item.Transactions.ShouldNotBeNull();
            transactions.Count.ShouldBe(3);
            transactions[0].Id.ShouldBe("1");
            transactions[0].Type.ShouldBe("debit");
            transactions[0].Narration.ShouldBe("via gtworld zakat ref:2522397603281113 from hassan to sanni");
            transactions[0].AdditionalProperties.ShouldBeEmpty();
            var first = transactions[0].Metadata.ShouldNotBeNull();
            first.Category.ShouldBe("transfer");
            first.Channel.ShouldBe("N/A");
            first.Payee.ShouldBe("sanni");
            first.PaymentMethod.ShouldBe("N/A");
            first.RefNum.ShouldBe("N/A");
            first.PaymentProcessor.ShouldBe("N/A");
            first.Location.ShouldBe("N/A");
            first.Reason.ShouldBe("N/A");
            first.AdditionalProperties.ShouldBeEmpty();
            var second = transactions[1].Metadata.ShouldNotBeNull();
            second.Category.ShouldBe("bank_charge");
            second.Reason.ShouldBe("vat");
            transactions[2].Type.ShouldBe("credit");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---- Transaction Metadata (Upload) ----

        [Fact]
        public async Task TransactionMetadataUploadAsync_sends_the_file_as_multipart_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionMetadataUploadJson);

            var response = await client.Connect.Enrichment.TransactionMetadataUploadAsync(CsvFile());

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/enrichments/transaction-metadata");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("Content-Type").ShouldNotBeNull().ShouldStartWith("multipart/form-data; boundary=");
            var body = request.Body.ShouldNotBeNull();
            body.ShouldContain("name=transactions; filename=transactions.csv");
            body.ShouldContain("Content-Type: text/csv");
            body.ShouldContain("1,debit,VIA GTWORLD ZAKAT");

            ShouldBeJob(
                response,
                "673c588f98d8df63d99341cf",
                "Transaction metadata is currently being processed, you will receive a webhook when all transactions are ready");
        }

        [Fact]
        public async Task TransactionMetadataUploadAsync_rejects_a_null_file()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(
                () => client.Connect.Enrichment.TransactionMetadataUploadAsync(null!));

            ex.ParamName.ShouldBe("file");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TransactionMetadataUploadAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NoFileJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Connect.Enrichment.TransactionMetadataUploadAsync(CsvFile()));

            ex.ApiMessage.ShouldBe("No file uploaded");
        }

        // ---- Path arguments ----

        public static TheoryData<string, Func<IMonoClient, string, Task>> PathOperations() => new()
        {
            { "jobId", (c, v) => c.Connect.Enrichment.EnrichmentRecordsAsync(v) },
            { "id", (c, v) => c.Connect.Enrichment.JobTrackerAsync(v) },
            { "id", (c, v) => c.Connect.Enrichment.StatementInsightsAsync(v) },
            { "id", (c, v) => c.Connect.Enrichment.StatementInsightsRecordsAsync(v) },
            { "id", (c, v) => c.Connect.Enrichment.TransactionCategorisationAsync(v) },
            { "id", (c, v) => c.Connect.Enrichment.TransactionMetadataAsync(v) },
        };

        [Theory]
        [MemberData(nameof(PathOperations))]
        public async Task Path_arguments_are_required(string paramName, Func<IMonoClient, string, Task> call)
        {
            var (client, http) = MonoTestClient.Create();

            foreach (var value in new string?[] { null, "", " ", ".." })
            {
                var ex = await Should.ThrowAsync<ArgumentException>(() => call(client, value!));
                ex.ParamName.ShouldBe(paramName);
            }

            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [MemberData(nameof(PathOperations))]
        public async Task Path_arguments_are_escaped(string paramName, Func<IMonoClient, string, Task> call)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");

            await call(client, "a/b c");

            paramName.ShouldNotBeNull();
            http.SingleRequest.Uri.AbsolutePath.ShouldContain("/a%2Fb%20c");
            http.SingleRequest.Uri.Query.ShouldBeEmpty();
        }
    }
}
