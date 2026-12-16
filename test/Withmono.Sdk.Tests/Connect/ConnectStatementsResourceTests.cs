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
    public class ConnectStatementsResourceTests
    {
        // "JSON Output" example from https://docs.mono.co/api/bank-data/bank-statement, with the docs' JSON typos
        // fixed (a trailing comma after the last item and a missing comma before "meta").
        private const string StatementsJsonOutput = """
            {
                "status": "successful",
                "message": "Transactions retrieved successfully",
                "timestamp": "2024-07-10T10:16:13.453Z",
                "data": [
                    {
                        "id": "664f080293b88c7cb32d227f",
                        "type": "debit",
                        "amount": 20000,
                        "narration": "AirtimeALATMTN2347062625859 348232666852",
                        "balance": null,
                        "date": "2024-05-23T09:43:32.267Z",
                        "category": null
                    },
                    {
                        "id": "664f080293b88c7cb32d2280",
                        "type": "credit",
                        "amount": 20000,
                        "narration": "ALAT NIP TRANSFER TO GLOBUS BANK-Mono-txd_7kt6nuk",
                        "balance": null,
                        "date": "2024-05-14T12:07:45.767Z",
                        "category": null
                    }
                ],
                "meta": {
                    "count": 2
                }
            }
            """;

        // "PDF Output" example (HTTP 201) from the same page.
        private const string StatementsPdfOutput = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "data": {
                    "id": "2ojHeRva4Bfk9vvIuCuO",
                    "status": "BUILDING",
                    "path": "https://api.withmono.com/statements/0XmnvkiJZ8dWOYQOF6tM.pdf"
                }
            }
            """;

        // Example from https://docs.mono.co/api/bank-data/poll-pdf-status
        private const string PollPdfStatusJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "data": {
                    "id": "2ojHeRva4Bfk9vvIuCuO",
                    "status": "BUILT",
                    "path": "https://api.withmono.com/statements/0XmnvkiJZ8dWOYQOF6tM.pdf"
                }
            }
            """;

        [Fact]
        public async Task StatementsAsync_sends_the_documented_request_and_maps_the_json_output()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(StatementsJsonOutput);

            var response = await client.Connect.Statements.StatementsAsync("acc_1", new StatementsQuery { Period = "last12months" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/statement?period=last12months");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Transactions retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Pdf.ShouldBeNull();
            var transactions = data.Transactions.ShouldNotBeNull();
            transactions.Count.ShouldBe(2);
            transactions[0].Id.ShouldBe("664f080293b88c7cb32d227f");
            transactions[0].Type.ShouldBe("debit");
            transactions[0].Amount.ShouldBe(20000m);
            transactions[0].Narration.ShouldBe("AirtimeALATMTN2347062625859 348232666852");
            transactions[0].Balance.ShouldBeNull();
            transactions[0].Date.ShouldBe("2024-05-23T09:43:32.267Z");
            transactions[0].Category.ShouldBeNull();
            transactions[0].AdditionalProperties.ShouldBeEmpty();
            transactions[1].Id.ShouldBe("664f080293b88c7cb32d2280");
            transactions[1].Type.ShouldBe("credit");
            response.Json.ShouldNotBeNull().SelectToken("meta.count")!.Value<int>().ShouldBe(2);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task StatementsAsync_sends_every_query_parameter_and_maps_the_pdf_output()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(StatementsPdfOutput, HttpStatusCode.Created);

            var response = await client.Connect.Statements.StatementsAsync(
                "acc_1", new StatementsQuery { Period = "last6months", Output = "PDF", Format = "v2" });

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/accounts/acc_1/statement?period=last6months&output=PDF&format=v2");

            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Transactions.ShouldBeNull();
            var pdf = data.Pdf.ShouldNotBeNull();
            pdf.Id.ShouldBe("2ojHeRva4Bfk9vvIuCuO");
            pdf.Status.ShouldBe("BUILDING");
            pdf.Path.ShouldBe("https://api.withmono.com/statements/0XmnvkiJZ8dWOYQOF6tM.pdf");
            pdf.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task StatementsAsync_maps_a_statement_array_wrapped_in_an_object()
        {
            // The shape described by the statements guide's field table (data.statement, data.count, ...).
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {"status":"successful","message":"ok","data":{"count":1,"requested_length":30,"available_length":12,
                 "statement":[{"id":"t1","type":"credit","amount":500,"narration":"n","date":"2024-01-07T00:00:00.000Z"}]}}
                """);

            var response = await client.Connect.Statements.StatementsAsync("acc_1", new StatementsQuery { Period = "last1months" });

            var data = response.Data.ShouldNotBeNull();
            data.Pdf.ShouldBeNull();
            data.Transactions.ShouldNotBeNull().ShouldHaveSingleItem().Amount.ShouldBe(500m);
            data.AdditionalProperties["count"].Value<int>().ShouldBe(1);
            data.AdditionalProperties["requested_length"].Value<int>().ShouldBe(30);
            data.AdditionalProperties.ContainsKey("statement").ShouldBeFalse();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task StatementsAsync_does_not_throw_on_unexpected_or_missing_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":"soon"}""");
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");
            http.EnqueueJson("""{"status":"successful","message":"ok","data":[{"id":"t1","amount":"not a number"}]}""");
            var query = new StatementsQuery { Period = "last1months" };

            var unexpected = await client.Connect.Statements.StatementsAsync("acc_1", query);
            unexpected.Data.ShouldBeNull();
            unexpected.DeserializationWarnings.ShouldNotBeEmpty();
            unexpected.Json.ShouldNotBeNull()["data"]!.Value<string>().ShouldBe("soon");

            var missing = await client.Connect.Statements.StatementsAsync("acc_1", query);
            missing.Data.ShouldBeNull();
            missing.DeserializationWarnings.ShouldBeEmpty();

            var badField = await client.Connect.Statements.StatementsAsync("acc_1", query);
            var item = badField.Data.ShouldNotBeNull().Transactions.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Id.ShouldBe("t1");
            item.Amount.ShouldBeNull();
            badField.DeserializationWarnings.ShouldNotBeEmpty();
        }

        [Fact]
        public async Task StatementsAsync_supports_realtime()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                StatementsJsonOutput,
                HttpStatusCode.OK,
                ("x-has-new-data", "true"), ("x-job-id", "job_2"), ("x-job-status", "processing"));

            var response = await client.Connect.Statements.StatementsAsync(
                "acc_1", new StatementsQuery { Period = "last1months" }, new RequestOptions { Realtime = true });

            http.SingleRequest.Header("x-realtime").ShouldBe("true");
            response.HasNewData.ShouldBe(true);
            response.JobId.ShouldBe("job_2");
            response.JobStatus.ShouldBe("processing");
        }

        [Fact]
        public async Task StatementsAsync_surfaces_the_documented_empty_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("{}", HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Connect.Statements.StatementsAsync("acc_1", new StatementsQuery { Period = "last12months" }));

            ex.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            http.SingleRequest.PathAndQuery.ShouldBe("/v2/accounts/acc_1/statement?period=last12months");
        }

        [Fact]
        public async Task PollPdfStatusAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(PollPdfStatusJson);

            var response = await client.Connect.Statements.PollPdfStatusAsync("acc_1", "2ojHeRva4Bfk9vvIuCuO");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/acc_1/statement/jobs/2ojHeRva4Bfk9vvIuCuO");
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("2ojHeRva4Bfk9vvIuCuO");
            data.Status.ShouldBe("BUILT");
            data.Path.ShouldBe("https://api.withmono.com/statements/0XmnvkiJZ8dWOYQOF6tM.pdf");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task Operations_reject_missing_arguments(string? value)
        {
            var (client, http) = MonoTestClient.Create();
            var statements = client.Connect.Statements;

            (await Should.ThrowAsync<ArgumentException>(() => statements.StatementsAsync(value!, new StatementsQuery()))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => statements.PollPdfStatusAsync(value!, "job_1"))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => statements.PollPdfStatusAsync("acc_1", value!))).ParamName.ShouldBe("jobId");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task StatementsAsync_sends_the_python_golden_requests()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(StatementsJsonOutput)
                .EnqueueJson(StatementsJsonOutput)
                .EnqueueJson(StatementsPdfOutput, HttpStatusCode.Created);
            const string AccountId = "65c4c03aa66a95b572cb5a86";

            await client.Connect.Statements.StatementsAsync(
                AccountId, new StatementsQuery { Period = "last12months", Format = "v2" }, new RequestOptions { Realtime = true });
            await client.Connect.Statements.StatementsAsync(AccountId, new StatementsQuery { Period = "last6months" });
            var pdf = await client.Connect.Statements.StatementsAsync(
                AccountId, new StatementsQuery { Period = "last3months", Output = "PDF" });

            http.Requests.Count.ShouldBe(3);
            http.Requests.ShouldAllBe(r => r.Method == HttpMethod.Get && r.Body == null);
            http.Requests[0].PathAndQuery.ShouldBe($"/v2/accounts/{AccountId}/statement?period=last12months&format=v2");
            http.Requests[0].Header("x-realtime").ShouldBe("true");
            http.Requests[1].PathAndQuery.ShouldBe($"/v2/accounts/{AccountId}/statement?period=last6months");
            http.Requests[1].Header("x-realtime").ShouldBeNull();
            http.Requests[2].PathAndQuery.ShouldBe($"/v2/accounts/{AccountId}/statement?period=last3months&output=PDF");
            http.Requests[2].Header("x-realtime").ShouldBeNull();

            pdf.StatusCode.ShouldBe(HttpStatusCode.Created);
            var job = pdf.Data.ShouldNotBeNull().Pdf.ShouldNotBeNull();
            job.Id.ShouldBe("2ojHeRva4Bfk9vvIuCuO");
            job.Status.ShouldBe("BUILDING");
            job.Path.ShouldBe("https://api.withmono.com/statements/0XmnvkiJZ8dWOYQOF6tM.pdf");
        }

        [Fact]
        public async Task StatementsAsync_rejects_a_missing_required_field()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Connect.Statements.StatementsAsync("acc_1", new StatementsQuery { Period = null, Output = "PDF" }));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("query");
            ex.Message.ShouldStartWith("period is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task StatementsAsync_rejects_a_null_query()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Statements.StatementsAsync("acc_1", null!));

            ex.ParamName.ShouldBe("query");
            http.Requests.ShouldBeEmpty();
        }
    }
}
