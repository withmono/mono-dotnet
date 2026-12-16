using System;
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
    public class ConnectPartnersResourceTests
    {
        private const string SessionId = "sess_aychsq6skstpejxt86gyynkc";

        // https://docs.mono.co/api/bank-data/partners-api/commit-session (also Reauth Login's example)
        private const string CodeJson = """
            {
              "status": "successful",
              "message": "Request completed successfully",
              "timestamp": "2025-05-13T10:50:35.426Z",
            	"responseCode": 99,
            	"data": {
            	  "code": "code_euTJM7yOuohSpSFVoBtc"
            	}
            }
            """;

        // https://docs.mono.co/api/bank-data/partners-api/commit-session (400)
        private const string InvalidOtpJson = """
            {
              "status": "failed",
              "message": "Invalid OTP Sent",
              "responseCode": 400,
              "data": null
            }
            """;

        // https://docs.mono.co/api/bank-data/partners-api/create-session
        private const string CreateSessionJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-07-02T11:53:46.781Z",
                "data": {
                    "session": {
                        "expiresAt": "2025-07-02T12:03:46.775Z",
                        "id": "sess_vmx9qk1qmwmw8tgmad460fg7",
                        "scope": "financial_data",
                        "institution": {
                            "id": "5f2d08bf60b92e2888287704",
                            "identifier": "mono.connections.kudabank",
                            "name": "Kuda Bank"
                        }
                    },
                    "ui": {
                        "form": [
                            {
                                "_id": "60d071adf73e6468062ae8f9",
                                "name": "username",
                                "contentType": "string",
                                "position": 0,
                                "created_at": "2021-06-21T11:02:05.305Z",
                                "updated_at": "2023-09-20T14:05:28.113Z",
                                "__v": 0,
                                "hint": "Username",
                                "label": "Username"
                            },
                            {
                                "_id": "60d071adf73e6468062ae8fb",
                                "name": "password",
                                "contentType": "password",
                                "position": 1,
                                "created_at": "2021-06-21T11:02:05.313Z",
                                "updated_at": "2023-09-20T14:05:28.113Z",
                                "__v": 0,
                                "hint": "Password",
                                "label": "Password"
                            }
                        ],
                        "title": "Log in to KudaBank"
                    }
                }
            }
            """;

        // Partners integration guide, step 2 (expiresAt is a number there).
        private const string CreateSessionGuideJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-05-13T12:25:49.020Z",
                "data": {
                    "session": {
                        "id": "session_id",
                        "scope": "financial_data",
                        "expiresAt": 1605101689897,
                        "institution": {
                            "id": "institution_id",
                            "name": "institution_name",
                            "identifier": "institution_identifier"
                        }
                    },
                    "ui": {
                        "title": "Log in to GTBank",
                        "form": [
                            {
                                "type": "elements.input",
                                "name": "username",
                                "hint": "UserID, Account Number, Phone Number",
                                "contentType": "string"
                            },
                            {
                                "type": "elements.input",
                                "name": "password",
                                "hint": "Password",
                                "contentType": "password"
                            }
                        ]
                    }
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/partners-api/login
        private const string LoginJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-07-02T11:53:46.781Z",
                "data": {
                    "login": {
                        "expiresAt": "2025-07-02T12:03:46.775Z",
                        "id": "sess_vmx9qk1qmwmw8tgmad460fg7",
                        "scope": "financial_data",
                        "institution": {
                            "id": "5f2d08bf60b92e2888287704",
                            "identifier": "mono.connections.kudabank",
                            "name": "Kuda Bank"
                        }
                    },
                    "ui": {
                        "form": [
                            {
                                "_id": "60d071adf73e6468062ae8f9",
                                "name": "username",
                                "contentType": "string",
                                "position": 0,
                                "created_at": "2021-06-21T11:02:05.305Z",
                                "updated_at": "2023-09-20T14:05:28.113Z",
                                "__v": 0,
                                "hint": "Username",
                                "label": "Username"
                            },
                            {
                                "_id": "60d071adf73e6468062ae8fb",
                                "name": "password",
                                "contentType": "password",
                                "position": 1,
                                "created_at": "2021-06-21T11:02:05.313Z",
                                "updated_at": "2023-09-20T14:05:28.113Z",
                                "__v": 0,
                                "hint": "Password",
                                "label": "Password"
                            }
                        ],
                        "title": "Log in to KudaBank"
                    }
                }
            }
            """;

        // Partners integration guide, step 3: the three login outcomes.
        private const string LoginSingleAccountJson = """
            {
                "status": "successful",
                "message": "Login successful",
                "timestamp": "2025-05-13T12:26:02.404Z",
                "responseCode": 99,
                "data": {
                    "code": "code_au5w62egpzggouybo83i5spg"
                }
            }
            """;

        private const string LoginMultipleAccountsJson = """
            {
                "status": "successful",
                "message": "Multiple accounts found",
                "timestamp": "2025-05-13T12:26:02.404Z",
                "responseCode": 101,
                "data": {
                    "accounts": [
                        {
                            "accountNumber": "0131883461",
                            "name": "Samuel Olamide",
                            "type": "SAVINGS_ACCOUNT",
                            "currency": "NGN",
                            "status": "active",
                            "balance": 10000000
                        }
                    ]
                }
            }
            """;

        private const string LoginFurtherInputJson = """
            {
                "status": "successful",
                "message": "OTP required",
                "timestamp": "2025-05-13T12:26:02.404Z",
                "responseCode": 102,
                "data": {
                    "userInput": {
                        "title": "Please input OTP sent to you",
                        "form": [
                            {
                                "type": "elements.input",
                                "name": "otp",
                                "hint": "Please don't share this one time password",
                                "contentType": "string"
                            }
                        ]
                    }
                }
            }
            """;

        // Partners reauth guide: Reauth Login with the response code inside data.
        private const string ReauthLoginGuideJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-05-13T12:26:02.404Z",
                "data": {
                    "responseCode": 99,
                    "code": "code_geiyk72og91xl2rox16b4emc"
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/partners-api/reauth-session ("No OTP required")
        private const string ReauthSessionJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-05-13T12:26:36.853Z",
                "data": {
                    "responseCode": 99,
                    "code": "code_q90t4ar2uriet5ey4rs22v0x"
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/partners-api/reauth-session ("OTP required")
        private const string ReauthSessionOtpJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-07-04T13:52:45.106Z",
                "data": {
                    "responseCode": 102,
                    "userInput": {
                        "title": "Please enter the otp sent to ***********50",
                        "form": [
                            {
                                "type": "elements.input",
                                "name": "otp",
                                "hint": "Enter OTP",
                                "contentType": "password",
                                "maxLength": 5
                            }
                        ]
                    },
                    "session": {
                        "expiresAt": "2025-07-04T14:02:44.763Z",
                        "id": "sess_n0shjv4t6vpa4qf5m4n5bjpe",
                        "scope": "financial_data",
                        "institution": {
                            "id": "5f2d08bf60b92e2888287704",
                            "nibssBankCode": "090267",
                            "identifier": "mono.connections.kudabank",
                            "name": "Kuda Bank"
                        }
                    }
                }
            }
            """;

        // https://docs.mono.co/api/bank-data/partners-api/sandbox-credentials
        private const string SandboxJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-05-13T11:13:15.842Z",
                "data": {
                    "credentials": [
                        {
                            "hasMultipleAccounts": false,
                            "values": {
                                "username": "test-user@gmail.com",
                                "password": "123456"
                            }
                        },
                        {
                            "hasMultipleAccounts": true,
                            "values": {
                                "username": "test-user-1@gmail.com",
                                "password": "123456"
                            }
                        },
                        {
                            "hasMultipleAccounts": false,
                            "values": {
                                "username": "user_good",
                                "password": "123456"
                            }
                        },
                        {
                            "hasMultipleAccounts": true,
                            "values": {
                                "username": "user_good_1",
                                "password": "123456"
                            }
                        }
                    ],
                    "inputs": []
                }
            }
            """;

        private static void ShouldBeKudaSession(ConnectPartnersSession? session, string id, string expiresAt)
        {
            session.ShouldNotBeNull();
            session.Id.ShouldBe(id);
            session.Scope.ShouldBe("financial_data");
            session.ExpiresAt.ShouldNotBeNull().Value<string>().ShouldBe(expiresAt);
            var institution = session.Institution.ShouldNotBeNull();
            institution.Id.ShouldBe("5f2d08bf60b92e2888287704");
            institution.Identifier.ShouldBe("mono.connections.kudabank");
            institution.Name.ShouldBe("Kuda Bank");
            session.AdditionalProperties.ShouldBeEmpty();
        }

        private static void ShouldBeKudaLoginForm(ConnectPartnersForm? ui)
        {
            ui.ShouldNotBeNull();
            ui.Title.ShouldBe("Log in to KudaBank");
            var form = ui.Form.ShouldNotBeNull();
            form.Count.ShouldBe(2);
            form[0].Id.ShouldBe("60d071adf73e6468062ae8f9");
            form[0].Name.ShouldBe("username");
            form[0].ContentType.ShouldBe("string");
            form[0].Position.ShouldBe(0);
            form[0].CreatedAt.ShouldBe("2021-06-21T11:02:05.305Z");
            form[0].UpdatedAt.ShouldBe("2023-09-20T14:05:28.113Z");
            form[0].Version.ShouldBe(0);
            form[0].Hint.ShouldBe("Username");
            form[0].Label.ShouldBe("Username");
            form[0].Type.ShouldBeNull();
            form[0].MaxLength.ShouldBeNull();
            form[0].AdditionalProperties.ShouldBeEmpty();
            form[1].Id.ShouldBe("60d071adf73e6468062ae8fb");
            form[1].Name.ShouldBe("password");
            form[1].ContentType.ShouldBe("password");
            form[1].Position.ShouldBe(1);
            form[1].CreatedAt.ShouldBe("2021-06-21T11:02:05.313Z");
            form[1].Hint.ShouldBe("Password");
            form[1].Label.ShouldBe("Password");
            ui.AdditionalProperties.ShouldBeEmpty();
        }

        // ---- Commit Session ----

        [Fact]
        public async Task CommitSessionAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CodeJson);

            var response = await client.Connect.Partners.CommitSessionAsync(
                SessionId,
                new CommitSessionRequest { AccountNumber = "2000123456", Otp = "123456", Answer = "dog" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/connect/commit");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBe(SessionId);
            request.ShouldHaveJsonBody("""{"accountNumber":"2000123456","otp":"123456","answer":"dog"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            response.ResponseCode.ShouldBe("99");
            var data = response.Data.ShouldNotBeNull();
            data.Code.ShouldBe("code_euTJM7yOuohSpSFVoBtc");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CommitSessionAsync_omits_unset_fields_and_sends_extra_fields()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CodeJson);
            var body = new CommitSessionRequest { AccountNumber = "0131883461" };
            body.AdditionalProperties["pin"] = "1234";

            await client.Connect.Partners.CommitSessionAsync(SessionId, body);

            http.SingleRequest.ShouldHaveJsonBody("""{"accountNumber":"0131883461","pin":"1234"}""");
        }

        [Fact]
        public async Task CommitSessionAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InvalidOtpJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Connect.Partners.CommitSessionAsync(SessionId, new CommitSessionRequest { AccountNumber = "2000123456", Otp = "0" }));

            ex.ApiMessage.ShouldBe("Invalid OTP Sent");
            ex.Status.ShouldBe("failed");
            ex.ResponseCode.ShouldBe("400");
        }

        [Theory]
        [InlineData("accountNumber")]
        public async Task CommitSessionAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = new CommitSessionRequest { AccountNumber = "2000123456", Otp = "123456", Answer = "dog" };
            switch (wireName)
            {
                case "accountNumber": body.AccountNumber = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Partners.CommitSessionAsync(SessionId, body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task CommitSessionAsync_maps_the_response_code_inside_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Request completed successfully","data":{"responseCode":99,"code":"code_euTJM7yOuohSpSFVoBtc"}}""");

            var response = await client.Connect.Partners.CommitSessionAsync(
                SessionId, new CommitSessionRequest { AccountNumber = "2000123456" });

            var data = response.Data.ShouldNotBeNull();
            data.ResponseCode.ShouldBe(99);
            data.Code.ShouldBe("code_euTJM7yOuohSpSFVoBtc");
            data.AdditionalProperties.ShouldBeEmpty();
            response.ResponseCode.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CommitSessionAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Partners.CommitSessionAsync(SessionId, null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Create Account Linking Session ----

        [Fact]
        public async Task CreateAccountLinkingSessionAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateSessionJson);

            var response = await client.Connect.Partners.CreateAccountLinkingSessionAsync(new CreateAccountLinkingSessionRequest
            {
                Institution = "5f2d08bf60b92e2888287704",
                AuthMethod = "mobile_banking",
                Scope = "financial_data",
                Customer = new CreateAccountLinkingSessionCustomer { Name = "Samuel Olamide", Email = "samuel@neem.com" },
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/connect/session");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBeNull();
            request.ShouldHaveJsonBody("""
                {
                    "institution": "5f2d08bf60b92e2888287704",
                    "auth_method": "mobile_banking",
                    "scope": "financial_data",
                    "customer": {
                        "name": "Samuel Olamide",
                        "email": "samuel@neem.com"
                    }
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            ShouldBeKudaSession(data.Session, "sess_vmx9qk1qmwmw8tgmad460fg7", "2025-07-02T12:03:46.775Z");
            ShouldBeKudaLoginForm(data.Ui);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateAccountLinkingSessionAsync_sends_a_customer_id_and_maps_the_guide_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateSessionGuideJson);

            var response = await client.Connect.Partners.CreateAccountLinkingSessionAsync(new CreateAccountLinkingSessionRequest
            {
                Scope = "financial_data",
                Customer = new CreateAccountLinkingSessionCustomer { Id = "682dd53a74682beb490a0ed4" },
            });

            http.SingleRequest.ShouldHaveJsonBody("""{"scope":"financial_data","customer":{"id":"682dd53a74682beb490a0ed4"}}""");
            var data = response.Data.ShouldNotBeNull();
            var session = data.Session.ShouldNotBeNull();
            session.Id.ShouldBe("session_id");
            session.ExpiresAt.ShouldNotBeNull().Value<long>().ShouldBe(1605101689897L);
            session.Institution.ShouldNotBeNull().Name.ShouldBe("institution_name");
            var ui = data.Ui.ShouldNotBeNull();
            ui.Title.ShouldBe("Log in to GTBank");
            var form = ui.Form.ShouldNotBeNull();
            form.Count.ShouldBe(2);
            form[0].Type.ShouldBe("elements.input");
            form[0].Name.ShouldBe("username");
            form[0].Hint.ShouldBe("UserID, Account Number, Phone Number");
            form[0].ContentType.ShouldBe("string");
            form[1].ContentType.ShouldBe("password");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("customer")]
        [InlineData("scope")]
        public async Task CreateAccountLinkingSessionAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = new CreateAccountLinkingSessionRequest
            {
                Customer = new CreateAccountLinkingSessionCustomer { Name = "Samuel Olamide", Email = "samuel@neem.com" },
                Scope = "financial_data",
            };
            switch (wireName)
            {
                case "customer": body.Customer = null; break;
                case "scope": body.Scope = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Partners.CreateAccountLinkingSessionAsync(body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateAccountLinkingSessionAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Partners.CreateAccountLinkingSessionAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Login ----

        [Fact]
        public async Task LoginAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LoginJson);

            var response = await client.Connect.Partners.LoginAsync(
                "sess_vmx9qk1qmwmw8tgmad460fg7",
                new LoginRequest { Username = "2000123456", Password = "******" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/connect/login");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBe("sess_vmx9qk1qmwmw8tgmad460fg7");
            request.ShouldHaveJsonBody("""{"username":"2000123456","password":"******"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            ShouldBeKudaSession(data.Login, "sess_vmx9qk1qmwmw8tgmad460fg7", "2025-07-02T12:03:46.775Z");
            ShouldBeKudaLoginForm(data.Ui);
            data.Code.ShouldBeNull();
            data.Accounts.ShouldBeNull();
            data.UserInput.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task LoginAsync_maps_a_completed_login()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LoginSingleAccountJson);

            var response = await client.Connect.Partners.LoginAsync(SessionId, new LoginRequest { Username = "user_good", Password = "123456" });

            response.Message.ShouldBe("Login successful");
            response.ResponseCode.ShouldBe("99");
            response.Data.ShouldNotBeNull().Code.ShouldBe("code_au5w62egpzggouybo83i5spg");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task LoginAsync_maps_multiple_accounts()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LoginMultipleAccountsJson);

            var response = await client.Connect.Partners.LoginAsync(SessionId, new LoginRequest { Username = "user_good_1", Password = "123456" });

            response.ResponseCode.ShouldBe("101");
            var data = response.Data.ShouldNotBeNull();
            data.Code.ShouldBeNull();
            var account = data.Accounts.ShouldNotBeNull().ShouldHaveSingleItem();
            account.AccountNumber.ShouldBe("0131883461");
            account.Name.ShouldBe("Samuel Olamide");
            account.Type.ShouldBe("SAVINGS_ACCOUNT");
            account.Currency.ShouldBe("NGN");
            account.Status.ShouldBe("active");
            account.Balance.ShouldBe(10000000m);
            account.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task LoginAsync_maps_a_request_for_further_input()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LoginFurtherInputJson);

            var response = await client.Connect.Partners.LoginAsync(SessionId, new LoginRequest { Username = "u", Password = "p" });

            response.Message.ShouldBe("OTP required");
            response.ResponseCode.ShouldBe("102");
            var input = response.Data.ShouldNotBeNull().UserInput.ShouldNotBeNull();
            input.Title.ShouldBe("Please input OTP sent to you");
            var field = input.Form.ShouldNotBeNull().ShouldHaveSingleItem();
            field.Type.ShouldBe("elements.input");
            field.Name.ShouldBe("otp");
            field.Hint.ShouldBe("Please don't share this one time password");
            field.ContentType.ShouldBe("string");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task LoginAsync_sends_institution_specific_fields()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LoginSingleAccountJson);
            var body = new LoginRequest { Username = "u", Password = "p" };
            body.AdditionalProperties["pin"] = "1234";

            await client.Connect.Partners.LoginAsync(SessionId, body);

            http.SingleRequest.ShouldHaveJsonBody("""{"username":"u","password":"p","pin":"1234"}""");
        }

        [Fact]
        public async Task LoginAsync_sends_the_python_golden_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LoginJson);

            await client.Connect.Partners.LoginAsync(
                "sess_vmx9qk1qmwmw8tgmad460fg7", new LoginRequest { Username = "2000123456", Password = "secret" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/connect/login");
            request.Header("x-session-id").ShouldBe("sess_vmx9qk1qmwmw8tgmad460fg7");
            request.ShouldHaveJsonBody("""{"username": "2000123456", "password": "secret"}""");
        }

        [Fact]
        public async Task LoginAsync_maps_the_response_code_inside_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Request completed successfully","data":{"responseCode":101,"accounts":[{"accountNumber":"0131883461","name":"Samuel Olamide","type":"SAVINGS_ACCOUNT","currency":"NGN","status":"active","balance":10000000}]}}""");

            var response = await client.Connect.Partners.LoginAsync(
                SessionId, new LoginRequest { Username = "user_good_1", Password = "123456" });

            var data = response.Data.ShouldNotBeNull();
            data.ResponseCode.ShouldBe(101);
            data.Accounts.ShouldNotBeNull().ShouldHaveSingleItem().AccountNumber.ShouldBe("0131883461");
            data.AdditionalProperties.ShouldBeEmpty();
            response.ResponseCode.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("username")]
        [InlineData("password")]
        public async Task LoginAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = new LoginRequest { Username = "2000123456", Password = "secret" };
            switch (wireName)
            {
                case "username": body.Username = null; break;
                case "password": body.Password = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Partners.LoginAsync(SessionId, body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task LoginAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Partners.LoginAsync(SessionId, null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Reauth Login ----

        [Fact]
        public async Task ReauthLoginAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CodeJson);

            var response = await client.Connect.Partners.ReauthLoginAsync(
                "sess_n0shjv4t6vpa4qf5m4n5bjpe",
                new ReauthLoginRequest { Username = "2000123456", Password = "******" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/connect/reauth/login");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBe("sess_n0shjv4t6vpa4qf5m4n5bjpe");
            request.ShouldHaveJsonBody("""{"username":"2000123456","password":"******"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            response.ResponseCode.ShouldBe("99");
            var data = response.Data.ShouldNotBeNull();
            data.Code.ShouldBe("code_euTJM7yOuohSpSFVoBtc");
            data.ResponseCode.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task ReauthLoginAsync_maps_the_guide_response_with_the_response_code_in_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(ReauthLoginGuideJson);

            var response = await client.Connect.Partners.ReauthLoginAsync(
                SessionId, new ReauthLoginRequest { Username = "samuel@neem.com", Password = "pass1234567890?" });

            var data = response.Data.ShouldNotBeNull();
            data.ResponseCode.ShouldBe(99);
            data.Code.ShouldBe("code_geiyk72og91xl2rox16b4emc");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task ReauthLoginAsync_sends_the_python_golden_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CodeJson);

            await client.Connect.Partners.ReauthLoginAsync(
                "sess_vmx9qk1qmwmw8tgmad460fg7", new ReauthLoginRequest { Username = "2000123456", Password = "secret" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/connect/reauth/login");
            request.Header("x-session-id").ShouldBe("sess_vmx9qk1qmwmw8tgmad460fg7");
            request.ShouldHaveJsonBody("""{"username": "2000123456", "password": "secret"}""");
        }

        [Theory]
        [InlineData("username")]
        [InlineData("password")]
        public async Task ReauthLoginAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = new ReauthLoginRequest { Username = "2000123456", Password = "secret" };
            switch (wireName)
            {
                case "username": body.Username = null; break;
                case "password": body.Password = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Partners.ReauthLoginAsync(SessionId, body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task ReauthLoginAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Partners.ReauthLoginAsync(SessionId, null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Reauth Session ----

        [Fact]
        public async Task ReauthSessionAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(ReauthSessionJson);

            var response = await client.Connect.Partners.ReauthSessionAsync(new ReauthSessionRequest { Account = "adcsjudiiwondfwffqa" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/connect/reauth/session");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBeNull();
            request.ShouldHaveJsonBody("""{"account":"adcsjudiiwondfwffqa"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            data.ResponseCode.ShouldBe(99);
            data.Code.ShouldBe("code_q90t4ar2uriet5ey4rs22v0x");
            data.UserInput.ShouldBeNull();
            data.Session.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task ReauthSessionAsync_maps_the_otp_required_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(ReauthSessionOtpJson);

            var response = await client.Connect.Partners.ReauthSessionAsync(new ReauthSessionRequest { Account = "acc_1" });

            var data = response.Data.ShouldNotBeNull();
            data.ResponseCode.ShouldBe(102);
            data.Code.ShouldBeNull();
            var input = data.UserInput.ShouldNotBeNull();
            input.Title.ShouldBe("Please enter the otp sent to ***********50");
            var field = input.Form.ShouldNotBeNull().ShouldHaveSingleItem();
            field.Type.ShouldBe("elements.input");
            field.Name.ShouldBe("otp");
            field.Hint.ShouldBe("Enter OTP");
            field.ContentType.ShouldBe("password");
            field.MaxLength.ShouldBe(5);
            field.AdditionalProperties.ShouldBeEmpty();
            ShouldBeKudaSession(data.Session, "sess_n0shjv4t6vpa4qf5m4n5bjpe", "2025-07-04T14:02:44.763Z");
            data.Session!.Institution!.NibssBankCode.ShouldBe("090267");
            data.Session.Institution.AdditionalProperties.ShouldBeEmpty();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("account")]
        public async Task ReauthSessionAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = new ReauthSessionRequest { Account = "65c4c03aa66a95b572cb5a86" };
            switch (wireName)
            {
                case "account": body.Account = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Partners.ReauthSessionAsync(body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task ReauthSessionAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Connect.Partners.ReauthSessionAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // ---- Retrieve Sandbox Credentials ----

        [Fact]
        public async Task RetrieveSandboxCredentialsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(SandboxJson);

            var response = await client.Connect.Partners.RetrieveSandboxCredentialsAsync(SessionId);

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/connect/sandbox");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBe(SessionId);
            (request.Body ?? string.Empty).ShouldBeEmpty();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            var credentials = data.Credentials.ShouldNotBeNull();
            credentials.Count.ShouldBe(4);
            credentials[0].HasMultipleAccounts.ShouldBe(false);
            credentials[0].Values.ShouldNotBeNull().Username.ShouldBe("test-user@gmail.com");
            credentials[0].Values!.Password.ShouldBe("123456");
            credentials[0].Values!.AdditionalProperties.ShouldBeEmpty();
            credentials[0].AdditionalProperties.ShouldBeEmpty();
            credentials[1].HasMultipleAccounts.ShouldBe(true);
            credentials[1].Values.ShouldNotBeNull().Username.ShouldBe("test-user-1@gmail.com");
            credentials[2].HasMultipleAccounts.ShouldBe(false);
            credentials[2].Values.ShouldNotBeNull().Username.ShouldBe("user_good");
            credentials[3].HasMultipleAccounts.ShouldBe(true);
            credentials[3].Values.ShouldNotBeNull().Username.ShouldBe("user_good_1");
            data.Inputs.ShouldBeOfType<JArray>().ShouldBeEmpty();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        // ---- x-session-id ----

        public static TheoryData<Func<IMonoClient, string, RequestOptions?, Task>> SessionOperations() => new()
        {
            (c, s, o) => c.Connect.Partners.CommitSessionAsync(s, new CommitSessionRequest { AccountNumber = "1" }, o),
            (c, s, o) => c.Connect.Partners.LoginAsync(s, new LoginRequest { Username = "u", Password = "p" }, o),
            (c, s, o) => c.Connect.Partners.ReauthLoginAsync(s, new ReauthLoginRequest { Username = "u", Password = "p" }, o),
            (c, s, o) => c.Connect.Partners.RetrieveSandboxCredentialsAsync(s, o),
        };

        [Theory]
        [MemberData(nameof(SessionOperations))]
        public async Task Session_id_is_required(Func<IMonoClient, string, RequestOptions?, Task> call)
        {
            var (client, http) = MonoTestClient.Create();

            foreach (var value in new string?[] { null, "", " " })
            {
                var ex = await Should.ThrowAsync<ArgumentException>(() => call(client, value!, null));
                ex.ParamName.ShouldBe("sessionId");
            }

            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [MemberData(nameof(SessionOperations))]
        public async Task Session_id_can_be_overridden_by_request_options(Func<IMonoClient, string, RequestOptions?, Task> call)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");

            await call(client, "sess_argument", new RequestOptions { SessionId = "sess_option" });

            http.SingleRequest.Header("x-session-id").ShouldBe("sess_option");
        }
    }
}
