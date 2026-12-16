using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.WhatsAppPayments;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.WhatsAppPayments
{
    public class WhatsAppPaymentsResourceTests
    {
        // Example responses below are copied from the pages under https://docs.mono.co/api/whatsapp-payment/.

        private const string GetAllBeneficiariesJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2025-07-26T14:13:08.480Z",
              "data": [
                {
                  "id": "ben_TYxCAKx5U6sR",
                  "nickname": "Deon",
                  "phone": "2348087426765",
                  "name": "Evelyn Gottlieb",
                  "account_number": "6762515375",
                  "nip_code": "365322",
                  "type": "transfer"
                }
              ],
              "pagination": {
                "offset": 0,
                "limit": 15,
                "has_more": false
              }
            }
            """;

        private const string GetBeneficiaryJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2025-07-26T14:13:01.319Z",
              "data": {
                 "id": "ben_TYxCAKx5U6sR",
                 "nickname": "Deon",
                 "phone": "2348087426765",
                 "name": "Elyn Gob",
                 "account_number": "6792515375",
                 "nip_code": "305322",
                 "type": "transfer"
              }
            }
            """;

        private const string LinkJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-07-26T14:13:09.401Z",
                "data": {
                    "redirect_url": "https://wa.me/2348022381023?text=Hi+Owo%2C+I+want+to+complete+my+account+linking."
                }
            }
            """;

        private const string UnlinkJson = """
            {
              "status": "processing",
              "message": "Beneficiary unlinking initiated successfully. You will be notified once it is completed.",
              "timestamp": "2025-07-26T14:13:07.262Z"
            }
            """;

        private const string AllFundRequestsJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-08-14T00:38:54.608Z",
                "data": [
                    {
                        "id": "frq_MwWhzusjSONz",
                        "phone": "2349136923755",
                        "beneficiary": "ben_BdLSbLXdx1IN",
                        "status": "completed",
                        "reference": "kT6LWxTgmt9c1lKP",
                        "type": "recurring",
                        "description": "Weekly savings top-up",
                        "amount": 20000,
                        "currency": "NGN",
                        "schedule": {
                            "period": "day",
                            "interval": 1,
                            "start_date": "2025-08-06",
                            "end_date": "2025-08-07"
                        }
                    },
                    {
                        "id": "frq_iQnsjmyPzZfy",
                        "phone": "2349136923755",
                        "beneficiary": "ben_BdLSbLXdx1IN",
                        "status": "completed",
                        "reference": "oOePPLTeJNOUzzC8",
                        "type": "onetime",
                        "description": "Testing Single Funding Request",
                        "amount": 20000,
                        "currency": "NGN"
                    },
                    {
                        "id": "frq_0tJkxQuaEBWX",
                        "phone": "2349136923755",
                        "beneficiary": "ben_BdLSbLXdx1IN",
                        "status": "completed",
                        "reference": "wd6Bu8OLyNUHOesf",
                        "type": "onetime",
                        "description": "Test kobi Single Fund Request",
                        "amount": 20000,
                        "currency": "NGN"
                    }
                ],
                "pagination": {
                    "offset": 0,
                    "limit": 3,
                    "has_more": true
                }
            }
            """;

        private const string GetFundingRequestByIdJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-07-20T13:30:35.672Z",
                "data": {
                    "id": "frq_VJq1KstpUSUC",
                    "phone": "9136923755",
                    "beneficiary": "ben_QZcZWQGH9j4Q",
                    "status": "pending",
                    "reference": "frpartnerref12345",
                    "type": "recurring",
                    "description": "Weekly savings top-up",
                    "amount": 1000000,
                    "currency": "NGN",
                    "schedule": {
                        "period": "day",
                        "interval": 1,
                        "start_date": "2025-12-31T23:00:00.000Z",
                        "end_date": "2026-01-02T22:59:59.999Z"
                    }
                }
            }
            """;

        private const string FundRequestNotFoundJson = """
            {

                "status": "error",
                "message": "Fund request not found",
                "trace_id": "db5a5dff-07d4-4c93-a4e3-5d7b13380434",
                "timestamp": "2025-08-14T00:21:00.762Z"

            }
            """;

        private const string InitiateOneTimeFundRequestJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-07-20T14:01:04.442Z",
                "data": {
                    "redirect_url": "https://wa.me/2349018277910?text=Hi+Owo%2C+I+want+to+complete+my+fund+request."
                }
            }
            """;

        private const string InitiateRecurringFundRequestJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2025-07-26T14:13:07.971Z",
              "data": {
                "redirect_url": "https://wa.me/2348072255993?text=Hi+Owo%2C+I+want+to+complete+my+fund+request."
            }

            }
            """;

        private const string AllFundRequestPaymentsJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2025-07-26T14:13:05.818Z",
              "data": [
                {
                  "id": "tx_vPEHQYDLZkRI",
                  "reference": "FIIFARDRzzWKYYx",
                  "fund_request": "frq_cC2qG3bGLjit",
                  "status": "successful",
                  "message": "KhtPuTORBCghNOb",
                  "amount": 56407,
                  "currency": "NGN",
                  "processed_at": "2025-07-26T14:13:05.767Z"
                }
              ],
              "pagination": {
                "offset": 0,
                "limit": 15,
                "has_more": false
              }
            }
            """;

        private const string GetASpecificPaymentDetailJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2025-07-26T14:13:06.729Z",
              "data": {
                "id": "tx_nXSbkwOXixNp",
                "reference": "ZBFZXaZwPXSOVhO",
                "fund_request": "frq_SlX61VRsrLP9",
                "status": "successful",
                "message": "IsmVILDJkBWeeak",
                "amount": 84249,
                "currency": "NGN",
                "processed_at": "2025-07-26T14:13:06.717Z",
                "session_id": "999999202507261029012345678901"
              }
            }
            """;

        private const string CheckUserStatusJson = """
            {
              "status": "successful",
              "message": "User is active and ready to perform transactions.",
              "timestamp": "2025-07-26T14:13:10.465Z",
              "data": {
                "exists": true,
                "status": "active"
              }
            }
            """;

        // ---- Get All Beneficiaries ----

        [Fact]
        public async Task GetAllBeneficiariesAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetAllBeneficiariesJson);

            var response = await client.WhatsAppPayments.GetAllBeneficiariesAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/owo/v1/beneficiaries");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            response.Timestamp.ShouldBe(new DateTimeOffset(2025, 7, 26, 14, 13, 8, 480, TimeSpan.Zero));
            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Id.ShouldBe("ben_TYxCAKx5U6sR");
            item.Nickname.ShouldBe("Deon");
            item.Phone.ShouldBe("2348087426765");
            item.Name.ShouldBe("Evelyn Gottlieb");
            item.AccountNumber.ShouldBe("6762515375");
            item.NipCode.ShouldBe("365322");
            item.Type.ShouldBe("transfer");
            item.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();

            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Offset.ShouldBe(0);
            pagination.Limit.ShouldBe(15);
            pagination.HasMore.ShouldBe(false);
            pagination.Total.ShouldBeNull();
            pagination.Next.ShouldBeNull();
            pagination.Json.Count.ShouldBe(3);
        }

        [Fact]
        public async Task GetAllBeneficiariesAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetAllBeneficiariesJson);

            await client.WhatsAppPayments.GetAllBeneficiariesAsync(
                new GetAllBeneficiariesQuery { Phone = "2348087426765", Limit = 15, Offset = 30 });

            http.SingleRequest.PathAndQuery.ShouldBe("/owo/v1/beneficiaries?phone=2348087426765&limit=15&offset=30");
        }

        // ---- Get Beneficiary ----

        [Fact]
        public async Task GetBeneficiaryAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetBeneficiaryJson);

            var response = await client.WhatsAppPayments.GetBeneficiaryAsync("ben_TYxCAKx5U6sR");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/owo/v1/beneficiaries/ben_TYxCAKx5U6sR");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("ben_TYxCAKx5U6sR");
            data.Nickname.ShouldBe("Deon");
            data.Phone.ShouldBe("2348087426765");
            data.Name.ShouldBe("Elyn Gob");
            data.AccountNumber.ShouldBe("6792515375");
            data.NipCode.ShouldBe("305322");
            data.Type.ShouldBe("transfer");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
            response.Pagination.ShouldBeNull();
        }

        [Fact]
        public async Task GetBeneficiaryAsync_escapes_the_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetBeneficiaryJson);

            http.EnqueueJson(GetBeneficiaryJson);

            await client.WhatsAppPayments.GetBeneficiaryAsync("a/b c");
            await client.WhatsAppPayments.GetBeneficiaryAsync("ben/1 ?");

            http.Requests[0].PathAndQuery.ShouldBe("/owo/v1/beneficiaries/a%2Fb%20c");
            http.Requests[1].PathAndQuery.ShouldBe("/owo/v1/beneficiaries/ben%2F1%20%3F");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task GetBeneficiaryAsync_rejects_a_missing_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.WhatsAppPayments.GetBeneficiaryAsync(id!));

            ex.ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Link ----

        [Fact]
        public async Task LinkAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LinkJson);

            var response = await client.WhatsAppPayments.LinkAsync(new LinkRequest
            {
                Phone = "2349136923755",
                Bvn = "12345678901",
                FundBeneficiary = new LinkFundBeneficiary
                {
                    Name = "MARY JANE",
                    NipCode = "000013",
                    AccountNumber = "0123456789",
                },
                FundRequest = new LinkFundRequest
                {
                    Reference = "ABCDEFabcdef123456",
                    Description = "Weekly savings top-up",
                    Amount = 1000000m,
                    Currency = "NGN",
                    Type = "recurring",
                    Schedule = new WhatsAppPaymentsSchedule
                    {
                        Period = "week",
                        Interval = 1,
                        StartDate = "2026-01-01",
                    },
                },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/owo/v1/beneficiaries/link");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                    "phone": "2349136923755",
                    "bvn": "12345678901",
                    "fund_beneficiary": {
                        "name": "MARY JANE",
                        "nip_code": "000013",
                        "account_number": "0123456789"
                    },
                    "fund_request": {
                        "reference": "ABCDEFabcdef123456",
                        "description": "Weekly savings top-up",
                        "amount": 1000000,
                        "currency": "NGN",
                        "type": "recurring",
                        "schedule": {
                            "period": "week",
                            "interval": 1,
                            "start_date": "2026-01-01"
                        }
                    }
                }
                """);

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.RedirectUrl.ShouldBe("https://wa.me/2348022381023?text=Hi+Owo%2C+I+want+to+complete+my+account+linking.");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task LinkAsync_omits_optional_fields_that_are_not_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LinkJson, HttpStatusCode.Accepted);

            var response = await client.WhatsAppPayments.LinkAsync(new LinkRequest
            {
                Phone = "2349136923755",
                FundBeneficiary = new LinkFundBeneficiary { Name = "MARY JANE", NipCode = "000013", AccountNumber = "0123456789" },
            });

            http.SingleRequest.ShouldHaveJsonBody("""
                {
                    "phone": "2349136923755",
                    "fund_beneficiary": { "name": "MARY JANE", "nip_code": "000013", "account_number": "0123456789" }
                }
                """);
            response.StatusCode.ShouldBe(HttpStatusCode.Accepted);
            response.Data.ShouldNotBeNull().RedirectUrl.ShouldNotBeNull();
        }

        [Theory]
        [InlineData("phone")]
        [InlineData("fund_beneficiary")]
        public async Task LinkAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var request = new LinkRequest
            {
                Phone = wireName == "phone" ? null : "2349136923755",
                FundBeneficiary = wireName == "fund_beneficiary"
                    ? null
                    : new LinkFundBeneficiary { Name = "MARY JANE", NipCode = "000013", AccountNumber = "0123456789" },
            };

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.WhatsAppPayments.LinkAsync(request));

            ex.Message.ShouldStartWith($"{wireName} is required.");
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task LinkAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.WhatsAppPayments.LinkAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Unlink ----

        [Fact]
        public async Task UnlinkAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(UnlinkJson);

            var response = await client.WhatsAppPayments.UnlinkAsync(new UnlinkRequest { Id = "ben_b0TSrl7gucHg" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/owo/v1/beneficiaries/unlink");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""{"id": "ben_b0TSrl7gucHg"}""");

            response.Status.ShouldBe("processing");
            response.Message.ShouldBe("Beneficiary unlinking initiated successfully. You will be notified once it is completed.");
            response.Timestamp.ShouldBe(new DateTimeOffset(2025, 7, 26, 14, 13, 7, 262, TimeSpan.Zero));
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task UnlinkAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.WhatsAppPayments.UnlinkAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task UnlinkAsync_rejects_a_missing_id()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.WhatsAppPayments.UnlinkAsync(new UnlinkRequest()));

            ex.Message.ShouldStartWith("id is required.");
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---- All Fund Requests ----

        [Fact]
        public async Task AllFundRequestsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AllFundRequestsJson);

            var response = await client.WhatsAppPayments.AllFundRequestsAsync(
                new AllFundRequestsQuery { Limit = 3, Phone = "2349136923755" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/owo/v1/fund-requests?limit=3&phone=2349136923755");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Count.ShouldBe(3);

            var recurring = data[0];
            recurring.Id.ShouldBe("frq_MwWhzusjSONz");
            recurring.Phone.ShouldBe("2349136923755");
            recurring.Beneficiary.ShouldBe("ben_BdLSbLXdx1IN");
            recurring.Status.ShouldBe("completed");
            recurring.Reference.ShouldBe("kT6LWxTgmt9c1lKP");
            recurring.Type.ShouldBe("recurring");
            recurring.Description.ShouldBe("Weekly savings top-up");
            recurring.Amount.ShouldBe(20000m);
            recurring.Currency.ShouldBe("NGN");
            var schedule = recurring.Schedule.ShouldNotBeNull();
            schedule.Period.ShouldBe("day");
            schedule.Interval.ShouldBe(1);
            schedule.StartDate.ShouldBe("2025-08-06");
            schedule.EndDate.ShouldBe("2025-08-07");
            schedule.AdditionalProperties.ShouldBeEmpty();
            recurring.AdditionalProperties.ShouldBeEmpty();

            var oneTime = data[1];
            oneTime.Id.ShouldBe("frq_iQnsjmyPzZfy");
            oneTime.Reference.ShouldBe("oOePPLTeJNOUzzC8");
            oneTime.Type.ShouldBe("onetime");
            oneTime.Description.ShouldBe("Testing Single Funding Request");
            oneTime.Amount.ShouldBe(20000m);
            oneTime.Schedule.ShouldBeNull();
            oneTime.AdditionalProperties.ShouldBeEmpty();

            data[2].Id.ShouldBe("frq_0tJkxQuaEBWX");
            data[2].Description.ShouldBe("Test kobi Single Fund Request");
            response.DeserializationWarnings.ShouldBeEmpty();

            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Offset.ShouldBe(0);
            pagination.Limit.ShouldBe(3);
            pagination.HasMore.ShouldBe(true);
        }

        [Fact]
        public async Task AllFundRequestsAsync_sends_no_query_by_default_and_supports_offset()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AllFundRequestsJson);
            http.EnqueueJson(AllFundRequestsJson);

            await client.WhatsAppPayments.AllFundRequestsAsync();
            await client.WhatsAppPayments.AllFundRequestsAsync(new AllFundRequestsQuery { Limit = 3, Offset = 3 });

            http.Requests[0].PathAndQuery.ShouldBe("/owo/v1/fund-requests");
            http.Requests[1].PathAndQuery.ShouldBe("/owo/v1/fund-requests?limit=3&offset=3");
        }

        [Fact]
        public async Task AllFundRequestsAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AllFundRequestsJson);

            await client.WhatsAppPayments.AllFundRequestsAsync(
                new AllFundRequestsQuery { Limit = 3, Phone = "2349136923755", Offset = 6 });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/owo/v1/fund-requests?limit=3&phone=2349136923755&offset=6");
            request.Body.ShouldBeNull();
        }

        // ---- Get Funding Request By ID ----

        [Fact]
        public async Task GetFundingRequestByIdAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetFundingRequestByIdJson);

            var response = await client.WhatsAppPayments.GetFundingRequestByIdAsync("frq_VJq1KstpUSUC");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/owo/v1/fund-requests/frq_VJq1KstpUSUC");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("frq_VJq1KstpUSUC");
            data.Phone.ShouldBe("9136923755");
            data.Beneficiary.ShouldBe("ben_QZcZWQGH9j4Q");
            data.Status.ShouldBe("pending");
            data.Reference.ShouldBe("frpartnerref12345");
            data.Type.ShouldBe("recurring");
            data.Description.ShouldBe("Weekly savings top-up");
            data.Amount.ShouldBe(1000000m);
            data.Currency.ShouldBe("NGN");
            var schedule = data.Schedule.ShouldNotBeNull();
            schedule.Period.ShouldBe("day");
            schedule.Interval.ShouldBe(1);
            schedule.StartDate.ShouldBe("2025-12-31T23:00:00.000Z");
            schedule.EndDate.ShouldBe("2026-01-02T22:59:59.999Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task GetFundingRequestByIdAsync_escapes_the_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetFundingRequestByIdJson);

            await client.WhatsAppPayments.GetFundingRequestByIdAsync("frq/1#x");

            http.SingleRequest.PathAndQuery.ShouldBe("/owo/v1/fund-requests/frq%2F1%23x");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task GetFundingRequestByIdAsync_rejects_a_missing_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.WhatsAppPayments.GetFundingRequestByIdAsync(id!));

            ex.ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task GetFundingRequestByIdAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FundRequestNotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(
                () => client.WhatsAppPayments.GetFundingRequestByIdAsync("frq_missing"));

            ex.StatusCode.ShouldBe(HttpStatusCode.NotFound);
            ex.ApiMessage.ShouldBe("Fund request not found");
            ex.Status.ShouldBe("error");
            ex.Json.ShouldNotBeNull().Value<string>("trace_id").ShouldBe("db5a5dff-07d4-4c93-a4e3-5d7b13380434");
        }

        // ---- Initiate One Time Fund Request ----

        [Fact]
        public async Task InitiateOneTimeFundRequestAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateOneTimeFundRequestJson);

            var response = await client.WhatsAppPayments.InitiateOneTimeFundRequestAsync(new InitiateOneTimeFundRequestRequest
            {
                Phone = "2349136923755",
                Reference = "ghcxtrrgxcji",
                Description = "Single Fund Request",
                Amount = 20000m,
                Currency = "NGN",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/owo/v1/fund-requests");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                    "phone": "2349136923755",
                    "reference": "ghcxtrrgxcji",
                    "description": "Single Fund Request",
                    "amount": 20000,
                    "currency": "NGN",
                    "type": "onetime"
                }
                """);
            request.Body.ShouldNotBeNull().ShouldContain("\"amount\":20000,");

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.RedirectUrl.ShouldBe("https://wa.me/2349018277910?text=Hi+Owo%2C+I+want+to+complete+my+fund+request.");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateOneTimeFundRequestAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(
                () => client.WhatsAppPayments.InitiateOneTimeFundRequestAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateOneTimeFundRequestAsync_surfaces_the_documented_validation_error_without_retrying()
        {
            // Validation error example from https://docs.mono.co/docs/whatsapp-payment/integration-guide
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                  "status": "error",
                  "message": "Invalid payload",
                  "trace_id": "c9bda089-aff2-4bff-89bf-404af317aae3",
                  "timestamp": "2025-08-15T14:10:00.117Z",
                  "errors": [
                    {
                      "field": "reference",
                      "message": "Reference must be an alphanumeric string of 8-32 characters"
                    }
                  ]
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.WhatsAppPayments.InitiateOneTimeFundRequestAsync(
                    new InitiateOneTimeFundRequestRequest
                    {
                        Phone = "2349136923755",
                        Reference = "x",
                        Amount = 20000m,
                        Currency = "NGN",
                        Description = "Single Fund Request",
                    }));

            ex.ApiMessage.ShouldBe("Invalid payload");
            ex.Status.ShouldBe("error");
            var errors = ex.Json.ShouldNotBeNull()["errors"].ShouldBeOfType<JArray>();
            errors[0].Value<string>("field").ShouldBe("reference");
            http.Requests.Count.ShouldBe(1);
        }

        [Theory]
        [InlineData("phone")]
        [InlineData("reference")]
        [InlineData("amount")]
        [InlineData("currency")]
        [InlineData("description")]
        public async Task InitiateOneTimeFundRequestAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var request = new InitiateOneTimeFundRequestRequest
            {
                Phone = wireName == "phone" ? null : "234",
                Reference = wireName == "reference" ? null : "ref00001",
                Amount = wireName == "amount" ? null : 1m,
                Currency = wireName == "currency" ? null : "NGN",
                Description = wireName == "description" ? null : "Rent",
            };

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.WhatsAppPayments.InitiateOneTimeFundRequestAsync(request));

            ex.Message.ShouldStartWith($"{wireName} is required.");
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Initiate Recurring Fund Request ----

        [Fact]
        public async Task InitiateRecurringFundRequestAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateRecurringFundRequestJson);

            var response = await client.WhatsAppPayments.InitiateRecurringFundRequestAsync(new InitiateRecurringFundRequestRequest
            {
                Phone = "2349136923755",
                Reference = "nlEhET3XhI9A",
                Description = "Weekly savings top-up",
                Amount = 67877m,
                Currency = "NGN",
                Schedule = new WhatsAppPaymentsSchedule
                {
                    Period = "day",
                    Interval = 11,
                    StartDate = "2025-07-27T14:13:08.014Z",
                    EndDate = "2025-08-25T14:13:08.014Z",
                },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/owo/v1/fund-requests");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                  "phone": "2349136923755",
                  "reference": "nlEhET3XhI9A",
                  "type": "recurring",
                  "description": "Weekly savings top-up",
                  "amount": 67877,
                  "currency": "NGN",
                  "schedule": {
                    "period": "day",
                    "interval": 11,
                    "start_date": "2025-07-27T14:13:08.014Z",
                    "end_date": "2025-08-25T14:13:08.014Z"
                  }
                }
                """);

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.RedirectUrl.ShouldBe("https://wa.me/2348072255993?text=Hi+Owo%2C+I+want+to+complete+my+fund+request.");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateRecurringFundRequestAsync_omits_the_end_date_when_not_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateRecurringFundRequestJson);

            await client.WhatsAppPayments.InitiateRecurringFundRequestAsync(new InitiateRecurringFundRequestRequest
            {
                Phone = "2349136923755",
                Reference = "nlEhET3XhI9A",
                Description = "Weekly savings top-up",
                Amount = 67877m,
                Currency = "NGN",
                Schedule = new WhatsAppPaymentsSchedule { Period = "month", Interval = 2, StartDate = "2026-01-01" },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/owo/v1/fund-requests");
            request.ShouldHaveJsonBody("""
                {"phone": "2349136923755", "reference": "nlEhET3XhI9A", "type": "recurring", "description": "Weekly savings top-up", "amount": 67877, "currency": "NGN", "schedule": {"period": "month", "interval": 2, "start_date": "2026-01-01"}}
                """);
        }

        [Fact]
        public async Task InitiateRecurringFundRequestAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(
                () => client.WhatsAppPayments.InitiateRecurringFundRequestAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("phone")]
        [InlineData("reference")]
        [InlineData("amount")]
        [InlineData("currency")]
        [InlineData("schedule")]
        [InlineData("description")]
        public async Task InitiateRecurringFundRequestAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var request = new InitiateRecurringFundRequestRequest
            {
                Phone = wireName == "phone" ? null : "234",
                Reference = wireName == "reference" ? null : "ref00001",
                Amount = wireName == "amount" ? null : 1m,
                Currency = wireName == "currency" ? null : "NGN",
                Schedule = wireName == "schedule"
                    ? null
                    : new WhatsAppPaymentsSchedule { Period = "month", Interval = 1, StartDate = "2026-01-01" },
                Description = wireName == "description" ? null : "Rent",
            };

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.WhatsAppPayments.InitiateRecurringFundRequestAsync(request));

            ex.Message.ShouldStartWith($"{wireName} is required.");
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task FundRequests_send_distinct_types_to_the_same_path()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateOneTimeFundRequestJson);
            http.EnqueueJson(InitiateRecurringFundRequestJson);

            await client.WhatsAppPayments.InitiateOneTimeFundRequestAsync(new InitiateOneTimeFundRequestRequest
            {
                Phone = "234",
                Reference = "ref00001",
                Amount = 1m,
                Currency = "NGN",
                Description = "Rent",
            });
            await client.WhatsAppPayments.InitiateRecurringFundRequestAsync(new InitiateRecurringFundRequestRequest
            {
                Phone = "234",
                Reference = "ref00002",
                Amount = 1m,
                Currency = "NGN",
                Description = "Rent",
                Schedule = new WhatsAppPaymentsSchedule { Period = "month", Interval = 1, StartDate = "2026-01-01" },
            });

            http.Requests.Count.ShouldBe(2);
            var oneTime = http.Requests[0];
            var recurring = http.Requests[1];
            oneTime.Method.ShouldBe(HttpMethod.Post);
            recurring.Method.ShouldBe(HttpMethod.Post);
            oneTime.PathAndQuery.ShouldBe("/owo/v1/fund-requests");
            recurring.PathAndQuery.ShouldBe("/owo/v1/fund-requests");
            var oneTimeBody = oneTime.JsonBody.ShouldBeOfType<JObject>();
            var recurringBody = recurring.JsonBody.ShouldBeOfType<JObject>();
            oneTimeBody.Value<string>("type").ShouldBe("onetime");
            recurringBody.Value<string>("type").ShouldBe("recurring");
            oneTimeBody.ContainsKey("schedule").ShouldBeFalse();
        }

        // ---- All Fund Request Payments ----

        [Fact]
        public async Task AllFundRequestPaymentsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AllFundRequestPaymentsJson);

            var response = await client.WhatsAppPayments.AllFundRequestPaymentsAsync("frq_cC2qG3bGLjit");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/owo/v1/fund-requests/frq_cC2qG3bGLjit/payments");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Id.ShouldBe("tx_vPEHQYDLZkRI");
            item.Reference.ShouldBe("FIIFARDRzzWKYYx");
            item.FundRequest.ShouldBe("frq_cC2qG3bGLjit");
            item.Status.ShouldBe("successful");
            item.Message.ShouldBe("KhtPuTORBCghNOb");
            item.Amount.ShouldBe(56407m);
            item.Currency.ShouldBe("NGN");
            item.ProcessedAt.ShouldBe("2025-07-26T14:13:05.767Z");
            item.SessionId.ShouldBeNull();
            item.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();

            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Offset.ShouldBe(0);
            pagination.Limit.ShouldBe(15);
            pagination.HasMore.ShouldBe(false);
        }

        [Fact]
        public async Task AllFundRequestPaymentsAsync_sends_pagination_parameters_and_escapes_the_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AllFundRequestPaymentsJson);

            await client.WhatsAppPayments.AllFundRequestPaymentsAsync(
                "a/b", new AllFundRequestPaymentsQuery { Limit = 50, Offset = 100 });

            http.SingleRequest.PathAndQuery.ShouldBe("/owo/v1/fund-requests/a%2Fb/payments?limit=50&offset=100");
        }

        [Fact]
        public async Task AllFundRequestPaymentsAsync_sends_the_golden_pagination()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AllFundRequestPaymentsJson);
            http.EnqueueJson(AllFundRequestPaymentsJson);

            await client.WhatsAppPayments.AllFundRequestPaymentsAsync(
                "frq_cC2qG3bGLjit", new AllFundRequestPaymentsQuery { Limit = 20, Offset = 40 });
            await client.WhatsAppPayments.AllFundRequestPaymentsAsync("frq/1", new AllFundRequestPaymentsQuery { Limit = 5 });

            http.Requests[0].Method.ShouldBe(HttpMethod.Get);
            http.Requests[0].PathAndQuery.ShouldBe("/owo/v1/fund-requests/frq_cC2qG3bGLjit/payments?limit=20&offset=40");
            http.Requests[0].Body.ShouldBeNull();
            http.Requests[1].PathAndQuery.ShouldBe("/owo/v1/fund-requests/frq%2F1/payments?limit=5");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task AllFundRequestPaymentsAsync_rejects_a_missing_fund_request_id(string? fundRequestId)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.WhatsAppPayments.AllFundRequestPaymentsAsync(fundRequestId!));

            ex.ParamName.ShouldBe("fundRequestId");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Get a specific payment detail ----

        [Fact]
        public async Task GetASpecificPaymentDetailAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetASpecificPaymentDetailJson);

            var response = await client.WhatsAppPayments.GetASpecificPaymentDetailAsync("frq_SlX61VRsrLP9", "tx_nXSbkwOXixNp");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/owo/v1/fund-requests/frq_SlX61VRsrLP9/payments/tx_nXSbkwOXixNp");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("tx_nXSbkwOXixNp");
            data.Reference.ShouldBe("ZBFZXaZwPXSOVhO");
            data.FundRequest.ShouldBe("frq_SlX61VRsrLP9");
            data.Status.ShouldBe("successful");
            data.Message.ShouldBe("IsmVILDJkBWeeak");
            data.Amount.ShouldBe(84249m);
            data.Currency.ShouldBe("NGN");
            data.ProcessedAt.ShouldBe("2025-07-26T14:13:06.717Z");
            data.SessionId.ShouldBe("999999202507261029012345678901");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task GetASpecificPaymentDetailAsync_escapes_both_ids()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(GetASpecificPaymentDetailJson);

            await client.WhatsAppPayments.GetASpecificPaymentDetailAsync("frq/1", "tx 2");

            http.SingleRequest.PathAndQuery.ShouldBe("/owo/v1/fund-requests/frq%2F1/payments/tx%202");
        }

        [Theory]
        [InlineData(null, "tx_1", "fundRequestId")]
        [InlineData("", "tx_1", "fundRequestId")]
        [InlineData("frq_1", null, "paymentId")]
        [InlineData("frq_1", " ", "paymentId")]
        public async Task GetASpecificPaymentDetailAsync_rejects_missing_path_arguments(
            string? fundRequestId, string? paymentId, string expectedParamName)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.WhatsAppPayments.GetASpecificPaymentDetailAsync(fundRequestId!, paymentId!));

            ex.ParamName.ShouldBe(expectedParamName);
            http.Requests.ShouldBeEmpty();
        }

        // ---- Check User Status ----

        [Fact]
        public async Task CheckUserStatusAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CheckUserStatusJson);

            var response = await client.WhatsAppPayments.CheckUserStatusAsync(new CheckUserStatusQuery { Phone = "2349136923755" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/owo/v1/users/status?phone=2349136923755");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("User is active and ready to perform transactions.");
            var data = response.Data.ShouldNotBeNull();
            data.Exists.ShouldBe(true);
            data.Status.ShouldBe("active");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CheckUserStatusAsync_rejects_a_null_query()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.WhatsAppPayments.CheckUserStatusAsync(null!));

            ex.ParamName.ShouldBe("query");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task CheckUserStatusAsync_rejects_a_missing_phone()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.WhatsAppPayments.CheckUserStatusAsync(new CheckUserStatusQuery()));

            ex.Message.ShouldStartWith("phone is required.");
            ex.ParamName.ShouldBe("query");
            http.Requests.ShouldBeEmpty();
        }
    }
}
