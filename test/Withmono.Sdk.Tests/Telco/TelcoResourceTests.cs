using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Telco;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Telco
{
    public class TelcoResourceTests
    {
        // The bare error body documented on the Telco pages (400 on balances/details/identity/OTP, 500 on
        // token exchange/transactions).
        private const string BareErrorJson = """
            {
              "message": "Invalid provider supplied."
            }
            """;

        // Example response from https://docs.mono.co/api/telco-data/balances. The page prints it as a
        // JavaScript literal (unquoted keys, trailing commas and semicolon); this is the same data as JSON.
        private const string BalancesJson = """
            [
                {
                    "_id": "630df07fefa85f123c84ce84",
                    "name": "Main Balance",
                    "type": "currency",
                    "value": 7659,
                    "unit": "ngn"
                },
                {
                    "_id": "630df07fefa85f123c84ce85",
                    "name": "Roaming Bundle",
                    "type": "voice",
                    "value": 300,
                    "unit": "minutes"
                },
                {
                    "_id": "630df07fefa85f123c84ce86",
                    "name": "GoodyBag Social Bundle",
                    "type": "data",
                    "value": 11.15,
                    "unit": "gb"
                },
                {
                    "_id": "630df07fefa85f123c84ce87",
                    "name": "Airtime Bonus",
                    "type": "currency",
                    "value": 1550000,
                    "unit": "ngn"
                },
                {
                    "_id": "630df07fefa85f123c84ce88",
                    "name": "Data Bundle",
                    "type": "data",
                    "value": 16.39,
                    "unit": "gb"
                }
            ]
            """;

        // Example response from https://docs.mono.co/api/telco-data/details
        private const string DetailsJson = """
            {
              "meta": {
                "data_status": "AVAILABLE",
                "auth_method": "mobile_banking"
              },
              "account": {
                "_id": "630484cdca8f9f1a91234567",
                "institution": {
                  "name": "Mtn",
                  "type": "PERSONAL_BANKING"
                },
                "name": "KING KUNTA",
                "accountNumber": "+2347012345678",
                "type": "telecom_account",
                "balance": 7659,
                "currency": "NGN",
                "bvn": null
              }
            }
            """;

        // Example response from https://docs.mono.co/api/telco-data/identity
        private const string IdentityJson = """
            {
                "fullName": "SAMUEL OLAMIDE NOMO",
                "phone": "+2347033445599",
                "gender": "male",
                "bvn": null,
                "dob": "1997-08-07T00:00:00.000Z",
                "created_at": "2024-07-17T11:16:49.632Z",
                "updated_at": "2024-07-17T11:16:49.632Z"
            }
            """;

        // Example response from https://docs.mono.co/api/telco-data/login
        private const string LoginJson = """
            {
              "status": "successful",
              "data": {
                "session_id": "4YM7TXtvU1viUWFH",
                "result": {
                  "title": "Please enter the OTP sent to your phone",
                  "form": [
                    {
                      "type": "elements.input",
                      "name": "otp",
                      "hint": "Enter OTP",
                      "contentType": "password",
                      "minLength": 6,
                      "maxLength": 6
                    }
                  ]
                }
              }
            }
            """;

        // Example response from https://docs.mono.co/api/telco-data/otp-verification
        private const string OtpVerificationJson = """
            {
              "status": "successful",
              "data": {
                "code": "code_AwEo6hTHJtUiKE99r1ca"
              }
            }
            """;

        // Example response from https://docs.mono.co/api/telco-data/token-exchange
        private const string TokenExchangeJson = """
            {
              "id": "5f171a530295e231abca1153"
            }
            """;

        // Example response from https://docs.mono.co/api/telco-data/transactions
        private const string TransactionsJson = """
            {
              "paging": {
                "total": 25,
                "page": 1,
                "previous": null,
                "next": "https://api.withmono.com/v2/accounts/62f15763982abb0d25e1fefd/transactions?page=2"
              },
              "data": [
                {
                  "_id": "62f15769982abb0d25e1ff8b",
                  "type": "debit",
                  "amount": 500000,
                  "narration": "20GB Monthly Plan",
                  "balance": 7659,
                  "date": "2022-07-26T16:20:37.000Z",
                  "currency": "NGN"
                },
                {
                  "_id": "62f15769982abb0d25e1ff8c",
                  "type": "credit",
                  "amount": 500000,
                  "narration": "VTU",
                  "balance": 507660,
                  "date": "2022-07-26T16:16:17.000Z",
                  "currency": "NGN"
                },
                {
                  "_id": "62f15769982abb0d25e1ff8d",
                  "type": "debit",
                  "amount": 150000,
                  "narration": "6GB Weekly Plan",
                  "balance": 7659,
                  "date": "2022-07-24T18:47:44.000Z",
                  "currency": "NGN"
                }
              ]
            }
            """;

        private static void ShouldBeTheBareError(MonoApiException ex, HttpStatusCode statusCode)
        {
            ex.StatusCode.ShouldBe(statusCode);
            ex.ApiMessage.ShouldBe("Invalid provider supplied.");
            ex.Status.ShouldBeNull();
            ex.RawBody.ShouldBe(BareErrorJson);
            ex.Message.ShouldContain("Invalid provider supplied.");
        }

        // ---- Balances ----

        [Fact]
        public async Task TelcoBalancesAsync_sends_the_documented_request_and_maps_the_bare_array()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BalancesJson);

            var response = await client.Telco.TelcoBalancesAsync("62f15763982abb0d25e1fefd");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/62f15763982abb0d25e1fefd/balances");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();

            response.Status.ShouldBeNull();
            response.Message.ShouldBeNull();
            response.Pagination.ShouldBeNull();
            var data = response.Data.ShouldNotBeNull();
            data.Count.ShouldBe(5);
            data[0].Id.ShouldBe("630df07fefa85f123c84ce84");
            data[0].Name.ShouldBe("Main Balance");
            data[0].Type.ShouldBe("currency");
            data[0].Value.ShouldBe(7659m);
            data[0].Unit.ShouldBe("ngn");
            data[0].AdditionalProperties.ShouldBeEmpty();
            data[1].Id.ShouldBe("630df07fefa85f123c84ce85");
            data[1].Name.ShouldBe("Roaming Bundle");
            data[1].Type.ShouldBe("voice");
            data[1].Value.ShouldBe(300m);
            data[1].Unit.ShouldBe("minutes");
            data[2].Id.ShouldBe("630df07fefa85f123c84ce86");
            data[2].Name.ShouldBe("GoodyBag Social Bundle");
            data[2].Type.ShouldBe("data");
            data[2].Value.ShouldBe(11.15m);
            data[2].Unit.ShouldBe("gb");
            data[3].Id.ShouldBe("630df07fefa85f123c84ce87");
            data[3].Name.ShouldBe("Airtime Bonus");
            data[3].Value.ShouldBe(1550000m);
            data[3].Unit.ShouldBe("ngn");
            data[4].Id.ShouldBe("630df07fefa85f123c84ce88");
            data[4].Name.ShouldBe("Data Bundle");
            data[4].Value.ShouldBe(16.39m);
            data[4].Unit.ShouldBe("gb");
            response.RawBody.ShouldBe(BalancesJson);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task TelcoBalancesAsync_rejects_a_missing_account_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Telco.TelcoBalancesAsync(id!));

            ex.ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoBalancesAsync_surfaces_the_documented_bare_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BareErrorJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Telco.TelcoBalancesAsync("acc_1"));

            ShouldBeTheBareError(ex, HttpStatusCode.BadRequest);
        }

        // ---- Details ----

        [Fact]
        public async Task TelcoDetailsAsync_sends_the_documented_request_and_maps_the_unenveloped_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DetailsJson);

            var response = await client.Telco.TelcoDetailsAsync("630484cdca8f9f1a91234567");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/630484cdca8f9f1a91234567");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBeNull();
            response.Message.ShouldBeNull();
            response.Pagination.ShouldBeNull();
            var data = response.Data.ShouldNotBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            var meta = data.Meta.ShouldNotBeNull();
            meta.DataStatus.ShouldBe("AVAILABLE");
            meta.AuthMethod.ShouldBe("mobile_banking");
            meta.AdditionalProperties.ShouldBeEmpty();
            var account = data.Account.ShouldNotBeNull();
            account.Id.ShouldBe("630484cdca8f9f1a91234567");
            account.Name.ShouldBe("KING KUNTA");
            account.AccountNumber.ShouldBe("+2347012345678");
            account.Type.ShouldBe("telecom_account");
            account.Balance.ShouldBe(7659m);
            account.Currency.ShouldBe("NGN");
            account.Bvn.ShouldBeNull(); // explicit JSON null becomes a C# null
            account.AdditionalProperties.ShouldBeEmpty();
            var institution = account.Institution.ShouldNotBeNull();
            institution.Name.ShouldBe("Mtn");
            institution.Type.ShouldBe("PERSONAL_BANKING");
            institution.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task TelcoDetailsAsync_rejects_a_missing_account_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Telco.TelcoDetailsAsync(id!));

            ex.ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoDetailsAsync_surfaces_the_documented_bare_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BareErrorJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Telco.TelcoDetailsAsync("acc_1"));

            ShouldBeTheBareError(ex, HttpStatusCode.BadRequest);
        }

        // ---- Identity ----

        [Fact]
        public async Task TelcoIdentityAsync_sends_the_documented_request_and_maps_the_unenveloped_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(IdentityJson);

            var response = await client.Telco.TelcoIdentityAsync("62f15763982abb0d25e1fefd");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/62f15763982abb0d25e1fefd/identity");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBeNull();
            var data = response.Data.ShouldNotBeNull();
            data.FullName.ShouldBe("SAMUEL OLAMIDE NOMO");
            data.Phone.ShouldBe("+2347033445599");
            data.Gender.ShouldBe("male");
            data.Bvn.ShouldBeNull(); // explicit JSON null becomes a C# null
            data.Dob.ShouldBe("1997-08-07T00:00:00.000Z");
            data.CreatedAt.ShouldBe("2024-07-17T11:16:49.632Z");
            data.UpdatedAt.ShouldBe("2024-07-17T11:16:49.632Z");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task TelcoIdentityAsync_rejects_a_missing_account_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Telco.TelcoIdentityAsync(id!));

            ex.ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoIdentityAsync_surfaces_the_documented_bare_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BareErrorJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Telco.TelcoIdentityAsync("acc_1"));

            ShouldBeTheBareError(ex, HttpStatusCode.BadRequest);
        }

        // ---- Login ----

        [Fact]
        public async Task TelcoLoginAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LoginJson);

            var response = await client.Telco.TelcoLoginAsync(new TelcoLoginRequest { Provider = "airtel", Phone = "08012345678" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/telecom/auth");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBeNull();
            request.Header("Content-Type").ShouldNotBeNull().ShouldStartWith("application/json");
            request.ShouldHaveJsonBody("""
                {
                  "provider": "airtel",
                  "phone": "08012345678"
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBeNull();
            var data = response.Data.ShouldNotBeNull();
            data.SessionId.ShouldBe("4YM7TXtvU1viUWFH");
            data.AdditionalProperties.ShouldBeEmpty();
            var result = data.Result.ShouldNotBeNull();
            result.Title.ShouldBe("Please enter the OTP sent to your phone");
            result.AdditionalProperties.ShouldBeEmpty();
            var field = result.Form.ShouldNotBeNull().ShouldHaveSingleItem();
            field.Type.ShouldBe("elements.input");
            field.Name.ShouldBe("otp");
            field.Hint.ShouldBe("Enter OTP");
            field.ContentType.ShouldBe("password");
            field.MinLength.ShouldBe(6);
            field.MaxLength.ShouldBe(6);
            field.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoLoginAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Telco.TelcoLoginAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoLoginAsync_surfaces_the_documented_400()
        {
            const string body = """
                {
                  "status": "failed",
                  "message": "The MSISDN number, '7032839485', does not exist in the system."
                }
                """;
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(body, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Telco.TelcoLoginAsync(new TelcoLoginRequest { Provider = "mtn", Phone = "7032839485" }));

            ex.ApiMessage.ShouldBe("The MSISDN number, '7032839485', does not exist in the system.");
            ex.Status.ShouldBe("failed");
            ex.RawBody.ShouldBe(body);
        }

        // ---- OTP verification ----

        [Fact]
        public async Task TelcoOtpVerificationAsync_sends_the_session_id_header_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(OtpVerificationJson);

            var response = await client.Telco.TelcoOtpVerificationAsync(
                "4YM7TXtvU1viUWFH", new TelcoOtpVerificationRequest { Otp = "123654" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/telecom/verify");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBe("4YM7TXtvU1viUWFH");
            request.ShouldHaveJsonBody("""{"otp":"123654"}""");

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Code.ShouldBe("code_AwEo6hTHJtUiKE99r1ca");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task TelcoOtpVerificationAsync_rejects_a_missing_session_id(string? sessionId)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Telco.TelcoOtpVerificationAsync(sessionId!, new TelcoOtpVerificationRequest { Otp = "123654" }));

            ex.ParamName.ShouldBe("sessionId");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoOtpVerificationAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(
                () => client.Telco.TelcoOtpVerificationAsync("4YM7TXtvU1viUWFH", null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoOtpVerificationAsync_surfaces_the_documented_bare_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BareErrorJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Telco.TelcoOtpVerificationAsync("session", new TelcoOtpVerificationRequest { Otp = "000000" }));

            ShouldBeTheBareError(ex, HttpStatusCode.BadRequest);
        }

        // ---- Token exchange ----

        [Fact]
        public async Task TelcoTokenExchangeAsync_sends_the_documented_request_and_maps_the_unenveloped_body()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TokenExchangeJson);

            var response = await client.Telco.TelcoTokenExchangeAsync(
                new TelcoTokenExchangeRequest { Code = "code_AwEo6hTHJtUiKE99r1ca" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/accounts/auth");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBeNull();
            request.ShouldHaveJsonBody("""{"code":"code_AwEo6hTHJtUiKE99r1ca"}""");

            response.Status.ShouldBeNull();
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("5f171a530295e231abca1153");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoTokenExchangeAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Telco.TelcoTokenExchangeAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoTokenExchangeAsync_surfaces_the_documented_bare_500()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BareErrorJson, HttpStatusCode.InternalServerError);

            var ex = await Should.ThrowAsync<MonoServerException>(
                () => client.Telco.TelcoTokenExchangeAsync(new TelcoTokenExchangeRequest { Code = "code_x" }));

            ShouldBeTheBareError(ex, HttpStatusCode.InternalServerError);
            http.Requests.Count.ShouldBe(1);
        }

        // ---- Transactions ----

        [Fact]
        public async Task TelcoTransactionsAsync_sends_the_documented_request_and_maps_data_and_paging()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            var response = await client.Telco.TelcoTransactionsAsync("62f15763982abb0d25e1fefd");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/62f15763982abb0d25e1fefd/transactions");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();

            response.Status.ShouldBeNull();
            response.Message.ShouldBeNull();
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(25);
            pagination.Page.ShouldBe(1);
            pagination.Pages.ShouldBeNull();
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("https://api.withmono.com/v2/accounts/62f15763982abb0d25e1fefd/transactions?page=2");

            var data = response.Data.ShouldNotBeNull();
            data.Count.ShouldBe(3);
            data[0].Id.ShouldBe("62f15769982abb0d25e1ff8b");
            data[0].Type.ShouldBe("debit");
            data[0].Amount.ShouldBe(500000m);
            data[0].Narration.ShouldBe("20GB Monthly Plan");
            data[0].Balance.ShouldBe(7659m);
            data[0].Date.ShouldBe("2022-07-26T16:20:37.000Z");
            data[0].Currency.ShouldBe("NGN");
            data[0].AdditionalProperties.ShouldBeEmpty();
            data[1].Id.ShouldBe("62f15769982abb0d25e1ff8c");
            data[1].Type.ShouldBe("credit");
            data[1].Amount.ShouldBe(500000m);
            data[1].Narration.ShouldBe("VTU");
            data[1].Balance.ShouldBe(507660m);
            data[1].Date.ShouldBe("2022-07-26T16:16:17.000Z");
            data[1].Currency.ShouldBe("NGN");
            data[2].Id.ShouldBe("62f15769982abb0d25e1ff8d");
            data[2].Type.ShouldBe("debit");
            data[2].Amount.ShouldBe(150000m);
            data[2].Narration.ShouldBe("6GB Weekly Plan");
            data[2].Balance.ShouldBe(7659m);
            data[2].Date.ShouldBe("2022-07-24T18:47:44.000Z");
            data[2].Currency.ShouldBe("NGN");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoTransactionsAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Telco.TelcoTransactionsAsync("acc_1", new TelcoTransactionsQuery
            {
                Start = "01-10-2020",
                End = "07-10-2020",
                Narration = "VTU",
                Type = "debit",
                Paginate = false,
                Limit = 10,
                Page = 2,
            });

            http.SingleRequest.PathAndQuery.ShouldBe(
                "/v2/accounts/acc_1/transactions?start=01-10-2020&end=07-10-2020&narration=VTU&type=debit&paginate=false&limit=10&page=2");
        }

        [Fact]
        public async Task TelcoTransactionsAsync_sends_only_the_page_when_only_the_page_is_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Telco.TelcoTransactionsAsync("acc_1", new TelcoTransactionsQuery { Page = 3 });

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/accounts/acc_1/transactions?page=3");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task TelcoTransactionsAsync_rejects_a_missing_account_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Telco.TelcoTransactionsAsync(id!));

            ex.ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TelcoTransactionsAsync_surfaces_the_documented_bare_500()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BareErrorJson, HttpStatusCode.InternalServerError);

            var ex = await Should.ThrowAsync<MonoServerException>(() => client.Telco.TelcoTransactionsAsync("acc_1"));

            ShouldBeTheBareError(ex, HttpStatusCode.InternalServerError);
        }

        // ---- The documented flow ----

        [Fact]
        public async Task Login_otp_and_token_exchange_carry_the_session_id_and_code_between_steps()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LoginJson).EnqueueJson(OtpVerificationJson).EnqueueJson(TokenExchangeJson).EnqueueJson(DetailsJson);

            var login = await client.Telco.TelcoLoginAsync(new TelcoLoginRequest { Phone = "07082109281", Provider = "airtel" });
            var otp = await client.Telco.TelcoOtpVerificationAsync(
                login.Data!.SessionId!, new TelcoOtpVerificationRequest { Otp = "123654" });
            var exchange = await client.Telco.TelcoTokenExchangeAsync(new TelcoTokenExchangeRequest { Code = otp.Data!.Code });
            await client.Telco.TelcoDetailsAsync(exchange.Data!.Id!);

            http.Requests.Count.ShouldBe(4);
            http.Requests[1].Header("x-session-id").ShouldBe("4YM7TXtvU1viUWFH");
            http.Requests[2].ShouldHaveJsonBody("""{"code":"code_AwEo6hTHJtUiKE99r1ca"}""");
            http.Requests[3].PathAndQuery.ShouldBe("/v2/accounts/5f171a530295e231abca1153");
        }
    }
}
