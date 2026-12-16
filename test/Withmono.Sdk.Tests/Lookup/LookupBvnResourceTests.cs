using System;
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
    public class LookupBvnResourceTests
    {
        private const string SessionId = "74c8fe70-ea2c-458e-a99f-3f7a6061632c";

        // Example responses from https://docs.mono.co/api/bvn/initiate
        private const string InitiateJson = """
            {
              "status": "successful",
              "message": "BVN Lookup successfully initiated.",
              "timestamp": "2024-05-13T07:27:02.235Z",
              "data": {
                "session_id": "74c8fe70-ea2c-458e-a99f-3f7a6061632c",
                "bvn": "01234567891",
                "methods": [
                  {
                    "method": "email",
                    "hint": "An email with a verification code will be sent to tomi***jr@gmail.com"
                  },
                  {
                    "method": "phone",
                    "hint": "Sms with a verification code will be sent to phone 0818***6496"
                  },
                  {
                    "method": "phone_1",
                    "hint": "Sms with a verification code will be sent to phone 0818***9343"
                  },
                  {
                    "method": "alternate_phone",
                    "hint": "Sms with a verification code will be sent to your alternate phone number"
                  }
                ]
              }
            }
            """;

        private const string InvalidBvnJson = """
            {
                "status": "failed",
                "timestamp": "2024-05-14T02:47:53.467Z",
                "message": "Invalid bvn. please check and try again"
            }
            """;

        // Example responses from https://docs.mono.co/api/bvn/verify-otp
        private const string VerifyJson = """
            {
                "status": "successful",
                "message": "Please enter the OTP that was sent to 0708***1234",
                "timestamp": "2024-05-14T02:44:16.588Z",
                "data": null
            }
            """;

        private const string InvalidSessionJson = """
            {
                "status": "failed",
                "message": "Invalid or expired session id, please re-initiate session and try again",
                "timestamp": "2024-05-14T02:50:48.921Z",
                "data": null
            }
            """;

        // Example responses from https://docs.mono.co/api/bvn/fetch-bvn
        private const string DetailsIdentityJson = """
            {
                "status": "successful",
                "message": "BVN details successfully fetched.",
                "timestamp": "2024-04-24T16:26:04.392Z",
                "data": {
                    "first_name": "Samuel",
                    "last_name": "Olamide",
                    "middle_name": "Nomo",
                    "dob": "2020-01-06",
                    "phone_number": "08012345616",
                    "phone_number_2": null,
                    "email": "nomo@test.com",
                    "gender": "Male",
                    "state_of_origin": "Lagos State",
                    "bvn": "12345678901",
                    "nin": "000000000",
                    "registration_date": "2020-01-06",
                    "lga_of_origin": "yaba",
                    "lga_of_Residence": "yaba",
                    "marital_status": "single",
                    "watch_listed": true,
                    "photoId": "image_base64"
                }
            }
            """;

        private const string DetailsBankAccountsJson = """
            {
                "status": "successful",
                "message": "BVN bank accounts successfully fetched.",
                "timestamp": "2026-02-18T08:55:02.979Z",
                "data": [
                    {
                        "account_name": "Samuel Olamide",
                        "account_number": "1234567890",
                        "account_type": "SAVINGS",
                        "account_designation": "INDIVIDUAL",
                        "institution": {
                            "name": "OPAY DIGITAL SERVICES LIMITED",
                            "branch": "4661483",
                            "bank_code": "00711",
                            "nip_code": "100004"
                        }
                    },
                    {
                        "account_name": "Olamide Samuel",
                        "account_number": "1234509384",
                        "account_type": "SAVINGS",
                        "account_designation": "INDIVIDUAL",
                        "institution": {
                            "name": "Zenith Bank",
                            "branch": "4653237",
                            "bank_code": "057",
                            "nip_code": "000015"
                        }
                    }
                ]
            }
            """;

        [Fact]
        public async Task InitiateBvnLookupAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateJson);

            var response = await client.Lookup.Bvn.InitiateBvnLookupAsync(
                new InitiateBvnLookupRequest { Bvn = "01234567891", Scope = "bank_accounts" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/bvn/initiate");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBeNull();
            request.ShouldHaveJsonBody("""{"bvn":"01234567891","scope":"bank_accounts"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("BVN Lookup successfully initiated.");
            var data = response.Data.ShouldNotBeNull();
            data.SessionId.ShouldBe(SessionId);
            data.Bvn.ShouldBe("01234567891");
            var methods = data.Methods.ShouldNotBeNull();
            methods.Count.ShouldBe(4);
            methods[0].Method.ShouldBe("email");
            methods[0].Hint.ShouldBe("An email with a verification code will be sent to tomi***jr@gmail.com");
            methods[1].Method.ShouldBe("phone");
            methods[2].Method.ShouldBe("phone_1");
            methods[3].Method.ShouldBe("alternate_phone");
            methods[3].Hint.ShouldBe("Sms with a verification code will be sent to your alternate phone number");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateBvnLookupAsync_omits_the_optional_scope()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateJson);

            await client.Lookup.Bvn.InitiateBvnLookupAsync(new InitiateBvnLookupRequest { Bvn = "01234567891" });

            http.SingleRequest.ShouldHaveJsonBody("""{"bvn":"01234567891"}""");
        }

        [Fact]
        public async Task InitiateBvnLookupAsync_surfaces_the_documented_invalid_bvn_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InvalidBvnJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.Bvn.InitiateBvnLookupAsync(new InitiateBvnLookupRequest { Bvn = "123" }));

            ex.ApiMessage.ShouldBe("Invalid bvn. please check and try again");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task VerifyBvnOtpAsync_sends_the_documented_request_with_the_session_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(VerifyJson);

            var response = await client.Lookup.Bvn.VerifyBvnOtpAsync(
                SessionId, new VerifyBvnOtpRequest { Method = "alternate_phone", PhoneNumber = "08012345678" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/bvn/verify");
            request.Header("x-session-id").ShouldBe(SessionId);
            request.ShouldHaveJsonBody("""{"method":"alternate_phone","phone_number":"08012345678"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Please enter the OTP that was sent to 0708***1234");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task VerifyBvnOtpAsync_surfaces_the_documented_invalid_session_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InvalidSessionJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.Bvn.VerifyBvnOtpAsync("expired", new VerifyBvnOtpRequest { Method = "alternate_phone", PhoneNumber = "08012345678" }));

            ex.ApiMessage.ShouldBe("Invalid or expired session id, please re-initiate session and try again");
        }

        [Fact]
        public async Task FetchBvnDetailsAsync_sends_the_documented_request_and_maps_the_identity_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DetailsIdentityJson);

            var response = await client.Lookup.Bvn.FetchBvnDetailsAsync(SessionId, new FetchBvnDetailsRequest { Otp = "123456" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/bvn/details");
            request.Header("x-session-id").ShouldBe(SessionId);
            request.ShouldHaveJsonBody("""{"otp":"123456"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("BVN details successfully fetched.");
            var data = response.Data.ShouldNotBeNull();
            data.BankAccounts.ShouldBeNull();
            data.FirstName.ShouldBe("Samuel");
            data.LastName.ShouldBe("Olamide");
            data.MiddleName.ShouldBe("Nomo");
            data.Dob.ShouldBe("2020-01-06");
            data.PhoneNumber.ShouldBe("08012345616");
            data.PhoneNumber2.ShouldBeNull();
            data.Email.ShouldBe("nomo@test.com");
            data.Gender.ShouldBe("Male");
            data.StateOfOrigin.ShouldBe("Lagos State");
            data.Bvn.ShouldBe("12345678901");
            data.Nin.ShouldBe("000000000");
            data.RegistrationDate.ShouldBe("2020-01-06");
            data.LgaOfOrigin.ShouldBe("yaba");
            data.LgaOfResidence.ShouldBe("yaba");
            data.MaritalStatus.ShouldBe("single");
            data.WatchListed.ShouldBe(true);
            data.PhotoId.ShouldBe("image_base64");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchBvnDetailsAsync_maps_the_bank_accounts_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DetailsBankAccountsJson);

            var response = await client.Lookup.Bvn.FetchBvnDetailsAsync(SessionId, new FetchBvnDetailsRequest { Otp = "123456" });

            response.Message.ShouldBe("BVN bank accounts successfully fetched.");
            var data = response.Data.ShouldNotBeNull();
            data.FirstName.ShouldBeNull();
            var accounts = data.BankAccounts.ShouldNotBeNull();
            accounts.Count.ShouldBe(2);
            accounts[0].AccountName.ShouldBe("Samuel Olamide");
            accounts[0].AccountNumber.ShouldBe("1234567890");
            accounts[0].AccountType.ShouldBe("SAVINGS");
            accounts[0].AccountDesignation.ShouldBe("INDIVIDUAL");
            var institution = accounts[0].Institution.ShouldNotBeNull();
            institution.Name.ShouldBe("OPAY DIGITAL SERVICES LIMITED");
            institution.Branch.ShouldBe("4661483");
            institution.BankCode.ShouldBe("00711");
            institution.NipCode.ShouldBe("100004");
            accounts[1].AccountName.ShouldBe("Olamide Samuel");
            accounts[1].AccountNumber.ShouldBe("1234509384");
            accounts[1].Institution.ShouldNotBeNull().BankCode.ShouldBe("057");
            accounts[1].Institution!.NipCode.ShouldBe("000015");
            accounts[1].AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchBvnDetailsAsync_keeps_undocumented_identity_fields_and_tolerates_unexpected_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":{"first_name":"A","nationality":"Nigeria","watch_listed":"maybe"}}""");
            http.EnqueueJson("""{"status":"successful","data":"unexpected"}""");

            var first = await client.Lookup.Bvn.FetchBvnDetailsAsync(SessionId, new FetchBvnDetailsRequest { Otp = "1" });
            var second = await client.Lookup.Bvn.FetchBvnDetailsAsync(SessionId, new FetchBvnDetailsRequest { Otp = "1" });

            var data = first.Data.ShouldNotBeNull();
            data.FirstName.ShouldBe("A");
            data.WatchListed.ShouldBeNull();
            ((string?)data.AdditionalProperties["nationality"]).ShouldBe("Nigeria");
            first.DeserializationWarnings.ShouldNotBeEmpty();

            second.Data.ShouldBeNull();
            second.DeserializationWarnings.ShouldNotBeEmpty();
            second.Json.ShouldNotBeNull()["data"]!.Value<string>().ShouldBe("unexpected");
        }

        [Fact]
        public async Task FetchBvnDetailsAsync_surfaces_the_documented_invalid_session_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InvalidSessionJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.Bvn.FetchBvnDetailsAsync("expired", new FetchBvnDetailsRequest { Otp = "123456" }));

            ex.ApiMessage.ShouldBe("Invalid or expired session id, please re-initiate session and try again");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task FetchBvnAsync_posts_to_the_bare_route_and_returns_untyped_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":{"bvn":"10000000001"}}""");

            var response = await client.Lookup.Bvn.FetchBvnAsync(
                new FetchBvnRequest { Bvn = "10000000001" }, new RequestOptions { SessionId = SessionId });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/bvn");
            request.Header("x-session-id").ShouldBe(SessionId);
            request.ShouldHaveJsonBody("""{"bvn":"10000000001"}""");

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldBeOfType<JObject>();
            ((string?)data["bvn"]).ShouldBe("10000000001");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchBvnAsync_sends_no_body_and_no_session_header_by_default()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");

            var response = await client.Lookup.Bvn.FetchBvnAsync(new FetchBvnRequest());

            http.SingleRequest.Header("x-session-id").ShouldBeNull();
            http.SingleRequest.Body.ShouldBeNull();
            response.Data.ShouldBeNull();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task Session_operations_reject_a_missing_session_id(string? sessionId)
        {
            var (client, http) = MonoTestClient.Create();

            var verify = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Bvn.VerifyBvnOtpAsync(sessionId!, new VerifyBvnOtpRequest { Method = "phone" }));
            var details = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Bvn.FetchBvnDetailsAsync(sessionId!, new FetchBvnDetailsRequest { Otp = "1" }));

            verify.ParamName.ShouldBe("sessionId");
            details.ParamName.ShouldBe("sessionId");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task Operations_reject_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();
            var bvn = client.Lookup.Bvn;

            (await Should.ThrowAsync<ArgumentNullException>(() => bvn.InitiateBvnLookupAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => bvn.VerifyBvnOtpAsync(SessionId, null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => bvn.FetchBvnDetailsAsync(SessionId, null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => bvn.FetchBvnAsync(null!))).ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchBvnDetailsAsync_requires_the_otp()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Bvn.FetchBvnDetailsAsync(SessionId, new FetchBvnDetailsRequest()));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith("otp is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public async Task FetchBvnAsync_sends_the_golden_bodies(int goldenCase)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");
            (FetchBvnRequest Request, string? Body) golden = goldenCase switch
            {
                1 => (new FetchBvnRequest { Bvn = "12345678901", AdditionalProperties = { ["bvn"] = "old", ["extra"] = 1 } },
                    """{"bvn":"12345678901","extra":1}"""),
                2 => (new FetchBvnRequest { Bvn = "1" }, """{"bvn":"1"}"""),
                3 => (new FetchBvnRequest { AdditionalProperties = { ["anything"] = JValue.CreateNull() } }, """{"anything":null}"""),
                _ => (new FetchBvnRequest(), null),
            };

            await client.Lookup.Bvn.FetchBvnAsync(golden.Request);

            var sent = http.SingleRequest;
            sent.Method.ShouldBe(HttpMethod.Post);
            sent.PathAndQuery.ShouldBe("/v3/lookup/bvn");
            sent.Header("x-session-id").ShouldBeNull();
            sent.Body.ShouldBe(golden.Body);
        }

        [Fact]
        public async Task InitiateBvnLookupAsync_requires_the_bvn()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Bvn.InitiateBvnLookupAsync(new InitiateBvnLookupRequest { Scope = "identity" }));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith("bvn is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("phone", false)]
        [InlineData("phone", true)]
        [InlineData("phone_1", false)]
        [InlineData("phone_1", true)]
        [InlineData("alternate_phone", false)]
        [InlineData("alternate_phone", true)]
        public async Task VerifyBvnOtpAsync_requires_phone_number_for_phone_methods(string method, bool phoneNumberInQuery)
        {
            var (client, http) = MonoTestClient.Create();
            // A query parameter never counts as the body field.
            var options = phoneNumberInQuery ? new RequestOptions { QueryParameters = { ["phone_number"] = "0801" } } : null;

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Bvn.VerifyBvnOtpAsync("sess-1", new VerifyBvnOtpRequest { Method = method }, options));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith($"verify_bvn_otp is missing phone_number (required when method is \"{method}\")");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("phone")]
        [InlineData("phone_1")]
        [InlineData("alternate_phone")]
        public async Task VerifyBvnOtpAsync_accepts_phone_number_from_the_property_or_additional_properties(string method)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");
            http.EnqueueJson("""{"status":"successful","data":null}""");

            await client.Lookup.Bvn.VerifyBvnOtpAsync("sess-1", new VerifyBvnOtpRequest { Method = method, PhoneNumber = "0801" });
            await client.Lookup.Bvn.VerifyBvnOtpAsync(
                "sess-1", new VerifyBvnOtpRequest { Method = method, AdditionalProperties = { ["phone_number"] = "0801" } });

            http.Requests.Count.ShouldBe(2);
            foreach (var request in http.Requests)
            {
                request.Method.ShouldBe(HttpMethod.Post);
                request.PathAndQuery.ShouldBe("/v3/lookup/bvn/verify");
                request.Header("x-session-id").ShouldBe("sess-1");
                request.Body.ShouldBe($$"""{"method":"{{method}}","phone_number":"0801"}""");
            }
        }

        [Theory]
        [InlineData("email")]
        [InlineData("Phone")]
        [InlineData("phone_2")]
        [InlineData("whatsapp")]
        public async Task VerifyBvnOtpAsync_does_not_check_other_methods(string method)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");

            await client.Lookup.Bvn.VerifyBvnOtpAsync("sess-1", new VerifyBvnOtpRequest { Method = method });

            http.SingleRequest.Header("x-session-id").ShouldBe("sess-1");
            http.SingleRequest.Body.ShouldBe($$"""{"method":"{{method}}"}""");
        }

        [Fact]
        public async Task VerifyBvnOtpAsync_sends_phone_number_with_email()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");

            await client.Lookup.Bvn.VerifyBvnOtpAsync("sess-1", new VerifyBvnOtpRequest { Method = "email", PhoneNumber = "0801" });

            http.SingleRequest.Header("x-session-id").ShouldBe("sess-1");
            http.SingleRequest.Body.ShouldBe("""{"method":"email","phone_number":"0801"}""");
        }

        [Fact]
        public async Task VerifyBvnOtpAsync_requires_the_method()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Bvn.VerifyBvnOtpAsync("sess-1", new VerifyBvnOtpRequest()));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith("method is required.");
            http.Requests.ShouldBeEmpty();
        }
    }
}
