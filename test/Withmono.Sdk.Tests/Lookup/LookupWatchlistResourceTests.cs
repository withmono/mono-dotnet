using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Lookup;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Lookup
{
    // The documented example responses are in LookupWatchlistResourceTests.Examples.cs.
    public partial class LookupWatchlistResourceTests
    {
        // ------------------------------------------------------------------ Submit Screening

        [Fact]
        public async Task SubmitScreeningAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(SubmitScreeningJson);

            var response = await client.Lookup.Watchlist.SubmitScreeningAsync(new SubmitScreeningRequest
            {
                Type = "individual",
                Name = "Amina Kolade",
                DateOfBirth = "1941-08-17",
                Gender = "female",
                Bvn = "22300000000",
                Country = "ng",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/watchlist");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                  "type": "individual",
                  "name": "Amina Kolade",
                  "date_of_birth": "1941-08-17",
                  "gender": "female",
                  "bvn": "22300000000",
                  "country": "ng"
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            response.Timestamp.ShouldBe(new DateTimeOffset(2026, 3, 24, 10, 43, 39, 831, TimeSpan.Zero));
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("aml_scr_16934a4a4ea2bba9a7855b7f3f74714b");
            data.Status.ShouldBe("processing");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task SubmitScreeningAsync_sends_an_entity_screening()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(SubmitScreeningJson);

            await client.Lookup.Watchlist.SubmitScreeningAsync(new SubmitScreeningRequest
            {
                Type = "entity",
                Name = "Rosneft",
                Address = "russia",
                Country = "ru",
            });

            http.SingleRequest.ShouldHaveJsonBody("""{"type":"entity","name":"Rosneft","address":"russia","country":"ru"}""");
        }

        [Fact]
        public async Task SubmitScreeningAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Lookup.Watchlist.SubmitScreeningAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Batch Screening

        [Fact]
        public async Task BatchScreeningAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BatchScreeningJson);

            var response = await client.Lookup.Watchlist.BatchScreeningAsync(new BatchScreeningRequest
            {
                Entries = new List<BatchScreeningEntry>
                {
                    new BatchScreeningEntry
                    {
                        Type = "individual",
                        Name = "Amina Kolade",
                        DateOfBirth = "1941-08-17",
                        Gender = "female",
                        Bvn = "22300000000",
                        Country = "ng",
                    },
                    new BatchScreeningEntry { Type = "entity", Name = "Rosneft", Address = "russia", Country = "ru" },
                },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/watchlist/batch");
            request.ShouldHaveJsonBody("""
                {
                  "entries": [
                    {
                      "type": "individual",
                      "name": "Amina Kolade",
                      "date_of_birth": "1941-08-17",
                      "gender": "female",
                      "bvn": "22300000000",
                      "country": "ng"
                    },
                    {
                      "type": "entity",
                      "name": "Rosneft",
                      "address": "russia",
                      "country": "ru"
                    }
                  ]
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            response.Data.ShouldNotBeNull().ShouldBe(new[]
            {
                "aml_scr_b0226912fed52e6ac9e588ef98bf9231",
                "aml_scr_2f4e0181f655adc9353802e5e0d26b3e",
            });
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task BatchScreeningAsync_surfaces_the_documented_validation_error()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BatchScreeningValidationErrorJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.Watchlist.BatchScreeningAsync(new BatchScreeningRequest { Entries = new List<BatchScreeningEntry>() }));

            http.SingleRequest.ShouldHaveJsonBody("""{"entries":[]}""");
            ex.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            ex.Status.ShouldBe("error");
            ex.ApiMessage.ShouldBe("Invalid payload");
            var json = ex.Json.ShouldNotBeNull();
            json["trace_id"]!.Value<string>().ShouldBe("e50561e1-4478-49ac-ac75-564a90fca818");
            json["errors"]![0]!["field"]!.Value<string>().ShouldBe("entries");
        }

        [Fact]
        public async Task BatchScreeningAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Lookup.Watchlist.BatchScreeningAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ------------------------------------------------------------------ Get Screening Result

        [Fact]
        public async Task GetScreeningResultAsync_sends_the_documented_request_and_maps_a_processing_result()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetScreeningResultProcessingJson);

            var response = await client.Lookup.Watchlist.GetScreeningResultAsync("aml_scr_c957dbe8cc42a663abfadc085d2a8f08");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/lookup/watchlist/aml_scr_c957dbe8cc42a663abfadc085d2a8f08");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Watchlist screening is still processing, please try again later");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("aml_scr_c957dbe8cc42a663abfadc085d2a8f08");
            data.Status.ShouldBe("processing");
            data.Message.ShouldBe("Watchlist screening is still processing, please try again later");
            data.Type.ShouldBeNull();
            data.MatchFound.ShouldBeNull();
            data.Result.ShouldBeNull();
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task GetScreeningResultAsync_maps_a_completed_result()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetScreeningResultCompletedJson);

            var response = await client.Lookup.Watchlist.GetScreeningResultAsync("aml_scr_3f3a3683dec3b895914ad2b6c953a002");

            response.Message.ShouldBe("Request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("aml_scr_3f3a3683dec3b895914ad2b6c953a002");
            data.Status.ShouldBe("completed");
            data.Message.ShouldBeNull();
            data.Type.ShouldBe("individual");
            data.MatchFound.ShouldBe(true);
            data.MatchScore.ShouldBe(97m);
            data.RiskLevel.ShouldBe("medium");
            data.RiskReason.ShouldBe("Match found on Wikidata PEP and ANN PEP Positions with exact match on name and date of birth");
            var breakdown = data.RiskBreakdown.ShouldNotBeNull();
            breakdown.High.ShouldNotBeNull().ShouldBeEmpty();
            breakdown.Medium.ShouldBe(new[] { "wd_peps", "ann_pep_positions" });
            breakdown.Low.ShouldNotBeNull().ShouldBeEmpty();
            data.ReportUrl.ShouldBe("https://api.withmono.com/v2/lookup/watchlist/aml_scr_3f3a3683dec3b895914ad2b6c953a002/report");
            var fields = data.MatchedFields.ShouldNotBeNull();
            fields.Count.ShouldBe(2);
            fields[0].InputField.ShouldBe("name");
            fields[0].InputValue.ShouldBe("Amina Kolade");
            fields[0].MatchedValue.ShouldBe("Amina Kolade");
            fields[0].ConfidenceScore.ShouldBe(100m);
            fields[1].InputField.ShouldBe("date_of_birth");
            fields[1].InputValue.ShouldBe("1941-08-17");
            fields[1].MatchedValue.ShouldBe("1941-08-17");
            fields[1].ConfidenceScore.ShouldBe(100m);
            data.Result.ShouldBeNull();
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task GetScreeningResultAsync_maps_a_detailed_individual_result()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetScreeningResultDetailedIndividualJson);

            var response = await client.Lookup.Watchlist.GetScreeningResultAsync("aml_scr_3f3a3683dec3b895914ad2b6c953a002");

            var data = response.Data.ShouldNotBeNull();
            data.Type.ShouldBe("individual");
            data.MatchScore.ShouldBe(97m);
            var fields = data.MatchedFields.ShouldNotBeNull();
            fields.Count.ShouldBe(4);
            fields[3].InputField.ShouldBe("bvn");
            fields[3].InputValue.ShouldBe("22300000000");

            var result = data.Result.ShouldNotBeNull();
            result.Entity.ShouldBeNull();
            var subject = result.Subject.ShouldNotBeNull();
            subject.Name.ShouldBe("Amina Kolade");
            subject.Aliases.ShouldBe(new[] { "Test Alias", "Another Name" });
            subject.DateOfBirth.ShouldBe("1980-01-15");
            subject.Gender.ShouldBe("female");
            subject.Citizenship.ShouldBe(new[] { "NG", "ng" });
            subject.BirthPlace.ShouldBe("Lagos, Nigeria");
            subject.Classification.ShouldBe("pep");
            subject.Topics.ShouldBe(new[] { "role.pep", "sanction" });
            subject.Notes.ShouldBe("This is a mock screening result for testing purposes");
            var positions = result.Positions.ShouldNotBeNull();
            positions.Count.ShouldBe(2);
            positions[0].Title.ShouldBe("Minister of Finance");
            positions[0].StartDate.ShouldBe("2020");
            positions[0].EndDate.ShouldBe("2024");
            positions[0].Status.ShouldBe("ended");
            positions[1].Title.ShouldBe("Senator");
            result.Education.ShouldBe(new[] { "University of Lagos" });
            var source = result.Source.ShouldNotBeNull();
            source.Datasets.ShouldBe(new[] { "wd_peps", "ann_pep_positions", "pep_database", "NIBSS" });
            source.ConfidenceScore.ShouldBe(97m);
            source.MatchedOn.ShouldBe(new[] { "name", "gender", "country", "bvn" });
            source.FirstSeen.ShouldBe("2020-01-01T00:00:00Z");
            source.LastSeen.ShouldBe("2024-01-01T00:00:00Z");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task GetScreeningResultAsync_maps_a_detailed_entity_result()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetScreeningResultDetailedEntityJson);

            var response = await client.Lookup.Watchlist.GetScreeningResultAsync("aml_scr_3f1210b7979cee4529961d50c1abff1c");

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("aml_scr_3f1210b7979cee4529961d50c1abff1c");
            data.Type.ShouldBe("entity");
            data.MatchFound.ShouldBe(true);
            data.MatchScore.ShouldBe(100m);
            data.RiskLevel.ShouldBe("high");
            data.RiskReason.ShouldBe("Match found on OFAC SDN with exact match on name");
            data.RiskBreakdown.ShouldNotBeNull().High.ShouldBe(new[] { "ofac_sdn" });
            data.MatchedFields.ShouldNotBeNull().ShouldHaveSingleItem().InputValue.ShouldBe("Rosneft");

            var result = data.Result.ShouldNotBeNull();
            result.Subject.ShouldBeNull();
            result.Positions.ShouldBeNull();
            result.Education.ShouldBeNull();
            var entity = result.Entity.ShouldNotBeNull();
            entity.Name.ShouldBe("Rosneft");
            entity.Aliases.ShouldBe(new[] { "Mock Corp", "MC Ltd" });
            entity.UniqueEntityIds.ShouldBe(new[] { "MOCK-ENT-001" });
            entity.Country.ShouldBe("NG");
            entity.Address.ShouldBe("123 Test Street, Lagos, Nigeria");
            entity.IncorporationDate.ShouldBe("2010-05-20");
            entity.Topics.ShouldBe(new[] { "sanction", "debarred" });
            entity.Classification.ShouldBe("LegalEntity");
            var source = result.Source.ShouldNotBeNull();
            source.Datasets.ShouldBe(new[] { "ofac_sdn", "un_sanctions" });
            source.ConfidenceScore.ShouldBe(100m);
            source.MatchedOn.ShouldBe(new[] { "name" });
            source.FirstSeen.ShouldBe("2018-06-15T00:00:00Z");
            source.LastSeen.ShouldBe("2024-01-01T00:00:00Z");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        // ------------------------------------------------------------------ Get Audit Log

        [Fact]
        public async Task GetAuditLogAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetAuditLogJson);

            var response = await client.Lookup.Watchlist.GetAuditLogAsync("aml_scr_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/lookup/watchlist/aml_scr_1/audit-log");
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            var events = response.Data.ShouldNotBeNull().Events.ShouldNotBeNull();
            events.Count.ShouldBe(2);
            events[0].Event.ShouldBe("mono.events.watchlist.screening_created");
            events[0].Timestamp.ShouldBe("2026-03-24T10:44:58.073Z");
            events[0].Data.ShouldNotBeNull().Title.ShouldBe("Screening created");
            events[0].Data!.Description.ShouldBe("User created a screening");
            events[1].Event.ShouldBe("mono.events.watchlist.match_found");
            events[1].Timestamp.ShouldBe("2026-03-24T10:44:58.156Z");
            events[1].Data.ShouldNotBeNull().Title.ShouldBe("Match found");
            events[1].Data!.Description.ShouldBe("Screening attempt found a match");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task GetAuditLogAsync_maps_the_attempt_id_of_the_sandbox_reply()
        {
            // Shaped like a reply recorded from Mono's sandbox (values are synthetic).
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                  "status": "successful",
                  "message": "Request completed successfully",
                  "timestamp": "2026-01-02T03:04:10.000Z",
                  "data": {
                    "events": [
                      {
                        "event": "mono.events.watchlist.screening_created",
                        "timestamp": "2026-01-02T03:04:05.000Z",
                        "data": { "title": "Screening created", "description": "User created a screening" }
                      },
                      {
                        "event": "mono.events.watchlist.attempt_completed",
                        "timestamp": "2026-01-02T03:04:06.000Z",
                        "data": {
                          "attempt": "attempt_test_0001",
                          "title": "Attempt completed",
                          "description": "Screening attempt completed successfully"
                        }
                      }
                    ]
                  }
                }
                """);

            var response = await client.Lookup.Watchlist.GetAuditLogAsync("aml_scr_test");

            var events = response.Data.ShouldNotBeNull().Events.ShouldNotBeNull();
            events.Count.ShouldBe(2);
            events[0].Data.ShouldNotBeNull().Attempt.ShouldBeNull();
            var attempt = events[1].Data.ShouldNotBeNull();
            attempt.Attempt.ShouldBe("attempt_test_0001");
            attempt.Title.ShouldBe("Attempt completed");
            attempt.Description.ShouldBe("Screening attempt completed successfully");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        // ------------------------------------------------------------------ Get Screening Report (PDF)

        [Fact]
        public async Task GetScreeningReportAsync_sends_the_documented_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.OK);

            await client.Lookup.Watchlist.GetScreeningReportAsync("aml_scr_1");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/lookup/watchlist/aml_scr_1/report");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("Accept").ShouldBe("application/pdf, application/json");
            request.Body.ShouldBeNull();
        }

        [Fact]
        public async Task GetScreeningReportAsync_lets_options_override_the_accept_header()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.OK);

            await client.Lookup.Watchlist.GetScreeningReportAsync("aml_scr_1", new RequestOptions { Headers = { ["Accept"] = "application/pdf" } });

            http.SingleRequest.Header("Accept").ShouldBe("application/pdf");
        }

        [Fact]
        public async Task GetScreeningReportAsync_returns_the_documented_pdf_untouched()
        {
            // Bytes that are not valid UTF-8, so any text decoding along the way would corrupt them.
            var pdf = System.Text.Encoding.ASCII.GetBytes("%PDF-1.7\n").Concat(new byte[] { 0x00, 0xFF, 0xFE, 0x80 }).ToArray();
            var (client, http) = MonoTestClient.Create();
            http.EnqueueBytes(pdf, "application/pdf", fileName: "aml_scr_1.pdf");

            MonoFileResponse report = await client.Lookup.Watchlist.GetScreeningReportAsync("aml_scr_1");

            http.SingleRequest.PathAndQuery.ShouldBe("/v3/lookup/watchlist/aml_scr_1/report");
            report.StatusCode.ShouldBe(HttpStatusCode.OK);
            report.ContentType.ShouldBe("application/pdf");
            report.FileName.ShouldBe("aml_scr_1.pdf");
            report.Content.ShouldBe(pdf);

            using var saved = new System.IO.MemoryStream();
            await report.WriteToAsync(saved);
            saved.ToArray().ShouldBe(pdf);
        }

        [Fact]
        public async Task GetScreeningReportAsync_maps_an_error_to_the_typed_exception()
        {
            // No error example is documented for this page; this is the SDK's standard mapping.
            const string body = """{"status":"failed","message":"Screening not found","timestamp":"2026-03-24T10:00:00.000Z"}""";
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(body, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Lookup.Watchlist.GetScreeningReportAsync("aml_scr_1"));

            ex.Status.ShouldBe("failed");
            ex.ApiMessage.ShouldBe("Screening not found");
            ex.RawBody.ShouldBe(body);
        }

        // ------------------------------------------------------------------ Monitoring

        [Fact]
        public async Task StartMonitoringAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(StartMonitoringJson);

            var response = await client.Lookup.Watchlist.StartMonitoringAsync(new StartMonitoringRequest
            {
                Type = "individual",
                Name = "Tariq Bassey",
                DateOfBirth = "1941-08-17",
                Gender = "male",
                Bvn = "22300000000",
                Country = "ng",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/watchlist/monitor");
            request.ShouldHaveJsonBody("""
                {
                  "type": "individual",
                  "name": "Tariq Bassey",
                  "date_of_birth": "1941-08-17",
                  "gender": "male",
                  "bvn": "22300000000",
                  "country": "ng"
                }
                """);

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("aml_scr_c957dbe8cc42a663abfadc085d2a8f08");
            data.Status.ShouldBe("successful");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task StartMonitoringAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Lookup.Watchlist.StartMonitoringAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task StopMonitoringAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(StopMonitoringJson);

            var response = await client.Lookup.Watchlist.StopMonitoringAsync("aml_scr_c957dbe8cc42a663abfadc085d2a8f08");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Delete);
            request.PathAndQuery.ShouldBe("/v3/lookup/watchlist/monitor/aml_scr_c957dbe8cc42a663abfadc085d2a8f08");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Watchlist monitoring job stopped successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("aml_scr_c957dbe8cc42a663abfadc085d2a8f08");
            data.Status.ShouldBe("success");
            data.Message.ShouldBe("Watchlist monitoring job stopped successfully");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        // ------------------------------------------------------------------ Path arguments and errors

        public static IEnumerable<object[]> IdOperations()
        {
            yield return Operation("GET", "/v3/lookup/watchlist/{0}/audit-log", (c, id) => c.Lookup.Watchlist.GetAuditLogAsync(id));
            yield return Operation("GET", "/v3/lookup/watchlist/{0}/report", (c, id) => c.Lookup.Watchlist.GetScreeningReportAsync(id));
            yield return Operation("GET", "/v3/lookup/watchlist/{0}", (c, id) => c.Lookup.Watchlist.GetScreeningResultAsync(id));
            yield return Operation("DELETE", "/v3/lookup/watchlist/monitor/{0}", (c, id) => c.Lookup.Watchlist.StopMonitoringAsync(id));

            static object[] Operation(string method, string path, Func<MonoClient, string, Task> call) =>
                new object[] { method, path, call };
        }

        [Theory]
        [MemberData(nameof(IdOperations))]
        public async Task Id_operations_escape_the_id(string method, string path, Func<MonoClient, string, Task> call)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");

            await call(client, "a/b c");

            http.SingleRequest.Method.Method.ShouldBe(method);
            http.SingleRequest.PathAndQuery.ShouldBe(string.Format(path, "a%2Fb%20c"));
        }

        [Theory]
        [MemberData(nameof(IdOperations))]
        public async Task Id_operations_reject_a_missing_id(string method, string path, Func<MonoClient, string, Task> call)
        {
            _ = method;
            _ = path;
            foreach (var id in new[] { null, "", " ", ".." })
            {
                var (client, http) = MonoTestClient.Create();

                var ex = await Should.ThrowAsync<ArgumentException>(() => call(client, id!));

                ex.ParamName.ShouldBe("id");
                http.Requests.ShouldBeEmpty();
            }
        }

        [Fact]
        public async Task GetScreeningResultAsync_surfaces_a_not_found_error()
        {
            // The watchlist pages document no 404 example; this checks the standard error mapping for the resource.
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Screening not found","data":null}""", HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Lookup.Watchlist.GetScreeningResultAsync("missing"));

            ex.ApiMessage.ShouldBe("Screening not found");
            ex.Status.ShouldBe("failed");
        }

        // ------------------------------------------------------------------ Required and type-specific fields

        [Fact]
        public async Task BatchScreeningAsync_requires_entries()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Watchlist.BatchScreeningAsync(new BatchScreeningRequest()));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith("entries is required.");
            http.Requests.ShouldBeEmpty();
        }

        private const string CompleteIndividualJson =
            """{"type":"individual","name":"Amina Kolade","date_of_birth":"1941-08-17","gender":"female","bvn":"22300000000","country":"ng"}""";

        private const string CompleteEntityJson = """{"type":"entity","name":"Rosneft","address":"russia","country":"ru"}""";

        // The screening fields shared by Submit Screening and Start Monitoring; null leaves a field unset.
        private sealed record Screening(
            string? Type, string? Name, string? DateOfBirth, string? Gender, string? Bvn, string? Address, string? Country)
        {
            public Dictionary<string, JToken> Extra { get; } = new();
        }

        private static Screening Individual() => new("individual", "Amina Kolade", "1941-08-17", "female", "22300000000", null, "ng");

        private static Screening Entity() => new("entity", "Rosneft", null, null, null, "russia", "ru");

        private static Task Send(MonoClient client, string operation, Screening s)
        {
            if (operation == "submit_screening")
            {
                var request = new SubmitScreeningRequest
                {
                    Type = s.Type, Name = s.Name, DateOfBirth = s.DateOfBirth, Gender = s.Gender, Bvn = s.Bvn, Address = s.Address, Country = s.Country,
                };
                foreach (var extra in s.Extra)
                {
                    request.AdditionalProperties[extra.Key] = extra.Value;
                }

                return client.Lookup.Watchlist.SubmitScreeningAsync(request);
            }
            else
            {
                var request = new StartMonitoringRequest
                {
                    Type = s.Type, Name = s.Name, DateOfBirth = s.DateOfBirth, Gender = s.Gender, Bvn = s.Bvn, Address = s.Address, Country = s.Country,
                };
                foreach (var extra in s.Extra)
                {
                    request.AdditionalProperties[extra.Key] = extra.Value;
                }

                return client.Lookup.Watchlist.StartMonitoringAsync(request);
            }
        }

        private static string ScreeningPath(string operation) =>
            operation == "submit_screening" ? "/v3/lookup/watchlist" : "/v3/lookup/watchlist/monitor";

        // Python test_lookup_cac_watchlist.py:154-181. The missing fields, and the condition they belong to.
        private static (Screening Request, string Missing, string Condition, string CompleteJson) TypeCase(string name) => name switch
        {
            "individual without date_of_birth" => (Individual() with { DateOfBirth = null }, "date_of_birth", "individual", CompleteIndividualJson),
            "individual without gender" => (Individual() with { Gender = null }, "gender", "individual", CompleteIndividualJson),
            "individual without both" => (Individual() with { DateOfBirth = null, Gender = null }, "date_of_birth, gender", "individual", CompleteIndividualJson),
            "entity without address" => (Entity() with { Address = null }, "address", "entity", CompleteEntityJson),
            _ => throw new ArgumentOutOfRangeException(nameof(name)),
        };

        public static TheoryData<string, string> TypeCases()
        {
            var data = new TheoryData<string, string>();
            foreach (var operation in new[] { "submit_screening", "start_monitoring" })
            {
                foreach (var name in new[] { "individual without date_of_birth", "individual without gender", "individual without both", "entity without address" })
                {
                    data.Add(operation, name);
                }
            }

            return data;
        }

        [Theory]
        [MemberData(nameof(TypeCases))]
        public async Task Screening_requires_the_fields_its_type_needs(string operation, string name)
        {
            var (request, missing, condition, _) = TypeCase(name);
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => Send(client, operation, request));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith($"{operation} is missing {missing} (required when type is \"{condition}\")");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [MemberData(nameof(TypeCases))]
        public async Task Screening_accepts_the_type_fields_from_additional_properties(string operation, string name)
        {
            var (request, missing, _, completeJson) = TypeCase(name);
            var complete = JObject.Parse(completeJson);
            foreach (var field in missing.Split(new[] { ", " }, StringSplitOptions.None))
            {
                request.Extra[field] = complete[field]!;
            }

            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");

            await Send(client, operation, request);

            http.SingleRequest.PathAndQuery.ShouldBe(ScreeningPath(operation));
            http.SingleRequest.ShouldHaveJsonBody(completeJson);
        }

        [Theory]
        [InlineData("submit_screening")]
        [InlineData("start_monitoring")]
        public async Task Screening_does_not_check_an_unknown_type(string operation)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");

            await Send(client, operation, new Screening("Individual", "Amina Kolade", null, null, null, null, "ng"));

            http.SingleRequest.PathAndQuery.ShouldBe(ScreeningPath(operation));
            http.SingleRequest.Body.ShouldBe("""{"type":"Individual","name":"Amina Kolade","country":"ng"}""");
        }

        [Theory]
        [InlineData("submit_screening", "type")]
        [InlineData("submit_screening", "name")]
        [InlineData("submit_screening", "country")]
        [InlineData("start_monitoring", "type")]
        [InlineData("start_monitoring", "name")]
        [InlineData("start_monitoring", "country")]
        public async Task Screening_requires_type_name_and_country(string operation, string field)
        {
            var request = field switch
            {
                "type" => Individual() with { Type = null },
                "name" => Individual() with { Name = null },
                _ => Individual() with { Country = null },
            };
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => Send(client, operation, request));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith($"{field} is required.");
            http.Requests.ShouldBeEmpty();
        }
    }
}
