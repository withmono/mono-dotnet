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
        // Shaped like Mono's sandbox reply to Enrichment Records for a categorisation job (data is the job with its
        // transactions in "jobData", not the list of records the docs show); all values are synthetic.
        private const string EnrichmentRecordsCategorisationJson = """
            {
                "status": "successful",
                "message": "Successfully processed sandbox transaction categorisation",
                "timestamp": "2026-01-02T03:04:05.678Z",
                "data": {
                    "jobId": "job_cat_1",
                    "jobStatus": "successful",
                    "jobData": [
                        { "type": "debit", "narration": "TEST TRANSFER TO PAYEE ONE", "category": "transfer" },
                        { "type": "debit", "narration": "TEST VAT ON TRANSFER", "category": "bank_charge" },
                        { "type": "credit", "narration": "TEST MONTH SALARY", "category": "salary" }
                    ]
                }
            }
            """;

        // Shaped like Mono's sandbox reply for a metadata job (the same layout as the metadata upload reply);
        // all values are synthetic.
        private const string EnrichmentRecordsMetadataJson = """
            {
                "status": "successful",
                "message": "Successfully processed sandbox transaction metadata",
                "timestamp": "2026-01-02T03:04:05.678Z",
                "data": {
                    "jobId": "job_meta_1",
                    "jobStatus": "successful",
                    "jobData": [
                        {
                            "type": "debit",
                            "narration": "TEST TRANSFER REF:000111 TO PAYEE ONE",
                            "metadata": {
                                "category": "transfer",
                                "channel": "NIP",
                                "payee": "PAYEE ONE",
                                "payment_method": "TRANSFER",
                                "ref_num": "REF:000111",
                                "payment_processor": "N/A",
                                "location": "N/A",
                                "reason": "N/A"
                            }
                        }
                    ]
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

        // Shaped like Mono's sandbox reply to Transaction Metadata (Upload): the job finished at once and carries its
        // transactions in "jobData"; all values are synthetic.
        private const string TransactionMetadataUploadSandboxJson = """
            {
                "status": "successful",
                "message": "Successfully processed sandbox transaction metadata",
                "timestamp": "2026-01-02T03:04:05.678Z",
                "data": {
                    "jobId": "job_meta_2",
                    "jobStatus": "successful",
                    "jobData": [
                        {
                            "type": "debit",
                            "narration": "TEST AIRTIME PURCHASE",
                            "metadata": {
                                "category": "phone_internet",
                                "channel": "N/A",
                                "payee": "N/A",
                                "payment_method": "N/A",
                                "ref_num": "N/A",
                                "payment_processor": "N/A",
                                "location": "N/A",
                                "reason": "AIRTIME"
                            }
                        },
                        {
                            "type": "credit",
                            "narration": "TEST SALARY CREDIT",
                            "metadata": {
                                "category": "salary",
                                "channel": "N/A",
                                "payee": "N/A",
                                "payment_method": "N/A",
                                "ref_num": "N/A",
                                "payment_processor": "N/A",
                                "location": "N/A",
                                "reason": "N/A"
                            }
                        }
                    ]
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

        // Shaped like Mono's sandbox reply to Transaction Categorisation Records: "app" is an object and the
        // transactions have no "id". The second record has a string "app" as the docs show. All values are synthetic.
        private const string TransactionCategorisationRecordsSandboxJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2026-01-02T03:04:05.000Z",
                "data": [
                    {
                        "transactions": [
                            { "type": "debit", "narration": "TEST TRANSFER TO PAYEE", "category": "transfer" },
                            { "type": "credit", "narration": "TEST MONTHLY SALARY", "category": "salary" }
                        ],
                        "app": {},
                        "created_at": "2026-01-02T03:04:05.000Z",
                        "updated_at": "2026-01-02T03:04:05.000Z"
                    },
                    {
                        "transactions": [
                            { "type": "debit", "narration": "TEST BANK CHARGE", "category": "bank_charges" }
                        ],
                        "app": "app_0001",
                        "created_at": "2026-01-01T03:04:05.000Z",
                        "updated_at": "2026-01-01T03:04:05.000Z"
                    }
                ]
            }
            """;

        // Shaped like Mono's sandbox reply to Transaction Metadata Records: "app" is an object and the transactions
        // have no "id". The second record has a string "app" as the docs show. All values are synthetic.
        private const string TransactionMetadataRecordsSandboxJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2026-01-02T03:04:05.000Z",
                "data": [
                    {
                        "transactions": [
                            {
                                "type": "debit",
                                "narration": "TEST AIRTIME PURCHASE",
                                "metadata": {
                                    "category": "phone_internet",
                                    "channel": "N/A",
                                    "payee": "N/A",
                                    "payment_method": "N/A",
                                    "ref_num": "N/A",
                                    "payment_processor": "N/A",
                                    "location": "N/A",
                                    "reason": "AIRTIME"
                                }
                            }
                        ],
                        "app": {},
                        "created_at": "2026-01-02T03:04:05.000Z",
                        "updated_at": "2026-01-02T03:04:05.000Z"
                    },
                    {
                        "transactions": [],
                        "app": "app_0001",
                        "created_at": "2026-01-01T03:04:05.000Z",
                        "updated_at": "2026-01-01T03:04:05.000Z"
                    }
                ]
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
            data.JobData.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---- Enrichment Records ----

        [Fact]
        public async Task EnrichmentRecordsAsync_sends_the_documented_request_and_maps_a_categorisation_job()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(EnrichmentRecordsCategorisationJson);

            var response = await client.Connect.Enrichment.EnrichmentRecordsAsync("job_cat_1");

            ShouldBeBodylessRequest(http.SingleRequest, HttpMethod.Get, "/v2/enrichments/record/job_cat_1");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Successfully processed sandbox transaction categorisation");
            response.Pagination.ShouldBeNull();
            var data = response.Data.ShouldNotBeNull();
            data.JobId.ShouldBe("job_cat_1");
            data.JobStatus.ShouldBe("successful");
            data.AdditionalProperties.ShouldBeEmpty();
            var transactions = data.JobData.ShouldNotBeNull();
            transactions.Count.ShouldBe(3);
            transactions[0].Id.ShouldBeNull();
            transactions[0].Type.ShouldBe("debit");
            transactions[0].Narration.ShouldBe("TEST TRANSFER TO PAYEE ONE");
            transactions[0].Category.ShouldBe("transfer");
            transactions[0].Metadata.ShouldBeNull();
            transactions[0].AdditionalProperties.ShouldBeEmpty();
            transactions[1].Category.ShouldBe("bank_charge");
            transactions[2].Type.ShouldBe("credit");
            transactions[2].Category.ShouldBe("salary");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task EnrichmentRecordsAsync_maps_a_metadata_job()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(EnrichmentRecordsMetadataJson);

            var response = await client.Connect.Enrichment.EnrichmentRecordsAsync("job_meta_1");

            var data = response.Data.ShouldNotBeNull();
            data.JobId.ShouldBe("job_meta_1");
            data.JobStatus.ShouldBe("successful");
            var transaction = data.JobData.ShouldNotBeNull().ShouldHaveSingleItem();
            transaction.Type.ShouldBe("debit");
            transaction.Narration.ShouldBe("TEST TRANSFER REF:000111 TO PAYEE ONE");
            transaction.Category.ShouldBeNull();
            var metadata = transaction.Metadata.ShouldNotBeNull();
            metadata.Category.ShouldBe("transfer");
            metadata.Channel.ShouldBe("NIP");
            metadata.Payee.ShouldBe("PAYEE ONE");
            metadata.PaymentMethod.ShouldBe("TRANSFER");
            metadata.RefNum.ShouldBe("REF:000111");
            metadata.PaymentProcessor.ShouldBe("N/A");
            metadata.Location.ShouldBe("N/A");
            metadata.Reason.ShouldBe("N/A");
            metadata.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task EnrichmentRecordsAsync_reports_a_warning_for_the_documented_list_shape()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Data retrieved successfully","data":[{"insights":{"account":"acc_1"}}]}""");

            var response = await client.Connect.Enrichment.EnrichmentRecordsAsync("job_1");

            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldNotBeNull().ShouldNotBeEmpty();
            response.Json.ShouldNotBeNull()["data"].ShouldBeOfType<JArray>();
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
            item.App.ShouldNotBeNull().Value<string>().ShouldBe("65f1890bf39b56b");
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

        [Fact]
        public async Task TransactionCategorisationRecordsAsync_maps_the_sandbox_reply_with_an_object_app()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionCategorisationRecordsSandboxJson);

            var response = await client.Connect.Enrichment.TransactionCategorisationRecordsAsync();

            response.DeserializationWarnings.ShouldBeEmpty();
            var items = response.Data.ShouldNotBeNull();
            items.Count.ShouldBe(2);
            items[0].App.ShouldBeOfType<JObject>().Count.ShouldBe(0);
            items[0].CreatedAt.ShouldBe("2026-01-02T03:04:05.000Z");
            items[0].AdditionalProperties.ShouldBeEmpty();
            var transactions = items[0].Transactions.ShouldNotBeNull();
            transactions.Count.ShouldBe(2);
            transactions[0].Id.ShouldBeNull();
            transactions[0].Type.ShouldBe("debit");
            transactions[0].Narration.ShouldBe("TEST TRANSFER TO PAYEE");
            transactions[0].Category.ShouldBe("transfer");
            transactions[0].AdditionalProperties.ShouldBeEmpty();
            transactions[1].Category.ShouldBe("salary");
            items[1].App.ShouldNotBeNull().Value<string>().ShouldBe("app_0001");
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
            body.ShouldContain("name=\"transactions\"; filename=\"transactions.csv\"");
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
            item.App.ShouldNotBeNull().Value<string>().ShouldBe("620fbe5f8b16");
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

        [Fact]
        public async Task TransactionMetadataRecordsAsync_maps_the_sandbox_reply_with_an_object_app()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionMetadataRecordsSandboxJson);

            var response = await client.Connect.Enrichment.TransactionMetadataRecordsAsync();

            response.DeserializationWarnings.ShouldBeEmpty();
            var items = response.Data.ShouldNotBeNull();
            items.Count.ShouldBe(2);
            items[0].App.ShouldBeOfType<JObject>().Count.ShouldBe(0);
            items[0].UpdatedAt.ShouldBe("2026-01-02T03:04:05.000Z");
            items[0].AdditionalProperties.ShouldBeEmpty();
            var transaction = items[0].Transactions.ShouldNotBeNull().ShouldHaveSingleItem();
            transaction.Id.ShouldBeNull();
            transaction.Type.ShouldBe("debit");
            transaction.Narration.ShouldBe("TEST AIRTIME PURCHASE");
            transaction.AdditionalProperties.ShouldBeEmpty();
            var metadata = transaction.Metadata.ShouldNotBeNull();
            metadata.Category.ShouldBe("phone_internet");
            metadata.Reason.ShouldBe("AIRTIME");
            metadata.AdditionalProperties.ShouldBeEmpty();
            items[1].App.ShouldNotBeNull().Value<string>().ShouldBe("app_0001");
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
            body.ShouldContain("name=\"transactions\"; filename=\"transactions.csv\"");
            body.ShouldContain("Content-Type: text/csv");
            body.ShouldContain("1,debit,VIA GTWORLD ZAKAT");

            ShouldBeJob(
                response,
                "673c588f98d8df63d99341cf",
                "Transaction metadata is currently being processed, you will receive a webhook when all transactions are ready");
        }

        [Fact]
        public async Task TransactionMetadataUploadAsync_maps_the_job_data_of_a_finished_job()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionMetadataUploadSandboxJson);

            var response = await client.Connect.Enrichment.TransactionMetadataUploadAsync(CsvFile());

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.JobId.ShouldBe("job_meta_2");
            data.JobStatus.ShouldBe("successful");
            data.AdditionalProperties.ShouldBeEmpty();
            var transactions = data.JobData.ShouldNotBeNull();
            transactions.Count.ShouldBe(2);
            transactions[0].Type.ShouldBe("debit");
            transactions[0].Narration.ShouldBe("TEST AIRTIME PURCHASE");
            transactions[0].Metadata.ShouldNotBeNull().Category.ShouldBe("phone_internet");
            transactions[0].Metadata!.Reason.ShouldBe("AIRTIME");
            transactions[0].AdditionalProperties.ShouldBeEmpty();
            transactions[1].Type.ShouldBe("credit");
            transactions[1].Metadata.ShouldNotBeNull().Category.ShouldBe("salary");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TransactionCategorisationUploadAsync_maps_the_job_data_of_a_finished_job()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Successfully processed sandbox transaction categorisation","data":{"jobId":"job_cat_2","jobStatus":"successful","jobData":[{"type":"debit","narration":"TEST TRANSFER","category":"transfer"}]}}""");

            var response = await client.Connect.Enrichment.TransactionCategorisationUploadAsync(CsvFile());

            var data = response.Data.ShouldNotBeNull();
            data.JobId.ShouldBe("job_cat_2");
            data.JobStatus.ShouldBe("successful");
            var transaction = data.JobData.ShouldNotBeNull().ShouldHaveSingleItem();
            transaction.Type.ShouldBe("debit");
            transaction.Narration.ShouldBe("TEST TRANSFER");
            transaction.Category.ShouldBe("transfer");
            response.DeserializationWarnings.ShouldBeEmpty();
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

        // ---- page query on the records operations ----

        public static TheoryData<string, Func<IMonoClient, int?, Task>> RecordsOperations() => new()
        {
            {
                "/v2/enrichments/record/job_1",
                (c, page) => c.Connect.Enrichment.EnrichmentRecordsAsync("job_1", page == null ? null : new EnrichmentRecordsQuery { Page = page })
            },
            {
                "/v2/enrichments/acc_1/statement-insights/records",
                (c, page) => c.Connect.Enrichment.StatementInsightsRecordsAsync("acc_1", page == null ? null : new StatementInsightsRecordsQuery { Page = page })
            },
            {
                "/v1/enrichments/transaction-categorisation/records",
                (c, page) => c.Connect.Enrichment.TransactionCategorisationRecordsAsync(page == null ? null : new TransactionCategorisationRecordsQuery { Page = page })
            },
            {
                "/v1/enrichments/transaction-metadata/records",
                (c, page) => c.Connect.Enrichment.TransactionMetadataRecordsAsync(page == null ? null : new TransactionMetadataRecordsQuery { Page = page })
            },
        };

        [Theory]
        [MemberData(nameof(RecordsOperations))]
        public async Task Records_operations_send_page_only_when_set(string path, Func<IMonoClient, int?, Task> call)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");

            await call(client, 3);
            await call(client, null);

            http.Requests.Count.ShouldBe(2);
            ShouldBeBodylessRequest(http.Requests[0], HttpMethod.Get, path + "?page=3");
            ShouldBeBodylessRequest(http.Requests[1], HttpMethod.Get, path);
        }

        [Fact]
        public async Task Records_operations_omit_page_when_the_query_has_no_page()
        {
            var (client, http) = MonoTestClient.Create();
            for (var i = 0; i < 4; i++)
            {
                http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");
            }

            await client.Connect.Enrichment.EnrichmentRecordsAsync("job_1", new EnrichmentRecordsQuery());
            await client.Connect.Enrichment.StatementInsightsRecordsAsync("acc_1", new StatementInsightsRecordsQuery());
            await client.Connect.Enrichment.TransactionCategorisationRecordsAsync(new TransactionCategorisationRecordsQuery());
            await client.Connect.Enrichment.TransactionMetadataRecordsAsync(new TransactionMetadataRecordsQuery());

            http.Requests.Count.ShouldBe(4);
            http.Requests.ShouldAllBe(r => r.Uri.Query == string.Empty);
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
