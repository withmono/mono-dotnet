using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Prove;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Prove
{
    public class ProveResourceTests
    {
        // Example 404 shared by the blacklist, whitelist, fetch and revoke pages.
        private const string CustomerNotFoundJson = """
            {
                "status": "failed",
                "message": "Customer not found",
                "data": null
            }
            """;

        // The customer object shown on https://docs.mono.co/api/prove/fetch-customer-details and
        // https://docs.mono.co/api/prove/fetch-all-customer-details (identical on both pages).
        private const string CustomerJson = """
            {
                "id": "PRVJM0POABY04",
                "status": "active",
                "reference": "ref-9",
                "data_access": {
                    "last_access_date": null,
                    "start_date": null,
                    "end_date": null,
                    "type": "permanent"
                },
                "personal_info": {
                    "first_name": "SAMUEL",
                    "middle_name": "ABASS",
                    "last_name": "OLAMIDE",
                    "next_of_kin": {
                        "name": "Anita Olamide",
                        "email": "anita@neem.co",
                        "phoneNumber": "08012345678",
                        "relationship": "Sister",
                        "address": "Oakland California "
                    },
                    "email_addresses": [
                        "samuel@neem.co"
                    ],
                    "phone_numbers": [
                        "+2348123456789"
                    ],
                    "alternate_phone_number": null,
                    "date_of_birth": "2000-01-01",
                    "gender": "m",
                    "state_of_origin": null,
                    "state_of_residence": null,
                    "lga_of_origin": null,
                    "lga_of_residence": null,
                    "city": null,
                    "nationality": "nigeria",
                    "marital_status": "SINGLE",
                    "address_line_1": null,
                    "address_line_2": null
                },
                "identities": [
                    {
                        "id": "nin",
                        "number": "0987654321"
                    },
                    {
                        "id": "bvn",
                        "number": "11223344556"
                    }
                ],
                "accounts": [
                    {
                        "name": "SAMUEL OLAMIDE",
                        "account_number": "00001234567",
                        "access_type": [
                            "view"
                        ],
                        "institution": {
                            "name": "FCMB",
                            "bank_code": "214",
                            "nip_code": "000003"
                        }
                    }
                ],
                "is_blacklisted": false,
                "blacklist_count": 0
            }
            """;

        private const string FetchCustomerDetailsJson = $$"""
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-03-04T13:06:45.214Z",
                "data": {{CustomerJson}}
            }
            """;

        private const string FetchAllSharedCustomersDetailsJson = $$"""
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-03-11T17:36:34.408Z",
                "data": [
                    {{CustomerJson}}
                ],
                "meta": {
                    "total": 8,
                    "page": 1,
                    "previous": null,
                    "next": null
                }
            }
            """;

        // Example response from https://docs.mono.co/api/prove/initiate
        private const string InitiateProveJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-03-11T17:02:03.578Z",
                "data": {
                    "id": "ABCD123456",
                    "customer": "67d06c3870caa1576e35b218",
                    "mono_url": "https://prove.mono.co/ABCD123456",
                    "reference": "ref-100",
                    "redirect_url": "http://mono.co",
                    "bank_accounts": false,
                    "kyc_level": "custom",
                    "identities": ["bvn", "address"],
                    "is_blacklisted": false,
                    "blacklist_count": 0,
                    "live_mode": true
                }
            }
            """;

        // Example response from https://docs.mono.co/api/prove/blacklist-customer
        private const string BlacklistCustomerJson = """
            {
                "status": "successful",
                "message": "Customer already blacklisted",
                "timestamp": "2025-03-11T17:44:47.841Z",
                "data": {
                    "message": "Customer already blacklisted"
                }
            }
            """;

        // Example response from https://docs.mono.co/api/prove/whitelist-customer
        private const string WhitelistCustomerJson = """
            {
                "status": "successful",
                "message": "Request completed successfully",
                "timestamp": "2025-03-11T17:45:22.247Z",
                "data": {
                    "message": "Request completed successfully"
                }
            }
            """;

        // Example response from https://docs.mono.co/api/prove/revoke-data-access
        private const string RevokeDataAccessJson = """
            {
                "status": "successful",
                "message": "Access to customer details revoked successfully",
                "timestamp": "2025-03-14T12:36:52.909Z",
                "data": {
                    "message": "Access to customer details revoked successfully"
                }
            }
            """;

        // The optionals-omitted golden request of the Python SDK's tests.
        private static InitiateProveRequest ShortInitiateProveRequest() => new InitiateProveRequest
        {
            Customer = new InitiateProveCustomer { Name = "Samuel Olamide", Phone = "08100110000" },
            Reference = "r1",
            KycLevel = "tier_1",
            BankAccounts = true,
        };

        private static void ShouldBeTheDocumentedCustomer(ProveCustomer? customer)
        {
            customer.ShouldNotBeNull();
            customer.Id.ShouldBe("PRVJM0POABY04");
            customer.Status.ShouldBe("active");
            customer.Reference.ShouldBe("ref-9");
            customer.IsBlacklisted.ShouldBe(false);
            customer.BlacklistCount.ShouldBe(0);
            customer.AdditionalProperties.ShouldBeEmpty();

            var access = customer.DataAccess.ShouldNotBeNull();
            access.LastAccessDate.ShouldBeNull(); // explicit JSON null becomes a C# null
            access.StartDate.ShouldBeNull(); // explicit JSON null becomes a C# null
            access.EndDate.ShouldBeNull(); // explicit JSON null becomes a C# null
            access.Type.ShouldBe("permanent");
            access.AdditionalProperties.ShouldBeEmpty();

            var info = customer.PersonalInfo.ShouldNotBeNull();
            info.FirstName.ShouldBe("SAMUEL");
            info.MiddleName.ShouldBe("ABASS");
            info.LastName.ShouldBe("OLAMIDE");
            info.EmailAddresses.ShouldBe(new[] { "samuel@neem.co" });
            info.PhoneNumbers.ShouldBe(new[] { "+2348123456789" });
            info.AlternatePhoneNumber.ShouldBeNull(); // explicit JSON null becomes a C# null
            info.DateOfBirth.ShouldBe("2000-01-01");
            info.Gender.ShouldBe("m");
            info.StateOfOrigin.ShouldBeNull(); // explicit JSON null becomes a C# null
            info.StateOfResidence.ShouldBeNull(); // explicit JSON null becomes a C# null
            info.LgaOfOrigin.ShouldBeNull(); // explicit JSON null becomes a C# null
            info.LgaOfResidence.ShouldBeNull(); // explicit JSON null becomes a C# null
            info.City.ShouldBeNull(); // explicit JSON null becomes a C# null
            info.Nationality.ShouldBe("nigeria");
            info.MaritalStatus.ShouldBe("SINGLE");
            info.AddressLine1.ShouldBeNull(); // explicit JSON null becomes a C# null
            info.AddressLine2.ShouldBeNull(); // explicit JSON null becomes a C# null
            info.AdditionalProperties.ShouldBeEmpty();

            var kin = info.NextOfKin.ShouldNotBeNull();
            kin.Name.ShouldBe("Anita Olamide");
            kin.Email.ShouldBe("anita@neem.co");
            kin.PhoneNumber.ShouldBe("08012345678");
            kin.Relationship.ShouldBe("Sister");
            kin.Address.ShouldBe("Oakland California ");
            kin.AdditionalProperties.ShouldBeEmpty();

            var identities = customer.Identities.ShouldNotBeNull();
            identities.Count.ShouldBe(2);
            identities[0].Id.ShouldBe("nin");
            identities[0].Number.ShouldBe("0987654321");
            identities[1].Id.ShouldBe("bvn");
            identities[1].Number.ShouldBe("11223344556");

            var account = customer.Accounts.ShouldNotBeNull().ShouldHaveSingleItem();
            account.Name.ShouldBe("SAMUEL OLAMIDE");
            account.AccountNumber.ShouldBe("00001234567");
            account.AccessType.ShouldBe(new[] { "view" });
            account.AdditionalProperties.ShouldBeEmpty();
            var institution = account.Institution.ShouldNotBeNull();
            institution.Name.ShouldBe("FCMB");
            institution.BankCode.ShouldBe("214");
            institution.NipCode.ShouldBe("000003");
            institution.AdditionalProperties.ShouldBeEmpty();
        }

        // ---- Initiate Prove ----

        [Fact]
        public async Task InitiateProveAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateProveJson);

            var response = await client.Prove.InitiateProveAsync(new InitiateProveRequest
            {
                Customer = new InitiateProveCustomer
                {
                    Name = "Samuel Olamide",
                    Phone = "08100110000",
                    Address = "Lagos State",
                    Email = "samuel@neem.co",
                    Identity = new InitiateProveCustomerIdentity { Number = "12345678901", Type = "bvn" },
                },
                Reference = "refId001",
                RedirectUrl = "http://mono.co",
                KycLevel = "custom",
                Identities = new List<string> { "bvn", "address" },
                BankAccounts = false,
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v1/prove/initiate");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("Content-Type").ShouldNotBeNull().ShouldStartWith("application/json");
            request.ShouldHaveJsonBody("""
                {
                    "customer": {
                        "name": "Samuel Olamide",
                        "phone": "08100110000",
                        "address": "Lagos State",
                        "email": "samuel@neem.co",
                        "identity": {
                            "number": "12345678901",
                            "type": "bvn"
                        }
                    },
                    "reference": "refId001",
                    "redirect_url": "http://mono.co",
                    "kyc_level": "custom",
                    "identities": ["bvn", "address"],
                    "bank_accounts": false
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            response.Timestamp.ShouldBe(new DateTimeOffset(2025, 3, 11, 17, 2, 3, 578, TimeSpan.Zero));
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("ABCD123456");
            data.Customer.ShouldBe("67d06c3870caa1576e35b218");
            data.MonoUrl.ShouldBe("https://prove.mono.co/ABCD123456");
            data.Reference.ShouldBe("ref-100");
            data.RedirectUrl.ShouldBe("http://mono.co");
            data.BankAccounts.ShouldBe(false);
            data.KycLevel.ShouldBe("custom");
            data.Identities.ShouldBe(new[] { "bvn", "address" });
            data.IsBlacklisted.ShouldBe(false);
            data.BlacklistCount.ShouldBe(0);
            data.LiveMode.ShouldBe(true);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateProveAsync_omits_unset_optional_fields()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateProveJson);

            await client.Prove.InitiateProveAsync(new InitiateProveRequest
            {
                Customer = new InitiateProveCustomer { Name = "Samuel Olamide", Phone = "08100110000" },
                Reference = "r1",
                KycLevel = "tier_1",
                BankAccounts = true,
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v1/prove/initiate");
            request.ShouldHaveJsonBody("""
                {"customer":{"name":"Samuel Olamide","phone":"08100110000"},"reference":"r1","kyc_level":"tier_1","bank_accounts":true}
                """);
        }

        [Theory]
        [InlineData("customer")]
        [InlineData("reference")]
        [InlineData("kyc_level")]
        [InlineData("bank_accounts")]
        public async Task InitiateProveAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var request = ShortInitiateProveRequest();
            switch (wireName)
            {
                case "customer": request.Customer = null; break;
                case "reference": request.Reference = null; break;
                case "kyc_level": request.KycLevel = null; break;
                case "bank_accounts": request.BankAccounts = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Prove.InitiateProveAsync(request));

            ex.Message.ShouldStartWith($"{wireName} is required.");
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task InitiateProveAsync_custom_requires_identities(bool emptyList)
        {
            var (client, http) = MonoTestClient.Create();
            var request = ShortInitiateProveRequest();
            request.KycLevel = "custom";
            request.Identities = emptyList ? new List<string>() : null;

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Prove.InitiateProveAsync(request));

            ex.Message.ShouldStartWith("initiate_prove is missing identities (required when kyc_level is \"custom\")");
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateProveAsync_accepts_identities_from_additional_properties()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateProveJson);
            var request = ShortInitiateProveRequest();
            request.KycLevel = "custom";
            request.AdditionalProperties["identities"] = new JArray("nin");

            await client.Prove.InitiateProveAsync(request);

            var sent = http.SingleRequest;
            sent.Method.ShouldBe(HttpMethod.Post);
            sent.PathAndQuery.ShouldBe("/v1/prove/initiate");
            sent.ShouldHaveJsonBody("""
                {"customer": {"name": "Samuel Olamide", "phone": "08100110000"}, "reference": "r1", "kyc_level": "custom", "bank_accounts": true, "identities": ["nin"]}
                """);
        }

        [Theory]
        [InlineData("tier_1")]
        [InlineData("Custom")]
        public async Task InitiateProveAsync_checks_identities_only_for_lowercase_custom(string kycLevel)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateProveJson);
            var request = ShortInitiateProveRequest();
            request.KycLevel = kycLevel;

            await client.Prove.InitiateProveAsync(request);

            var sent = http.SingleRequest;
            sent.PathAndQuery.ShouldBe("/v1/prove/initiate");
            sent.ShouldHaveJsonBody($$"""
                {"customer": {"name": "Samuel Olamide", "phone": "08100110000"}, "reference": "r1", "kyc_level": "{{kycLevel}}", "bank_accounts": true}
                """);
        }

        [Fact]
        public async Task InitiateProveAsync_maps_the_integration_guide_response_without_blacklist_count()
        {
            // Example response from https://docs.mono.co/docs/lookup/prove/integration-guide
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Request completed successfully",
                    "timestamp": "2025-01-10T21:47:35.919Z",
                    "data": {
                        "id": "reRVZW59A3Q123",
                        "customer": "67d18b0770caaed57fe3tb2bw",
                        "mono_url": "https://prove.mono.co/reRVZW59A3Q123",
                        "reference": "testreference123",
                        "redirect_url": "https://mono.co",
                        "bank_accounts": true,
                        "kyc_level": "custom",
                        "identities": ["bvn", "address"],
                        "is_blacklisted": false,
                        "live_mode": true
                    }
                }
                """);

            var response = await client.Prove.InitiateProveAsync(ShortInitiateProveRequest());

            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("reRVZW59A3Q123");
            data.BankAccounts.ShouldBe(true);
            data.BlacklistCount.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateProveAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Prove.InitiateProveAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiateProveAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Invalid reference, please retry with a unique reference",
                    "timestamp": "2024-05-22T07:07:55.464Z",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () =>
                {
                    var request = ShortInitiateProveRequest();
                    request.Reference = "refId001";
                    return client.Prove.InitiateProveAsync(request);
                });

            ex.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            ex.ApiMessage.ShouldBe("Invalid reference, please retry with a unique reference");
            ex.Status.ShouldBe("failed");
        }

        // ---- Fetch All Shared Customers Details ----

        [Fact]
        public async Task FetchAllSharedCustomersDetailsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FetchAllSharedCustomersDetailsJson);

            var response = await client.Prove.FetchAllSharedCustomersDetailsAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v1/prove/customers");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            ShouldBeTheDocumentedCustomer(response.Data.ShouldNotBeNull().ShouldHaveSingleItem());
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(8);
            pagination.Page.ShouldBe(1);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchAllSharedCustomersDetailsAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FetchAllSharedCustomersDetailsJson);

            await client.Prove.FetchAllSharedCustomersDetailsAsync(
                new FetchAllSharedCustomersDetailsQuery { Page = 2, IncludeIdentityImages = true });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v1/prove/customers?page=2&include_identity_images=true");
            request.Body.ShouldBeNull();
        }

        // ---- Fetch Customer Details ----

        [Fact]
        public async Task FetchCustomerDetailsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FetchCustomerDetailsJson);

            var response = await client.Prove.FetchCustomerDetailsAsync("ref-9");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v1/prove/customers/ref-9");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            response.Timestamp.ShouldBe(new DateTimeOffset(2025, 3, 4, 13, 6, 45, 214, TimeSpan.Zero));
            response.Pagination.ShouldBeNull();
            ShouldBeTheDocumentedCustomer(response.Data);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(true, "/v1/prove/customers/ref-9?include_identity_images=true")]
        [InlineData(false, "/v1/prove/customers/ref-9?include_identity_images=false")]
        public async Task FetchCustomerDetailsAsync_sends_include_identity_images(bool include, string expectedPathAndQuery)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FetchCustomerDetailsJson);

            await client.Prove.FetchCustomerDetailsAsync("ref-9", new FetchCustomerDetailsQuery { IncludeIdentityImages = include });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe(expectedPathAndQuery);
            request.Body.ShouldBeNull();
        }

        [Theory]
        [InlineData("ref/9 a", "/v1/prove/customers/ref%2F9%20a")]
        [InlineData("a/b c", "/v1/prove/customers/a%2Fb%20c")]
        public async Task FetchCustomerDetailsAsync_escapes_the_reference(string reference, string expectedPathAndQuery)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(FetchCustomerDetailsJson);

            await client.Prove.FetchCustomerDetailsAsync(reference);

            http.SingleRequest.PathAndQuery.ShouldBe(expectedPathAndQuery);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task FetchCustomerDetailsAsync_rejects_a_missing_reference(string? reference)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Prove.FetchCustomerDetailsAsync(reference!));

            ex.ParamName.ShouldBe("reference");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchCustomerDetailsAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CustomerNotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Prove.FetchCustomerDetailsAsync("missing"));

            ex.ApiMessage.ShouldBe("Customer not found");
            ex.Status.ShouldBe("failed");
        }

        // ---- Blacklist Customer ----

        [Fact]
        public async Task BlacklistCustomerAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BlacklistCustomerJson);

            var response = await client.Prove.BlacklistCustomerAsync(new BlacklistCustomerRequest
            {
                Reference = "ref-9",
                Reason = "Legal Violations",
                Code = "101",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v1/prove/customers/blacklist");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {"reference": "ref-9", "reason": "Legal Violations", "code": "101"}
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Customer already blacklisted");
            var data = response.Data.ShouldNotBeNull();
            data.Message.ShouldBe("Customer already blacklisted");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task BlacklistCustomerAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Prove.BlacklistCustomerAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("reference")]
        [InlineData("reason")]
        [InlineData("code")]
        public async Task BlacklistCustomerAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var request = new BlacklistCustomerRequest
            {
                Reference = wireName == "reference" ? null : "ref-9",
                Reason = wireName == "reason" ? null : "Legal Violations",
                Code = wireName == "code" ? null : "101",
            };

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Prove.BlacklistCustomerAsync(request));

            ex.Message.ShouldStartWith($"{wireName} is required.");
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task BlacklistCustomerAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CustomerNotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(
                () => client.Prove.BlacklistCustomerAsync(new BlacklistCustomerRequest { Reference = "missing", Reason = "r", Code = "101" }));

            ex.ApiMessage.ShouldBe("Customer not found");
        }

        // ---- Whitelist Customer ----

        [Fact]
        public async Task WhitelistCustomerAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(WhitelistCustomerJson);

            var response = await client.Prove.WhitelistCustomerAsync(new WhitelistCustomerRequest { Reference = "ref-9" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v1/prove/customers/whitelist");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {"reference": "ref-9"}
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request completed successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Message.ShouldBe("Request completed successfully");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task WhitelistCustomerAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Prove.WhitelistCustomerAsync(null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task WhitelistCustomerAsync_rejects_a_missing_reference()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Prove.WhitelistCustomerAsync(new WhitelistCustomerRequest()));

            ex.Message.ShouldStartWith("reference is required.");
            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task WhitelistCustomerAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CustomerNotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(
                () => client.Prove.WhitelistCustomerAsync(new WhitelistCustomerRequest { Reference = "missing" }));

            ex.ApiMessage.ShouldBe("Customer not found");
        }

        // ---- Revoke Data Access ----

        [Fact]
        public async Task RevokeDataAccessAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RevokeDataAccessJson);

            var response = await client.Prove.RevokeDataAccessAsync("ref-9");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Delete);
            request.PathAndQuery.ShouldBe("/v1/prove/customers/ref-9");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Access to customer details revoked successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Message.ShouldBe("Access to customer details revoked successfully");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task RevokeDataAccessAsync_escapes_the_reference()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RevokeDataAccessJson);

            await client.Prove.RevokeDataAccessAsync("a/b c");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Delete);
            request.PathAndQuery.ShouldBe("/v1/prove/customers/a%2Fb%20c");
            request.Body.ShouldBeNull();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task RevokeDataAccessAsync_rejects_a_missing_reference(string? reference)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Prove.RevokeDataAccessAsync(reference!));

            ex.ParamName.ShouldBe("reference");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task RevokeDataAccessAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CustomerNotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Prove.RevokeDataAccessAsync("missing"));

            ex.ApiMessage.ShouldBe("Customer not found");
            ex.Status.ShouldBe("failed");
        }
    }
}
