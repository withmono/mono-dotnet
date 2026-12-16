using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Customers;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Customers
{
    public class CustomersResourceTests
    {
        private static readonly HttpMethod Patch = new("PATCH");

        // Example response from https://docs.mono.co/api/customer/create-a-customer
        private const string CreateIndividualJson = """
            {
              "status": "successful",
              "message": "Created customer successfully",
              "data": {
                "id": "6578295bbf09b0a505bc567c",
                "name": "Samuel Olamide",
                "first_name": "Samuel",
                "last_name": "Samuel Olamide",
                "email": "samuel@olamide.com",
                "phone": "08012345678",
                "address": "23 shittu animashaun street",
                "identification_no": "0123456789011",
                "identification_type": "bvn",
                "bvn": "0123456789011"
              }
            }
            """;

        // Example response from https://docs.mono.co/api/customer/create-a-business-customer
        private const string CreateBusinessJson = """
            {
                "status": "successful",
                "message": "Created customer successfully",
                "data": {
                    "id": "668d303e06d2d5aac",
                    "type": "business",
                    "business_name": "Nomo Global Systems",
                    "email": "only@nomo.co",
                    "phone": "01042658500",
                    "address": "1 Nomo Street, Yaba ",
                    "identification_no": "12461501556",
                    "identification_type": "bvn",
                    "bvn": "12461501556"
                }
            }
            """;

        // Example response from https://docs.mono.co/api/customer/list-all-customers
        private const string ListJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "data": [
                    {
                        "id": "6641af2a7c9ff1663be1d59b",
                        "name": "Samuel Olamide",
                        "first_name": "Samuel",
                        "last_name": "Olamide",
                        "email": "samuel@neem.co",
                        "phone": "08012345609",
                        "address": "23 shittu animashaun street ",
                        "identification_no": "01234567801",
                        "identification_type": "bvn",
                        "bvn": "01234567801"
                    }
                ],
                "meta": {
                    "total": 187,
                    "pages": 38,
                    "previous": null,
                    "next": "https://api.withmono.com/v2/customers?page=2"
                }
            }
            """;

        // Example response from https://docs.mono.co/api/customer/retrieve-a-customer
        private const string RetrieveJson = """
            {
                "status": "successful",
                "message": "Customer Data retrieved successfully",
                "data": {
                    "id": "6641af2a7c9ff1663be1d59b",
                    "name": "Samuel Olamide",
                    "first_name": "Samuel",
                    "last_name": "Olamide",
                    "email": "samuel@neem.co",
                    "phone": "08012345609",
                    "address": "23 shittu animashaun street",
                    "identification_no": "01234567801",
                    "identification_type": "bvn",
                    "bvn": "01234567801"
                }
            }
            """;

        // Example response from https://docs.mono.co/api/customer/update-a-customer
        private const string UpdateJson = """
            {
              "status": "successful",
              "message": "Customer updated successfully",
              "data": null
            }
            """;

        // Example response from https://docs.mono.co/api/customer/delete-a-customer
        private const string DeleteJson = """
            {
                "status": "successful",
                "message": "Deleted customer successfully",
                "data": null
            }
            """;

        // Example response from https://docs.mono.co/api/customer/get-all-customer-transactions
        private const string TransactionsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "data": [
                    {
                        "account": "6375c00000000007b76af7",
                        "account_name": "SAMUEL OLAMIDE NOMO",
                        "bank": "Zenith Bank",
                        "account_transaction_data": {
                            "errored": false,
                            "data": {
                                "message": "Data retrieved successfully",
                                "status": "successful",
                                "data": {
                                    "transactions": [
                                        {
                                            "id": "6375cb76b33",
                                            "type": "credit",
                                            "amount": 780000,
                                            "narration": "NIP/ROL/Transfer/single/AT5_MF1111",
                                            "date": "2022-11-16T16:53:00.000Z",
                                            "balance": 2073332,
                                            "category": null
                                        },
                                        {
                                            "id": "6375c87b76bf7",
                                            "type": "credit",
                                            "amount": 780000,
                                            "narration": "NIP/ROL/Transfer/single/AT5_MFDS48F4LS8P",
                                            "date": "2022-11-16T16:53:00.000Z",
                                            "balance": 2073332,
                                            "category": null
                                        },
                                        {
                                            "id": "6375sss76bf8",
                                            "type": "debit",
                                            "amount": 2688,
                                            "narration": "NIP Charge + VAT",
                                            "date": "2022-11-16T10:15:00.000Z",
                                            "balance": 2069568,
                                            "category": null
                                        },
                                        {
                                            "id": "63757b76b35",
                                            "type": "debit",
                                            "amount": 780000,
                                            "narration": "NIP CR//OPAY",
                                            "date": "2022-11-16T10:15:00.000Z",
                                            "balance": 786881,
                                            "category": null
                                        }
                                    ],
                                    "meta": {
                                        "total": 516,
                                        "pages": 65,
                                        "previous": null,
                                        "next": "https://api.withmono.com/v2/customers?page=4&period=last5months"
                                    }
                                }
                            },
                            "error": null
                        }
                    }
                ]
            }
            """;

        // Example response from https://docs.mono.co/api/customer/fetch-all-linked-accounts
        private const string LinkedAccountsJson = """
            {
                "status": "successful",
                "message": "Data retrieved successfully",
                "timestamp": "2024-04-16T07:23:43.813Z",
                "data": [
                    {
                        "id": "660e9c267474f97aba212345",
                        "name": "OLAMIDE SAMUEL NOMO",
                        "account_number": "2002451234",
                        "currency": "NGN",
                        "balance": 12335,
                        "auth_method": "internet_banking",
                        "status": "AVAILABLE",
                        "bvn": "22354051234",
                        "type": "DIGITAL_SAVINGS_ACCOUNT",
                        "institution": {
                            "id": "5f2d08bf60b92e2888287704",
                            "name": "Kuda Bank",
                            "bank_code": "090267",
                            "type": "PERSONAL_BANKING"
                        },
                        "customer": {
                            "id": "660e9be2c83b157a5f161234",
                            "name": "OLAMIDE SAMUEL",
                            "email": "samuel@neem.com"
                        }
                    }
                ],
                "meta": {
                    "total": 40,
                    "pages": 4,
                    "previous": null,
                    "next": "https://api.withmono.com/v2/accounts/?page=2"
                }
            }
            """;

        private const string CustomerExistsJson = """
            {
                "status": "failed",
                "message": "Customer already exists with similar credentials (email or names supplied)",
                "data": null
            }
            """;

        [Fact]
        public async Task CreateACustomerIndividualAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateIndividualJson, HttpStatusCode.Created);

            var response = await client.Customers.CreateACustomerIndividualAsync(new CreateACustomerIndividualRequest
            {
                Identity = new CustomersIdentity { Type = "bvn", Number = "0123456789011" },
                Email = "samuel@olamide.com",
                FirstName = "Samuel",
                LastName = "Olamide",
                Address = "23 shittu animashaun street",
                Phone = "08012345678",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/customers");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                  "identity": { "type": "bvn", "number": "0123456789011" },
                  "email": "samuel@olamide.com",
                  "type": "individual",
                  "last_name": "Olamide",
                  "first_name": "Samuel",
                  "address": "23 shittu animashaun street",
                  "phone": "08012345678"
                }
                """);

            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Created customer successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("6578295bbf09b0a505bc567c");
            data.Name.ShouldBe("Samuel Olamide");
            data.FirstName.ShouldBe("Samuel");
            data.LastName.ShouldBe("Samuel Olamide");
            data.Email.ShouldBe("samuel@olamide.com");
            data.Phone.ShouldBe("08012345678");
            data.Address.ShouldBe("23 shittu animashaun street");
            data.IdentificationNo.ShouldBe("0123456789011");
            data.IdentificationType.ShouldBe("bvn");
            data.Bvn.ShouldBe("0123456789011");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateACustomerIndividualAsync_omits_unset_fields_and_sends_extra_ones()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateIndividualJson, HttpStatusCode.Created);

            var body = new CreateACustomerIndividualRequest
            {
                Identity = new CustomersIdentity { Type = "bvn", Number = "0123456789011" },
                Email = "a@b.co",
                Type = null,
                FirstName = "Samuel",
                LastName = "Olamide",
                Address = "A",
                Phone = "1",
            };
            body.AdditionalProperties["nickname"] = "sam";
            await client.Customers.CreateACustomerIndividualAsync(body);

            http.SingleRequest.ShouldHaveJsonBody("""
                {
                  "identity": { "type": "bvn", "number": "0123456789011" },
                  "email": "a@b.co",
                  "first_name": "Samuel",
                  "last_name": "Olamide",
                  "address": "A",
                  "phone": "1",
                  "nickname": "sam"
                }
                """);
        }

        [Fact]
        public async Task CreateACustomerIndividualAsync_sends_date_of_birth_only_when_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateIndividualJson, HttpStatusCode.Created).EnqueueJson(CreateIndividualJson, HttpStatusCode.Created);

            var body = NewIndividual();
            await client.Customers.CreateACustomerIndividualAsync(body);
            body.DateOfBirth = null;
            await client.Customers.CreateACustomerIndividualAsync(body);

            http.Requests.Count.ShouldBe(2);
            http.Requests[0].Method.ShouldBe(HttpMethod.Post);
            http.Requests[0].PathAndQuery.ShouldBe("/v2/customers");
            http.Requests[0].ShouldHaveJsonBody("""
                {"identity": {"type": "bvn", "number": "0123456789011"}, "email": "a@b.co", "type": "individual", "first_name": "Samuel", "last_name": "Olamide", "address": "A", "phone": "1", "date_of_birth": "1990-04-12"}
                """);
            http.Requests[1].ShouldHaveJsonBody("""
                {"identity": {"type": "bvn", "number": "0123456789011"}, "email": "a@b.co", "type": "individual", "first_name": "Samuel", "last_name": "Olamide", "address": "A", "phone": "1"}
                """);
        }

        [Theory]
        [InlineData("email")]
        [InlineData("first_name")]
        [InlineData("last_name")]
        [InlineData("address")]
        [InlineData("phone")]
        [InlineData("identity")]
        public async Task CreateACustomerIndividualAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = NewIndividual();
            switch (wireName)
            {
                case "email": body.Email = null; break;
                case "first_name": body.FirstName = null; break;
                case "last_name": body.LastName = null; break;
                case "address": body.Address = null; break;
                case "phone": body.Phone = null; break;
                case "identity": body.Identity = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Customers.CreateACustomerIndividualAsync(body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateACustomerBusinessAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateBusinessJson, HttpStatusCode.Created);

            var response = await client.Customers.CreateACustomerBusinessAsync(new CreateACustomerBusinessRequest
            {
                Identity = new CustomersIdentity { Type = "bvn", Number = "12461501556" },
                Email = "only@nomo.co",
                BusinessName = "Nomo Global Systems",
                Address = "1 Nomo Street, Yaba",
                Phone = "01042658500",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v2/customers");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                  "identity": { "type": "bvn", "number": "12461501556" },
                  "email": "only@nomo.co",
                  "type": "business",
                  "business_name": "Nomo Global Systems",
                  "address": "1 Nomo Street, Yaba",
                  "phone": "01042658500"
                }
                """);

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("668d303e06d2d5aac");
            data.Type.ShouldBe("business");
            data.BusinessName.ShouldBe("Nomo Global Systems");
            data.Email.ShouldBe("only@nomo.co");
            data.Phone.ShouldBe("01042658500");
            data.Address.ShouldBe("1 Nomo Street, Yaba ");
            data.IdentificationNo.ShouldBe("12461501556");
            data.IdentificationType.ShouldBe("bvn");
            data.Bvn.ShouldBe("12461501556");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreateACustomerBusinessAsync_sends_date_of_birth_only_when_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreateBusinessJson, HttpStatusCode.Created).EnqueueJson(CreateBusinessJson, HttpStatusCode.Created);

            var body = NewBusiness();
            await client.Customers.CreateACustomerBusinessAsync(body);
            body.DateOfBirth = null;
            await client.Customers.CreateACustomerBusinessAsync(body);

            http.Requests.Count.ShouldBe(2);
            http.Requests[0].Method.ShouldBe(HttpMethod.Post);
            http.Requests[0].PathAndQuery.ShouldBe("/v2/customers");
            http.Requests[0].ShouldHaveJsonBody("""
                {"identity": {"type": "bvn", "number": "0123456789011"}, "email": "a@b.co", "type": "business", "business_name": "B", "address": "A", "phone": "1", "date_of_birth": "1990-04-12"}
                """);
            http.Requests[1].ShouldHaveJsonBody("""
                {"identity": {"type": "bvn", "number": "0123456789011"}, "email": "a@b.co", "type": "business", "business_name": "B", "address": "A", "phone": "1"}
                """);
        }

        [Theory]
        [InlineData("email")]
        [InlineData("business_name")]
        [InlineData("address")]
        [InlineData("phone")]
        [InlineData("identity")]
        public async Task CreateACustomerBusinessAsync_rejects_a_missing_required_field(string wireName)
        {
            var (client, http) = MonoTestClient.Create();
            var body = NewBusiness();
            switch (wireName)
            {
                case "email": body.Email = null; break;
                case "business_name": body.BusinessName = null; break;
                case "address": body.Address = null; break;
                case "phone": body.Phone = null; break;
                case "identity": body.Identity = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Customers.CreateACustomerBusinessAsync(body));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith(wireName + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task Create_customer_methods_reject_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            (await Should.ThrowAsync<ArgumentNullException>(() => client.Customers.CreateACustomerIndividualAsync(null!)))
                .ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => client.Customers.CreateACustomerBusinessAsync(null!)))
                .ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task Create_customer_methods_surface_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CustomerExistsJson, HttpStatusCode.BadRequest);
            http.EnqueueJson(CustomerExistsJson, HttpStatusCode.BadRequest);

            var individual = await Should.ThrowAsync<MonoValidationException>(
                () => client.Customers.CreateACustomerIndividualAsync(new CreateACustomerIndividualRequest
                {
                    Email = "adaeze.okafor@example.com",
                    FirstName = "Adaeze",
                    LastName = "Okafor",
                    Address = "14 Adeola Odeku Street, Victoria Island, Lagos",
                    Phone = "08031234567",
                    Identity = new CustomersIdentity { Type = "bvn", Number = "12345678901" },
                }));
            var business = await Should.ThrowAsync<MonoValidationException>(
                () => client.Customers.CreateACustomerBusinessAsync(new CreateACustomerBusinessRequest
                {
                    Email = "adaeze.okafor@example.com",
                    BusinessName = "Okafor Foods Ltd",
                    Address = "14 Adeola Odeku Street, Victoria Island, Lagos",
                    Phone = "08031234567",
                    Identity = new CustomersIdentity { Type = "bvn", Number = "12345678901" },
                }));

            individual.ApiMessage.ShouldBe("Customer already exists with similar credentials (email or names supplied)");
            individual.Status.ShouldBe("failed");
            business.ApiMessage.ShouldBe("Customer already exists with similar credentials (email or names supplied)");
            http.Requests.Count.ShouldBe(2);
        }

        [Fact]
        public async Task ListAllCustomersAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(ListJson);

            var response = await client.Customers.ListAllCustomersAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/customers");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Id.ShouldBe("6641af2a7c9ff1663be1d59b");
            item.Name.ShouldBe("Samuel Olamide");
            item.FirstName.ShouldBe("Samuel");
            item.LastName.ShouldBe("Olamide");
            item.Email.ShouldBe("samuel@neem.co");
            item.Phone.ShouldBe("08012345609");
            item.Address.ShouldBe("23 shittu animashaun street ");
            item.IdentificationNo.ShouldBe("01234567801");
            item.IdentificationType.ShouldBe("bvn");
            item.Bvn.ShouldBe("01234567801");
            item.Type.ShouldBeNull();
            item.BusinessName.ShouldBeNull();
            item.AdditionalProperties.ShouldBeEmpty();
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(187);
            pagination.Pages.ShouldBe(38);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("https://api.withmono.com/v2/customers?page=2");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task ListAllCustomersAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(ListJson);

            await client.Customers.ListAllCustomersAsync(
                new ListAllCustomersQuery { Page = 2, Phone = "08011223366", Email = "samuel@neem.co" });

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/customers?page=2&phone=08011223366&email=samuel%40neem.co");
        }

        [Fact]
        public async Task RetrieveACustomerAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveJson);

            var response = await client.Customers.RetrieveACustomerAsync("6641af2a7c9ff1663be1d59b");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/customers/6641af2a7c9ff1663be1d59b");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Customer Data retrieved successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("6641af2a7c9ff1663be1d59b");
            data.Name.ShouldBe("Samuel Olamide");
            data.FirstName.ShouldBe("Samuel");
            data.LastName.ShouldBe("Olamide");
            data.Email.ShouldBe("samuel@neem.co");
            data.Phone.ShouldBe("08012345609");
            data.Address.ShouldBe("23 shittu animashaun street");
            data.IdentificationNo.ShouldBe("01234567801");
            data.IdentificationType.ShouldBe("bvn");
            data.Bvn.ShouldBe("01234567801");
            data.AdditionalProperties.ShouldBeEmpty();
            response.Pagination.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task RetrieveACustomerAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """{"status":"failed","message":"Invalid Customer Id, could not fetch customer","data":null}""",
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Customers.RetrieveACustomerAsync("nope"));

            ex.ApiMessage.ShouldBe("Invalid Customer Id, could not fetch customer");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task UpdateACustomerAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(UpdateJson);

            var response = await client.Customers.UpdateACustomerAsync("6641af2a7c9ff1663be1d59b", new UpdateACustomerRequest
            {
                Identity = new CustomersIdentity { Type = "bvn", Number = "12345678901" },
                Address = "1 Nomo Street",
                Phone = "08012345609",
                Type = "business",
                FirstName = "Samuel",
                LastName = "Olamide",
                BusinessName = "Nomo Global Systems",
            });

            var request = http.SingleRequest;
            request.Method.ShouldBe(Patch);
            request.PathAndQuery.ShouldBe("/v2/customers/6641af2a7c9ff1663be1d59b");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.ShouldHaveJsonBody("""
                {
                    "identity": { "type": "bvn", "number": "12345678901" },
                    "address": "1 Nomo Street",
                    "phone": "08012345609",
                    "type": "business",
                    "first_name": "Samuel",
                    "last_name": "Olamide",
                    "business_name": "Nomo Global Systems"
                }
                """);

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Customer updated successfully");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task UpdateACustomerAsync_sends_only_the_fields_that_are_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(UpdateJson);

            await client.Customers.UpdateACustomerAsync("cus_1", new UpdateACustomerRequest { Phone = "08012345609" });

            http.SingleRequest.ShouldHaveJsonBody("""{"phone":"08012345609"}""");
        }

        [Fact]
        public async Task DeleteACustomerAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DeleteJson);

            var response = await client.Customers.DeleteACustomerAsync("6641af2a7c9ff1663be1d59b");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Delete);
            request.PathAndQuery.ShouldBe("/v2/customers/6641af2a7c9ff1663be1d59b");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Deleted customer successfully");
            response.Data.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task DeleteACustomerAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"Invalid Customer Id","data":null}""", HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Customers.DeleteACustomerAsync("nope"));

            ex.ApiMessage.ShouldBe("Invalid Customer Id");
        }

        [Fact]
        public async Task GetAllCustomerTransactionsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            var response = await client.Customers.GetAllCustomerTransactionsAsync(
                "6641af2a7c9ff1663be1d59b",
                new GetAllCustomerTransactionsQuery { Period = "last12months", Page = 1, Account = "6375c00000000007b76af7" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe(
                "/v2/customers/6641af2a7c9ff1663be1d59b/transactions?period=last12months&page=1&account=6375c00000000007b76af7");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Account.ShouldBe("6375c00000000007b76af7");
            item.AccountName.ShouldBe("SAMUEL OLAMIDE NOMO");
            item.Bank.ShouldBe("Zenith Bank");
            var outcome = item.AccountTransactionData.ShouldNotBeNull();
            outcome.Errored.ShouldBe(false);
            outcome.Error.ShouldBeNull(); // explicit JSON null becomes a C# null
            var result = outcome.Data.ShouldNotBeNull();
            result.Message.ShouldBe("Data retrieved successfully");
            result.Status.ShouldBe("successful");
            var page = result.Data.ShouldNotBeNull();
            var transactions = page.Transactions.ShouldNotBeNull();
            transactions.Count.ShouldBe(4);
            transactions[0].Id.ShouldBe("6375cb76b33");
            transactions[0].Type.ShouldBe("credit");
            transactions[0].Amount.ShouldBe(780000m);
            transactions[0].Narration.ShouldBe("NIP/ROL/Transfer/single/AT5_MF1111");
            transactions[0].Date.ShouldBe("2022-11-16T16:53:00.000Z");
            transactions[0].Balance.ShouldBe(2073332m);
            transactions[0].Category.ShouldBeNull(); // explicit JSON null becomes a C# null
            transactions[0].AdditionalProperties.ShouldBeEmpty();
            transactions[2].Type.ShouldBe("debit");
            transactions[2].Amount.ShouldBe(2688m);
            transactions[3].Balance.ShouldBe(786881m);
            var meta = page.Meta.ShouldNotBeNull();
            meta.Total.ShouldBe(516);
            meta.Pages.ShouldBe(65);
            meta.Previous.ShouldBeNull();
            meta.Next.ShouldBe("https://api.withmono.com/v2/customers?page=4&period=last5months");
            item.AdditionalProperties.ShouldBeEmpty();
            outcome.AdditionalProperties.ShouldBeEmpty();
            result.AdditionalProperties.ShouldBeEmpty();
            page.AdditionalProperties.ShouldBeEmpty();
            meta.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task GetAllCustomerTransactionsAsync_escapes_the_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Customers.GetAllCustomerTransactionsAsync(
                "a/b c", new GetAllCustomerTransactionsQuery { Period = "last12months", Page = 1 });

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/customers/a%2Fb%20c/transactions?period=last12months&page=1");
        }

        [Fact]
        public async Task GetAllCustomerTransactionsAsync_sends_the_python_golden_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Customers.GetAllCustomerTransactionsAsync(
                "cust_1", new GetAllCustomerTransactionsQuery { Period = "last12months", Page = 1, Account = "acc_1" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/customers/cust_1/transactions?period=last12months&page=1&account=acc_1");
            request.Body.ShouldBeNull();
        }

        [Fact]
        public async Task GetAllCustomerTransactionsAsync_omits_account_when_unset()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TransactionsJson);

            await client.Customers.GetAllCustomerTransactionsAsync(
                "cust_1", new GetAllCustomerTransactionsQuery { Period = "last5months", Page = 4 });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/customers/cust_1/transactions?period=last5months&page=4");
            request.Body.ShouldBeNull();
        }

        [Theory]
        [InlineData("period")]
        [InlineData("page")]
        [InlineData(null)]
        public async Task GetAllCustomerTransactionsAsync_rejects_a_missing_required_field(string? wireName)
        {
            var (client, http) = MonoTestClient.Create();
            GetAllCustomerTransactionsQuery? query = new GetAllCustomerTransactionsQuery { Period = "last12months", Page = 1 };
            switch (wireName)
            {
                case "period": query.Period = null; break;
                case "page": query.Page = null; break;
                default: query = null; break;
            }

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Customers.GetAllCustomerTransactionsAsync("cust_1", query));

            ex.ShouldBeOfType<ArgumentException>();
            ex.ParamName.ShouldBe("query");
            ex.Message.ShouldStartWith((wireName ?? "period") + " is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task GetAllCustomerTransactionsAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """{"status":"failed","message":"Unable to fetch connected account from customer supplied","data":null}""",
                HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(
                () => client.Customers.GetAllCustomerTransactionsAsync(
                    "cus_1", new GetAllCustomerTransactionsQuery { Period = "last12months", Page = 1 }));

            ex.ApiMessage.ShouldBe("Unable to fetch connected account from customer supplied");
        }

        [Fact]
        public async Task FetchAllLinkedAccountsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LinkedAccountsJson);

            var response = await client.Customers.FetchAllLinkedAccountsAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Data retrieved successfully");
            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 4, 16, 7, 23, 43, 813, TimeSpan.Zero));
            var item = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            item.Id.ShouldBe("660e9c267474f97aba212345");
            item.Name.ShouldBe("OLAMIDE SAMUEL NOMO");
            item.AccountNumber.ShouldBe("2002451234");
            item.Currency.ShouldBe("NGN");
            item.Balance.ShouldBe(12335m);
            item.AuthMethod.ShouldBe("internet_banking");
            item.Status.ShouldBe("AVAILABLE");
            item.Bvn.ShouldBe("22354051234");
            item.Type.ShouldBe("DIGITAL_SAVINGS_ACCOUNT");
            var institution = item.Institution.ShouldNotBeNull();
            institution.Id.ShouldBe("5f2d08bf60b92e2888287704");
            institution.Name.ShouldBe("Kuda Bank");
            institution.BankCode.ShouldBe("090267");
            institution.Type.ShouldBe("PERSONAL_BANKING");
            institution.AdditionalProperties.ShouldBeEmpty();
            var customer = item.Customer.ShouldNotBeNull();
            customer.Id.ShouldBe("660e9be2c83b157a5f161234");
            customer.Name.ShouldBe("OLAMIDE SAMUEL");
            customer.Email.ShouldBe("samuel@neem.com");
            customer.AdditionalProperties.ShouldBeEmpty();
            item.AdditionalProperties.ShouldBeEmpty();
            var pagination = response.Pagination.ShouldNotBeNull();
            pagination.Total.ShouldBe(40);
            pagination.Pages.ShouldBe(4);
            pagination.Previous.ShouldBeNull();
            pagination.Next.ShouldBe("https://api.withmono.com/v2/accounts/?page=2");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task FetchAllLinkedAccountsAsync_sends_every_query_parameter()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LinkedAccountsJson);

            await client.Customers.FetchAllLinkedAccountsAsync(new FetchAllLinkedAccountsQuery
            {
                AccountNumber = "2002451234",
                Page = 2,
                Name = "OLAMIDE SAMUEL",
                Institution = "5f2d08bf60b92e2888287704",
            });

            http.SingleRequest.PathAndQuery.ShouldBe(
                "/v2/accounts?account_number=2002451234&page=2&name=OLAMIDE%20SAMUEL&institution=5f2d08bf60b92e2888287704");
        }

        [Fact]
        public async Task FetchAllLinkedAccountsAsync_surfaces_the_documented_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """{"status":"failed","message":"Invalid id query parameter","timestamp":"2024-03-15T14:54:13.178Z","data":null}""",
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Customers.FetchAllLinkedAccountsAsync());

            ex.ApiMessage.ShouldBe("Invalid id query parameter");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task Methods_with_a_customer_id_reject_a_missing_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();
            var customers = client.Customers;

            (await Should.ThrowAsync<ArgumentException>(() => customers.RetrieveACustomerAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => customers.UpdateACustomerAsync(id!, new UpdateACustomerRequest())))
                .ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => customers.DeleteACustomerAsync(id!))).ParamName.ShouldBe("id");
            (await Should.ThrowAsync<ArgumentException>(() => customers.GetAllCustomerTransactionsAsync(id!))).ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task UpdateACustomerAsync_rejects_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentNullException>(() => client.Customers.UpdateACustomerAsync("cus_1", null!));

            ex.ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task Customer_ids_are_escaped_in_the_path()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(RetrieveJson).EnqueueJson(UpdateJson).EnqueueJson(DeleteJson);

            await client.Customers.RetrieveACustomerAsync("a/b c");
            await client.Customers.UpdateACustomerAsync("a/b c", new UpdateACustomerRequest());
            await client.Customers.DeleteACustomerAsync("a/b c");

            http.Requests.ShouldAllBe(r => r.PathAndQuery == "/v2/customers/a%2Fb%20c");
        }

        // The Python date_of_birth fixture, with every required field set.
        private static CreateACustomerIndividualRequest NewIndividual() => new()
        {
            Identity = new CustomersIdentity { Type = "bvn", Number = "0123456789011" },
            Email = "a@b.co",
            FirstName = "Samuel",
            LastName = "Olamide",
            Address = "A",
            Phone = "1",
            DateOfBirth = "1990-04-12",
        };

        private static CreateACustomerBusinessRequest NewBusiness() => new()
        {
            Identity = new CustomersIdentity { Type = "bvn", Number = "0123456789011" },
            Email = "a@b.co",
            BusinessName = "B",
            Address = "A",
            Phone = "1",
            DateOfBirth = "1990-04-12",
        };
    }
}
