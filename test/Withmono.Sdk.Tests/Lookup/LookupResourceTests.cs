using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Lookup;
using Withmono.Sdk.Models.Lookup;
using Withmono.Sdk.Tests.Infrastructure;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Lookup
{
    // The example responses are the ones on the docs pages. Where a docs example is not valid JSON (a missing
    // comma, trailing commas, a "// or 0" comment, a "..." placeholder) only that syntax slip is repaired.
    public class LookupResourceTests
    {
        // https://docs.mono.co/api/lookup/account-number
        private const string AccountNumberJson = """
            {
                "status": "successful",
                "message": "Lookup Successful",
                "timestamp": "2024-02-28T15:00:20.917Z",
                "data": {
                    "name": "SAMUEL OLAMIDE NOMO",
                    "account_number": "0123456789",
                    "bvn": null,
                    "bank": {
                        "name": "ZENITH INTERNATIONAL BANK PLC",
                        "code": "000015"
                    }
                }
            }
            """;

        // https://docs.mono.co/api/lookup/address
        private const string AddressJson = """
            {
              "status": "successful",
              "message": "Address successfully verified.",
              "timestamp": "2024-02-28T15:00:20.917Z",
              "data": {
                "verified": true,
                "house_address": "IKEJA UNDER BRIDGE LAGOS",
                "house_owner": "ADAM SMITH",
                "confidence_level": 1,
                "disco_code": "IKEJA"
              }
            }
            """;

        // https://docs.mono.co/api/lookup/bank-listing-nip
        private const string BanksJson = """
            {
                "status": "successful",
                "message": "Lookup Successful",
                "timestamp": "2024-02-28T15:00:20.917Z",
                "data": {
                    "banks": [
                        {
                            "name": "STERLING BANK",
                            "bank_code": null,
                            "nip_code": "000001"
                        },
                        {
                            "name": "KEYSTONE BANK",
                            "bank_code": null,
                            "nip_code": "000002"
                        },
                        {
                            "name": "FCMB",
                            "bank_code": null,
                            "nip_code": "000003"
                        }
                    ]
                }
            }
            """;

        // https://docs.mono.co/api/lookup/credit-history
        private const string CreditHistoryJson = """
            {
              "status": "successful",
              "message": "Report Fetched Successfully",
              "timestamp": "2024-02-28T15:00:20.917Z",
              "data": {
                "providers": ["xds"],
                "profile": {
                  "full_name": "SAMUEL OLAMIDE",
                  "dob": "26-06-2020",
                  "address_history": [
                    {
                      "address": "8 Professor Gabriel Olusanya St, Lekki, Lagos",
                      "type": "Residential",
                      "date_reported": "18-12-2019"
                    },
                    {
                      "address": "8 Professor Gabriel Olusanya St, Lekki, Lagos",
                      "type": "Residential",
                      "date_reported": "17-01-2020"
                    }
                  ],
                  "email_addresses": ["samuel@neem.com"],
                  "phone_numbers": ["08082838487"],
                  "gender": "male",
                  "identifications": [
                    {
                      "type": "BVN",
                      "no": "1223345533454"
                    },
                    {
                      "type": "NIN",
                      "no": ""
                    },
                    {
                      "type": "PENCOM",
                      "no": ""
                    }
                  ]
                },
                "credit_history": [
                  {
                    "institution": "GUARANTY TRUST BANK PLC",
                    "history": [
                      {
                        "date_opened": "30-06-2022",
                        "opening_balance": 0,
                        "currency": "NGN",
                        "performance_status": "performing",
                        "tenor": 0,
                        "closed_date": "21-06-2022",
                        "loan_status": "open",
                        "repayment_frequency": "monthly",
                        "repayment_amount": 23000000,
                        "repayment_schedule": [
                          {
                            "date": "06-2022",
                            "status": "pending"
                          }
                        ]
                      }
                    ]
                  }
                ]
              }
            }
            """;

        // https://docs.mono.co/api/lookup/drivers-license
        private const string DriversLicenseJson = """
            {
              "status": "successful",
              "message": "Lookup Successful",
              "timestamp": "2024-02-28T15:00:20.917Z",
              "data": {
                "gender": "Male",
                "photo": "/9j+5tAFgcMefpRTuI/9k=",
                "license_no": "AAD23208212298",
                "first_name": "Samuel",
                "last_name": "Olamide",
                "middle_name": null,
                "issued_date": "2020-06-01",
                "expiry_date": "2030-06-01",
                "state_ofIssue": "LAGOS",
                "birth_date": "2020-06-01"
              }
            }
            """;

        // https://docs.mono.co/api/lookup/intl-passport (the current example)
        private const string PassportJson = """
            {
                "status": "successful",
                "message": "Lookup Successful",
                "timestamp": "2024-07-10T15:19:55.510Z",
                "data": {
                    "passport_number": "B50500882",
                    "issued_date": null,
                    "expiry_date": null,
                    "document_type": "Standard E-passport",
                    "issued_at": null,
                    "first_name": "Abdulhamid",
                    "last_name": "Hassan",
                    "middle_name": "Tomiwa",
                    "dob": "06/05/1996",
                    "gender": "Male",
                    "photo": null,
                    "signature": null
                }
            }
            """;

        // https://docs.mono.co/api/lookup/intl-passport (the older example, shown commented out on the page)
        private const string PassportLegacyJson = """
            {
              "status": "successful",
              "message": "Intl. Passport Lookup Successful",
              "timestamp": "2024-02-28T15:00:20.917Z",
              "data": {
                "number": "123456",
                "reference_id": "998877",
                "issued_date": "20/05/2020",
                "expiry_date": "19/05/2025",
                "document_type": "Standard Passport",
                "issued_at": "IKOYI, LAGOS",
                "first_name": "ADAM",
                "last_name": "SMITH",
                "middle_name": "AJAYI",
                "dob": "25/11/1994",
                "gender": "Male",
                "photo": "data:image/jpg;base64,/9j/4AAQSkZJ...Jsv/9k=",
                "signature": "data:image/jpg;base64,/9j/4AAQSkZJ...Jsv/9k=",
                "mobile": ""
              },
              "number": "A12345678"
            }
            """;

        // https://docs.mono.co/api/lookup/mashup
        private const string MashupJson = """
            {
              "status": "successful",
              "message": "Lookup Successful",
              "timestamp": "2024-02-28T15:00:20.917Z",
              "data": {
                "personal_information": {
                  "title": "Mr",
                  "first_name": "Foo",
                  "middle_name": "",
                  "surname": "Bar",
                  "gender": "Male",
                  "dob": "1906-09-05",
                  "birth_date": "1990-01-01",
                  "birth_country": "Nigeria",
                  "birth_state": "Lagos",
                  "birth_lga": "Lagos Mainland",
                  "marital_status": "Single",
                  "email": "foobar@gmail.com",
                  "telephone_no": "08057431234",
                  "occupation": "Engineer",
                  "lga_of_origin": "Abeokuta South",
                  "state_of_origin": "Ogun State",
                  "watch_listed": false
                },
                "identification_numbers": {
                  "nin": "0000000000",
                  "bvn": "0000000000"
                },
                "residence_information": {
                  "address": "2A Musa Ade Street",
                  "town": "Ogba",
                  "lga": "Ikeja",
                  "state": "Lagos State",
                  "residence_status": "Birth"
                },
                "biometrics": {
                  "photo": "/9j/4AAQSkZJRgABAgAAAQABAAD/pYH//Z"
                }
              }
            }
            """;

        // https://docs.mono.co/api/lookup/nin
        private const string NinJson = """
            {
              "status": "successful",
              "message": "NIN Lookup Successfull",
              "timestamp": "2024-02-28T15:00:20.917Z",
              "data": {
                "birthcountry": "nigeria",
                "birthdate": "01-01-1990",
                "birthlga": "Lagos Mainland",
                "birthstate": "Lagos",
                "educationallevel": "tertiary",
                "email": "",
                "employmentstatus": "employed",
                "firstname": "WIGO",
                "gender": "m",
                "heigth": "150",
                "maritalstatus": "single",
                "middlename": "SAMUEL",
                "nin": "09876543212",
                "nok_address1": "3B MICHAEL WISDOM STREET",
                "nok_address2": "",
                "nok_firstname": "AISHA",
                "nok_lga": "Lagos Island",
                "nok_middlename": "",
                "nok_postalcode": "",
                "nok_state": "Lagos",
                "nok_surname": "AGBA",
                "nok_town": "FESTAC",
                "ospokenlang": "",
                "pfirstname": "",
                "photo": "/9j/4AAQSkZJRgABAgAAAQABAAD/pYH//Z",
                "pmiddlename": "",
                "profession": "ENGINEER",
                "psurname": "",
                "religion": "islam",
                "residence_address": "2A MUSA ADE STREET",
                "residence_lga": "Ogba",
                "residence_state": "Lagos",
                "residence_town": "OGBA",
                "residencestatus": "birth",
                "self_origin_lga": "",
                "self_origin_place": "",
                "self_origin_state": "",
                "signature": "/9j/4AAQSkZJRgABAQEAlgCWAAD/XYZ//2Q==",
                "spoken_language": "YORUBA",
                "surname": "MUSA",
                "telephoneno": "08012345678",
                "title": "mr",
                "userid": "",
                "vnin": "",
                "central_iD": "123456",
                "tracking_id": "ABC0DEFG5000XYZ"
              }
            }
            """;

        // https://docs.mono.co/api/lookup/nin - "Response with PDF (Processing)"
        private const string NinPdfProcessingJson = """
            {
              "status": "successful",
              "message": "Lookup Successful",
              "timestamp": "2025-12-10T15:52:04.212Z",
              "data": {
                "pdf": {
                  "jobId": "5",
                  "status": "processing"
                },
                "title": "MR",
                "firstname": "JOSHUA",
                "surname": "MUSA",
                "nin": "09876543212",
                "birthdate": "01-01-1990",
                "birthstate": "Lagos",
                "birthlga": "Lagos Mainland",
                "birthcountry": "nigeria",
                "gender": "m",
                "telephoneno": "08012345678",
                "email": "",
                "residence_address": "2A MUSA ADE STREET",
                "residence_lga": "Ogba",
                "residence_state": "Lagos",
                "residence_town": "OGBA",
                "maritalstatus": "single",
                "religion": "islam",
                "profession": "ENGINEER",
                "educationallevel": "tertiary",
                "employmentstatus": "employed",
                "spoken_language": "YORUBA",
                "central_iD": "123456",
                "tracking_id": "ABC0DEFG5000XYZ"
              }
            }
            """;

        // https://docs.mono.co/api/lookup/nin - "Response with PDF (Completed)"
        private const string NinPdfCompletedJson = """
            {
              "status": "successful",
              "message": "Lookup Successful",
              "timestamp": "2025-12-10T15:52:04.212Z",
              "data": {
                "pdf": {
                  "jobId": "4",
                  "status": "completed",
                  "url": "https://api.withmono.com/v3/lookup/nin/f614d3f2.pdf"
                },
                "title": "MR",
                "firstname": "JOSHUA",
                "surname": "MUSA",
                "nin": "09876543212",
                "birthdate": "01-01-1990",
                "birthstate": "Lagos",
                "birthlga": "Lagos Mainland",
                "birthcountry": "nigeria",
                "gender": "m",
                "telephoneno": "08012345678",
                "email": "",
                "residence_address": "2A MUSA ADE STREET",
                "residence_lga": "Ogba",
                "residence_state": "Lagos",
                "residence_town": "OGBA",
                "maritalstatus": "single",
                "religion": "islam",
                "profession": "ENGINEER",
                "educationallevel": "tertiary",
                "employmentstatus": "employed",
                "spoken_language": "YORUBA",
                "central_iD": "123456",
                "tracking_id": "ABC0DEFG5000XYZ"
              }
            }
            """;

        // https://docs.mono.co/api/lookup/nin/job
        private const string NinJobCompletedJson = """
            {
                "status": "successful",
                "message": "Job status fetched successfully",
                "timestamp": "2025-12-10T12:42:44.264Z",
                "data": {
                    "id": "4",
                    "status": "completed",
                    "url": "https://api.withmono.com/v3/lookup/nin/f614.pdf"
                }
            }
            """;

        // https://docs.mono.co/api/lookup/nin/job - "Job Still Processing"
        private const string NinJobProcessingJson = """
            {
                "status": "successful",
                "message": "Job status fetched successfully",
                "timestamp": "2025-12-10T12:42:44.264Z",
                "data": {
                    "id": "5",
                    "status": "processing"
                }
            }
            """;

        // https://docs.mono.co/api/lookup/tin
        private const string TinJson = """
            {
                "status": "successful",
                "message": "Lookup Successful",
                "timestamp": "2024-05-10T11:04:03.540Z",
                "data": {
                    "taxpayer_name": "NOMO NIGERIA LIMITED",
                    "cac_reg_number": "RC1234567",
                    "firstin": "12345075-0001",
                    "jittin": "123450756",
                    "nrs_tin": "2622431609295",
                    "tax_office": "LAGOS LAGOS",
                    "phone_number": "08180416589",
                    "email": "hi@nomo.com",
                    "address": "PLOT 1230, AHMADU BELLO WAY, VICTORIA ISLAND, LAGOS, NIGERIA",
                    "tin_type": "CORPORATE"
                }
            }
            """;

        private static void ShouldBePost(RecordedRequest request, string path, string body)
        {
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe(path);
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBeNull();
            request.ShouldHaveJsonBody(body);
        }

        [Fact]
        public async Task AccountNumberLookupAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AccountNumberJson);

            var response = await client.Lookup.AccountNumberLookupAsync(
                new AccountNumberLookupRequest { NipCode = "000015", AccountNumber = "0123456789" });

            ShouldBePost(http.SingleRequest, "/v3/lookup/account-number", """{"nip_code":"000015","account_number":"0123456789"}""");
            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Lookup Successful");
            var data = response.Data.ShouldNotBeNull();
            data.Name.ShouldBe("SAMUEL OLAMIDE NOMO");
            data.AccountNumber.ShouldBe("0123456789");
            data.Bvn.ShouldBeNull();
            var bank = data.Bank.ShouldNotBeNull();
            bank.Name.ShouldBe("ZENITH INTERNATIONAL BANK PLC");
            bank.Code.ShouldBe("000015");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task AccountNumberLookupAsync_surfaces_the_documented_invalid_account_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Invalid account. please check the account number and try again",
                    "timestamp": "2024-05-22T06:08:43.208Z",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.AccountNumberLookupAsync(new AccountNumberLookupRequest { NipCode = "000015", AccountNumber = "1" }));

            ex.ApiMessage.ShouldBe("Invalid account. please check the account number and try again");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task HouseAddressVerificationAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AddressJson);

            var response = await client.Lookup.HouseAddressVerificationAsync(new HouseAddressVerificationRequest
            {
                MeterNumber = "45012345678",
                Address = "IKEJA UNDER BRIDGE LAGOS",
                DiscoCode = "IKEJA",
            });

            ShouldBePost(
                http.SingleRequest,
                "/v3/lookup/address",
                """{"meter_number":"45012345678","address":"IKEJA UNDER BRIDGE LAGOS","disco_code":"IKEJA"}""");
            response.Message.ShouldBe("Address successfully verified.");
            var data = response.Data.ShouldNotBeNull();
            data.Verified.ShouldBe(true);
            data.HouseAddress.ShouldBe("IKEJA UNDER BRIDGE LAGOS");
            data.HouseOwner.ShouldBe("ADAM SMITH");
            data.ConfidenceLevel.ShouldBe(1);
            data.DiscoCode.ShouldBe("IKEJA");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task HouseAddressVerificationAsync_surfaces_the_documented_errors()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                  "status": "failed",
                  "message": "Unable to verify address with this meter number. Please try again.",
                  "timestamp": "2024-05-14T03:24:25.638Z"
                }
                """,
                HttpStatusCode.BadRequest);
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "This service is temporarily unavailable.",
                    "timestamp": "2025-06-20T14:57:10.258Z",
                    "data": null
                }
                """,
                HttpStatusCode.InternalServerError);
            var body = new HouseAddressVerificationRequest { MeterNumber = "1", Address = "a", DiscoCode = "EKO" };

            var badRequest = await Should.ThrowAsync<MonoValidationException>(() => client.Lookup.HouseAddressVerificationAsync(body));
            var serverError = await Should.ThrowAsync<MonoServerException>(() => client.Lookup.HouseAddressVerificationAsync(body));

            badRequest.ApiMessage.ShouldBe("Unable to verify address with this meter number. Please try again.");
            serverError.ApiMessage.ShouldBe("This service is temporarily unavailable.");
            http.Requests.Count.ShouldBe(2);
        }

        [Fact]
        public async Task BanksListingNipAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BanksJson);

            var response = await client.Lookup.BanksListingNipAsync();

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/lookup/banks");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            var banks = response.Data.ShouldNotBeNull().Banks.ShouldNotBeNull();
            banks.Count.ShouldBe(3);
            banks[0].Name.ShouldBe("STERLING BANK");
            banks[0].BankCode.ShouldBeNull();
            banks[0].NipCode.ShouldBe("000001");
            banks[1].Name.ShouldBe("KEYSTONE BANK");
            banks[1].NipCode.ShouldBe("000002");
            banks[2].Name.ShouldBe("FCMB");
            banks[2].NipCode.ShouldBe("000003");
            banks[2].AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreditHistoryAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreditHistoryJson);

            var response = await client.Lookup.CreditHistoryAsync("xds", new CreditHistoryRequest { Bvn = "22412345012" });

            ShouldBePost(http.SingleRequest, "/v3/lookup/credit-history/xds", """{"bvn":"22412345012"}""");
            response.Message.ShouldBe("Report Fetched Successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Providers.ShouldBe(new[] { "xds" });

            var profile = data.Profile.ShouldNotBeNull();
            profile.FullName.ShouldBe("SAMUEL OLAMIDE");
            profile.Dob.ShouldBe("26-06-2020");
            var addresses = profile.AddressHistory.ShouldNotBeNull();
            addresses.Count.ShouldBe(2);
            addresses[0].Address.ShouldBe("8 Professor Gabriel Olusanya St, Lekki, Lagos");
            addresses[0].Type.ShouldBe("Residential");
            addresses[0].DateReported.ShouldBe("18-12-2019");
            addresses[1].DateReported.ShouldBe("17-01-2020");
            profile.EmailAddresses.ShouldBe(new[] { "samuel@neem.com" });
            profile.PhoneNumbers.ShouldBe(new[] { "08082838487" });
            profile.Gender.ShouldBe("male");
            var identifications = profile.Identifications.ShouldNotBeNull();
            identifications.Count.ShouldBe(3);
            identifications[0].Type.ShouldBe("BVN");
            identifications[0].No.ShouldBe("1223345533454");
            identifications[1].Type.ShouldBe("NIN");
            identifications[1].No.ShouldBe("");
            identifications[2].Type.ShouldBe("PENCOM");

            var institution = data.CreditHistory.ShouldNotBeNull().ShouldHaveSingleItem();
            institution.Institution.ShouldBe("GUARANTY TRUST BANK PLC");
            var loan = institution.History.ShouldNotBeNull().ShouldHaveSingleItem();
            loan.DateOpened.ShouldBe("30-06-2022");
            loan.OpeningBalance.ShouldBe(0m);
            loan.Currency.ShouldBe("NGN");
            loan.PerformanceStatus.ShouldBe("performing");
            loan.Tenor.ShouldBe(0m);
            loan.ClosedDate.ShouldBe("21-06-2022");
            loan.LoanStatus.ShouldBe("open");
            loan.RepaymentFrequency.ShouldBe("monthly");
            loan.RepaymentAmount.ShouldBe(23000000m);
            var schedule = loan.RepaymentSchedule.ShouldNotBeNull().ShouldHaveSingleItem();
            schedule.Date.ShouldBe("06-2022");
            schedule.Status.ShouldBe("pending");

            data.AdditionalProperties.ShouldBeEmpty();
            profile.AdditionalProperties.ShouldBeEmpty();
            loan.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData("crc", "/v3/lookup/credit-history/crc")]
        [InlineData("all", "/v3/lookup/credit-history/all")]
        [InlineData("a/b c", "/v3/lookup/credit-history/a%2Fb%20c")]
        public async Task CreditHistoryAsync_puts_the_escaped_provider_in_the_path(string provider, string expectedPath)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(CreditHistoryJson);

            await client.Lookup.CreditHistoryAsync(provider, new CreditHistoryRequest { Bvn = "22412345012" });

            http.SingleRequest.PathAndQuery.ShouldBe(expectedPath);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task CreditHistoryAsync_rejects_a_missing_provider(string? provider)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.CreditHistoryAsync(provider!, new CreditHistoryRequest { Bvn = "22412345012" }));

            ex.ParamName.ShouldBe("provider");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task CreditHistoryAsync_surfaces_the_documented_invalid_bvn_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Invalid payload please check your request and try again."
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.CreditHistoryAsync("xds", new CreditHistoryRequest { Bvn = "1" }));

            ex.ApiMessage.ShouldBe("Invalid payload please check your request and try again.");
        }

        [Fact]
        public async Task DriversLicenseLookupAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(DriversLicenseJson);

            var response = await client.Lookup.DriversLicenseLookupAsync(new DriversLicenseLookupRequest
            {
                LicenseNumber = "AAD23208212298",
                DateOfBirth = "2020-06-01",
                FirstName = "Samuel",
                LastName = "Olamide",
            });

            ShouldBePost(
                http.SingleRequest,
                "/v3/lookup/driver_license",
                """{"license_number":"AAD23208212298","date_of_birth":"2020-06-01","first_name":"Samuel","last_name":"Olamide"}""");
            var data = response.Data.ShouldNotBeNull();
            data.Gender.ShouldBe("Male");
            data.Photo.ShouldBe("/9j+5tAFgcMefpRTuI/9k=");
            data.LicenseNo.ShouldBe("AAD23208212298");
            data.FirstName.ShouldBe("Samuel");
            data.LastName.ShouldBe("Olamide");
            data.MiddleName.ShouldBeNull();
            data.IssuedDate.ShouldBe("2020-06-01");
            data.ExpiryDate.ShouldBe("2030-06-01");
            data.StateOfIssue.ShouldBe("LAGOS");
            data.BirthDate.ShouldBe("2020-06-01");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InternationalPassportLookupAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(PassportJson);

            var response = await client.Lookup.InternationalPassportLookupAsync(new InternationalPassportLookupRequest
            {
                PassportNumber = "B50500882",
                LastName = "Hassan",
                DateOfBirth = "1996-05-06",
            });

            ShouldBePost(
                http.SingleRequest,
                "/v3/lookup/passport",
                """{"passport_number":"B50500882","last_name":"Hassan","date_of_birth":"1996-05-06"}""");
            response.Message.ShouldBe("Lookup Successful");
            var data = response.Data.ShouldNotBeNull();
            data.PassportNumber.ShouldBe("B50500882");
            data.IssuedDate.ShouldBeNull();
            data.ExpiryDate.ShouldBeNull();
            data.DocumentType.ShouldBe("Standard E-passport");
            data.IssuedAt.ShouldBeNull();
            data.FirstName.ShouldBe("Abdulhamid");
            data.LastName.ShouldBe("Hassan");
            data.MiddleName.ShouldBe("Tomiwa");
            data.Dob.ShouldBe("06/05/1996");
            data.Gender.ShouldBe("Male");
            data.Photo.ShouldBeNull();
            data.Signature.ShouldBeNull();
            data.Number.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InternationalPassportLookupAsync_maps_the_older_response_shape()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(PassportLegacyJson);

            var response = await client.Lookup.InternationalPassportLookupAsync(new InternationalPassportLookupRequest
            {
                PassportNumber = "A12345678",
                LastName = "SMITH",
                DateOfBirth = "1994-11-25",
            });

            var data = response.Data.ShouldNotBeNull();
            data.PassportNumber.ShouldBeNull();
            data.Number.ShouldBe("123456");
            data.ReferenceId.ShouldBe("998877");
            data.IssuedDate.ShouldBe("20/05/2020");
            data.ExpiryDate.ShouldBe("19/05/2025");
            data.DocumentType.ShouldBe("Standard Passport");
            data.IssuedAt.ShouldBe("IKOYI, LAGOS");
            data.FirstName.ShouldBe("ADAM");
            data.Dob.ShouldBe("25/11/1994");
            data.Photo.ShouldBe("data:image/jpg;base64,/9j/4AAQSkZJ...Jsv/9k=");
            data.Signature.ShouldBe("data:image/jpg;base64,/9j/4AAQSkZJ...Jsv/9k=");
            data.Mobile.ShouldBe("");
            data.AdditionalProperties.ShouldBeEmpty();
            ((string?)response.Json.ShouldNotBeNull()["number"]).ShouldBe("A12345678");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InternationalPassportLookupAsync_rejects_a_missing_date_of_birth_before_sending()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.InternationalPassportLookupAsync(new InternationalPassportLookupRequest { PassportNumber = "B50500882", LastName = "Hassan" }));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith("date_of_birth is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task MashupLookupAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(MashupJson);

            var response = await client.Lookup.MashupLookupAsync(
                new MashupLookupRequest { Nin = "12345678901", Bvn = "22412345012", DateOfBirth = "1960-10-01" });

            ShouldBePost(
                http.SingleRequest,
                "/v3/lookup/mashup",
                """{"nin":"12345678901","bvn":"22412345012","date_of_birth":"1960-10-01"}""");
            var data = response.Data.ShouldNotBeNull();
            var personal = data.PersonalInformation.ShouldNotBeNull();
            personal.Title.ShouldBe("Mr");
            personal.FirstName.ShouldBe("Foo");
            personal.MiddleName.ShouldBe("");
            personal.Surname.ShouldBe("Bar");
            personal.Gender.ShouldBe("Male");
            personal.Dob.ShouldBe("1906-09-05");
            personal.BirthDate.ShouldBe("1990-01-01");
            personal.BirthCountry.ShouldBe("Nigeria");
            personal.BirthState.ShouldBe("Lagos");
            personal.BirthLga.ShouldBe("Lagos Mainland");
            personal.MaritalStatus.ShouldBe("Single");
            personal.Email.ShouldBe("foobar@gmail.com");
            personal.TelephoneNo.ShouldBe("08057431234");
            personal.Occupation.ShouldBe("Engineer");
            personal.LgaOfOrigin.ShouldBe("Abeokuta South");
            personal.StateOfOrigin.ShouldBe("Ogun State");
            personal.WatchListed.ShouldBe(false);
            var ids = data.IdentificationNumbers.ShouldNotBeNull();
            ids.Nin.ShouldBe("0000000000");
            ids.Bvn.ShouldBe("0000000000");
            var residence = data.ResidenceInformation.ShouldNotBeNull();
            residence.Address.ShouldBe("2A Musa Ade Street");
            residence.Town.ShouldBe("Ogba");
            residence.Lga.ShouldBe("Ikeja");
            residence.State.ShouldBe("Lagos State");
            residence.ResidenceStatus.ShouldBe("Birth");
            data.Biometrics.ShouldNotBeNull().Photo.ShouldBe("/9j/4AAQSkZJRgABAgAAAQABAAD/pYH//Z");
            data.AdditionalProperties.ShouldBeEmpty();
            personal.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task MashupLookupAsync_surfaces_the_documented_identity_mismatch_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Lookup data mismatch, please check data supplied and try again",
                    "timestamp": "2024-05-22T06:20:51.569Z",
                    "data": null
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.MashupLookupAsync(new MashupLookupRequest { Nin = "1", Bvn = "2", DateOfBirth = "1960-10-01" }));

            ex.ApiMessage.ShouldBe("Lookup data mismatch, please check data supplied and try again");
        }

        [Fact]
        public async Task NinLookupAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NinJson);

            var response = await client.Lookup.NinLookupAsync(new NinLookupRequest { Nin = "09876543212" });

            ShouldBePost(http.SingleRequest, "/v3/lookup/nin", """{"nin":"09876543212"}""");
            response.Message.ShouldBe("NIN Lookup Successfull");
            var data = response.Data.ShouldNotBeNull();
            data.Pdf.ShouldBeNull();
            data.BirthCountry.ShouldBe("nigeria");
            data.BirthDate.ShouldBe("01-01-1990");
            data.BirthLga.ShouldBe("Lagos Mainland");
            data.BirthState.ShouldBe("Lagos");
            data.EducationalLevel.ShouldBe("tertiary");
            data.Email.ShouldBe("");
            data.EmploymentStatus.ShouldBe("employed");
            data.FirstName.ShouldBe("WIGO");
            data.Gender.ShouldBe("m");
            data.Height.ShouldBe("150");
            data.MaritalStatus.ShouldBe("single");
            data.MiddleName.ShouldBe("SAMUEL");
            data.Nin.ShouldBe("09876543212");
            data.NokAddress1.ShouldBe("3B MICHAEL WISDOM STREET");
            data.NokAddress2.ShouldBe("");
            data.NokFirstName.ShouldBe("AISHA");
            data.NokLga.ShouldBe("Lagos Island");
            data.NokMiddleName.ShouldBe("");
            data.NokPostalCode.ShouldBe("");
            data.NokState.ShouldBe("Lagos");
            data.NokSurname.ShouldBe("AGBA");
            data.NokTown.ShouldBe("FESTAC");
            data.OSpokenLang.ShouldBe("");
            data.PFirstName.ShouldBe("");
            data.Photo.ShouldBe("/9j/4AAQSkZJRgABAgAAAQABAAD/pYH//Z");
            data.PMiddleName.ShouldBe("");
            data.Profession.ShouldBe("ENGINEER");
            data.PSurname.ShouldBe("");
            data.Religion.ShouldBe("islam");
            data.ResidenceAddress.ShouldBe("2A MUSA ADE STREET");
            data.ResidenceLga.ShouldBe("Ogba");
            data.ResidenceState.ShouldBe("Lagos");
            data.ResidenceTown.ShouldBe("OGBA");
            data.ResidenceStatus.ShouldBe("birth");
            data.SelfOriginLga.ShouldBe("");
            data.SelfOriginPlace.ShouldBe("");
            data.SelfOriginState.ShouldBe("");
            data.Signature.ShouldBe("/9j/4AAQSkZJRgABAQEAlgCWAAD/XYZ//2Q==");
            data.SpokenLanguage.ShouldBe("YORUBA");
            data.Surname.ShouldBe("MUSA");
            data.TelephoneNo.ShouldBe("08012345678");
            data.Title.ShouldBe("mr");
            data.UserId.ShouldBe("");
            data.VNin.ShouldBe("");
            data.CentralId.ShouldBe("123456");
            data.TrackingId.ShouldBe("ABC0DEFG5000XYZ");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task NinLookupAsync_maps_every_field_of_the_sandbox_reply()
        {
            // Shaped like a reply recorded from Mono's sandbox: the same keys, in the same order, with synthetic values.
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""
                {
                    "status": "successful",
                    "message": "Lookup Successful",
                    "timestamp": "2026-01-02T03:04:05.006Z",
                    "data": {
                        "firstname": "Test", "surname": "Person", "middlename": "Example", "birthdate": "01-01-2000",
                        "userid": "TEST-0001", "gender": "m", "maiden_name": "Maiden", "telephoneno": "08000000001",
                        "vnin": "10000000003", "self_origin_lga": "", "heigth": "", "birthstate": null, "signature": null,
                        "religion": "", "educationallevel": "", "maritalstatus": "", "self_origin_state": "",
                        "spoken_language": "", "self_origin_place": "", "residence_town": "", "nok_town": "",
                        "residence_state": "Test State", "residence_address": null, "birthcountry": "testland",
                        "psurname": "", "pfirstname": "", "nok_lga": null, "nok_address2": "", "nok_state": null,
                        "nok_surname": null, "nok_firstname": null, "nspokenlang": "ENGLISH", "ospokenlang": null,
                        "residencestatus": null, "pmiddlename": "", "email": "test@example.com", "nok_postalcode": "",
                        "nin": "10000000003", "employmentstatus": null, "state_of_origin": "Origin State",
                        "lga_origin": "Origin LGA", "birthlga": "Birth LGA", "residence_lga": "Residence LGA", "title": "Mr",
                        "profession": "", "nok_address1": null, "photo": "AAAA", "nok_middlename": "", "tracking_id": "",
                        "central_iD": ""
                    }
                }
                """);

            var response = await client.Lookup.NinLookupAsync(new NinLookupRequest { Nin = "10000000003" });

            var data = response.Data.ShouldNotBeNull();
            data.FirstName.ShouldBe("Test");
            data.Nin.ShouldBe("10000000003");
            data.MaidenName.ShouldBe("Maiden");
            data.NSpokenLang.ShouldBe("ENGLISH");
            data.StateOfOrigin.ShouldBe("Origin State");
            data.LgaOrigin.ShouldBe("Origin LGA");
            data.OSpokenLang.ShouldBeNull();
            data.BirthState.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task NinLookupAsync_sends_the_output_query_and_maps_the_processing_pdf_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NinPdfProcessingJson);

            var response = await client.Lookup.NinLookupAsync(
                new NinLookupRequest { Nin = "09876543212", DateOfBirth = "1990-01-01" },
                new NinLookupQuery { Output = "pdf" });

            ShouldBePost(http.SingleRequest, "/v3/lookup/nin?output=pdf", """{"nin":"09876543212","date_of_birth":"1990-01-01"}""");
            var data = response.Data.ShouldNotBeNull();
            var pdf = data.Pdf.ShouldNotBeNull();
            pdf.JobId.ShouldBe("5");
            pdf.Status.ShouldBe("processing");
            pdf.Url.ShouldBeNull();
            data.Title.ShouldBe("MR");
            data.FirstName.ShouldBe("JOSHUA");
            data.Surname.ShouldBe("MUSA");
            data.Nin.ShouldBe("09876543212");
            data.CentralId.ShouldBe("123456");
            data.TrackingId.ShouldBe("ABC0DEFG5000XYZ");
            data.Photo.ShouldBeNull();
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task NinLookupAsync_maps_the_completed_pdf_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NinPdfCompletedJson);

            var response = await client.Lookup.NinLookupAsync(new NinLookupRequest { Nin = "09876543212" }, new NinLookupQuery { Output = "pdf" });

            var pdf = response.Data.ShouldNotBeNull().Pdf.ShouldNotBeNull();
            pdf.JobId.ShouldBe("4");
            pdf.Status.ShouldBe("completed");
            pdf.Url.ShouldBe("https://api.withmono.com/v3/lookup/nin/f614d3f2.pdf");
            pdf.AdditionalProperties.ShouldBeEmpty();
            response.Data!.SpokenLanguage.ShouldBe("YORUBA");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task NinLookupAsync_sends_no_query_when_the_output_is_not_set()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NinJson);

            await client.Lookup.NinLookupAsync(new NinLookupRequest { Nin = "09876543212" }, new NinLookupQuery());

            http.SingleRequest.PathAndQuery.ShouldBe("/v3/lookup/nin");
        }

        [Fact]
        public async Task NinLookupAsync_surfaces_the_documented_invalid_nin_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Sorry, lookup failed. Please check the details and try again",
                    "timestamp": "2024-05-22T06:02:00.961Z"
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(() => client.Lookup.NinLookupAsync(new NinLookupRequest { Nin = "1" }));

            ex.ApiMessage.ShouldBe("Sorry, lookup failed. Please check the details and try again");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task PollNinJobAsync_sends_the_documented_request_and_maps_the_completed_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NinJobCompletedJson);

            var response = await client.Lookup.PollNinJobAsync("4");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/lookup/nin/4/job");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Body.ShouldBeNull();

            response.Message.ShouldBe("Job status fetched successfully");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("4");
            data.Status.ShouldBe("completed");
            data.Url.ShouldBe("https://api.withmono.com/v3/lookup/nin/f614.pdf");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task PollNinJobAsync_maps_the_processing_response_and_escapes_the_job_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(NinJobProcessingJson);

            var response = await client.Lookup.PollNinJobAsync("a/b c");

            http.SingleRequest.PathAndQuery.ShouldBe("/v3/lookup/nin/a%2Fb%20c/job");
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("5");
            data.Status.ShouldBe("processing");
            data.Url.ShouldBeNull();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task PollNinJobAsync_rejects_a_missing_job_id(string? jobId)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Lookup.PollNinJobAsync(jobId!));

            ex.ParamName.ShouldBe("jobId");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task TinLookupAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(TinJson);

            var response = await client.Lookup.TinLookupAsync(new TinLookupRequest { Number = "12345075-0001", Channel = "TIN" });

            ShouldBePost(http.SingleRequest, "/v3/lookup/tin", """{"number":"12345075-0001","channel":"TIN"}""");
            response.Message.ShouldBe("Lookup Successful");
            var data = response.Data.ShouldNotBeNull();
            data.TaxpayerName.ShouldBe("NOMO NIGERIA LIMITED");
            data.CacRegNumber.ShouldBe("RC1234567");
            data.FirsTin.ShouldBe("12345075-0001");
            data.JitTin.ShouldBe("123450756");
            data.NrsTin.ShouldBe("2622431609295");
            data.TaxOffice.ShouldBe("LAGOS LAGOS");
            data.PhoneNumber.ShouldBe("08180416589");
            data.Email.ShouldBe("hi@nomo.com");
            data.Address.ShouldBe("PLOT 1230, AHMADU BELLO WAY, VICTORIA ISLAND, LAGOS, NIGERIA");
            data.TinType.ShouldBe("CORPORATE");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task TinLookupAsync_surfaces_the_documented_invalid_tin_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                """
                {
                    "status": "failed",
                    "message": "Sorry, invalid tax information provided. Please check and retry",
                    "timestamp": "2024-05-22T05:57:13.941Z"
                }
                """,
                HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.TinLookupAsync(new TinLookupRequest { Number = "1", Channel = "TIN" }));

            ex.ApiMessage.ShouldBe("Sorry, invalid tax information provided. Please check and retry");
        }

        [Fact]
        public async Task Operations_reject_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();
            var lookup = client.Lookup;

            (await Should.ThrowAsync<ArgumentNullException>(() => lookup.AccountNumberLookupAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => lookup.HouseAddressVerificationAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => lookup.CreditHistoryAsync("xds", null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => lookup.DriversLicenseLookupAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => lookup.InternationalPassportLookupAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => lookup.MashupLookupAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => lookup.NinLookupAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => lookup.TinLookupAsync(null!))).ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        // Each case sets every other field and leaves one required field null (Python's required arguments).
        private static readonly Dictionary<string, (string WireName, Func<ILookupResource, Task> Send)> RequiredFieldCases = new()
        {
            ["AccountNumberLookupAsync without nip_code"] = ("nip_code",
                l => l.AccountNumberLookupAsync(new AccountNumberLookupRequest { AccountNumber = "0123456789" })),
            ["AccountNumberLookupAsync without account_number"] = ("account_number",
                l => l.AccountNumberLookupAsync(new AccountNumberLookupRequest { NipCode = "000015" })),
            ["HouseAddressVerificationAsync without meter_number"] = ("meter_number",
                l => l.HouseAddressVerificationAsync(new HouseAddressVerificationRequest { Address = "1 Road", DiscoCode = "IKEJA" })),
            ["HouseAddressVerificationAsync without address"] = ("address",
                l => l.HouseAddressVerificationAsync(new HouseAddressVerificationRequest { MeterNumber = "123", DiscoCode = "IKEJA" })),
            ["HouseAddressVerificationAsync without disco_code"] = ("disco_code",
                l => l.HouseAddressVerificationAsync(new HouseAddressVerificationRequest { MeterNumber = "123", Address = "1 Road" })),
            ["CreditHistoryAsync without bvn"] = ("bvn",
                l => l.CreditHistoryAsync("xds", new CreditHistoryRequest())),
            ["DriversLicenseLookupAsync without license_number"] = ("license_number",
                l => l.DriversLicenseLookupAsync(new DriversLicenseLookupRequest { DateOfBirth = "2020-06-01", FirstName = "Samuel", LastName = "Olamide" })),
            ["DriversLicenseLookupAsync without date_of_birth"] = ("date_of_birth",
                l => l.DriversLicenseLookupAsync(new DriversLicenseLookupRequest { LicenseNumber = "AAD23208212298", FirstName = "Samuel", LastName = "Olamide" })),
            ["DriversLicenseLookupAsync without first_name"] = ("first_name",
                l => l.DriversLicenseLookupAsync(new DriversLicenseLookupRequest { LicenseNumber = "AAD23208212298", DateOfBirth = "2020-06-01", LastName = "Olamide" })),
            ["DriversLicenseLookupAsync without last_name"] = ("last_name",
                l => l.DriversLicenseLookupAsync(new DriversLicenseLookupRequest { LicenseNumber = "AAD23208212298", DateOfBirth = "2020-06-01", FirstName = "Samuel" })),
            ["InternationalPassportLookupAsync without passport_number"] = ("passport_number",
                l => l.InternationalPassportLookupAsync(new InternationalPassportLookupRequest { LastName = "Hassan", DateOfBirth = "1996-05-06" })),
            ["InternationalPassportLookupAsync without last_name"] = ("last_name",
                l => l.InternationalPassportLookupAsync(new InternationalPassportLookupRequest { PassportNumber = "B50500882", DateOfBirth = "1996-05-06" })),
            ["InternationalPassportLookupAsync without date_of_birth"] = ("date_of_birth",
                l => l.InternationalPassportLookupAsync(new InternationalPassportLookupRequest { PassportNumber = "B50500882", LastName = "Hassan" })),
            ["MashupLookupAsync without nin"] = ("nin",
                l => l.MashupLookupAsync(new MashupLookupRequest { Bvn = "10987654321", DateOfBirth = "1960-10-01" })),
            ["MashupLookupAsync without bvn"] = ("bvn",
                l => l.MashupLookupAsync(new MashupLookupRequest { Nin = "12345678901", DateOfBirth = "1960-10-01" })),
            ["MashupLookupAsync without date_of_birth"] = ("date_of_birth",
                l => l.MashupLookupAsync(new MashupLookupRequest { Nin = "12345678901", Bvn = "10987654321" })),
            ["NinLookupAsync without nin"] = ("nin",
                l => l.NinLookupAsync(new NinLookupRequest { DateOfBirth = "1990-01-01" })),
            ["TinLookupAsync without number"] = ("number",
                l => l.TinLookupAsync(new TinLookupRequest { Channel = "TIN" })),
            ["TinLookupAsync without channel"] = ("channel",
                l => l.TinLookupAsync(new TinLookupRequest { Number = "12345075-0001" })),
        };

        public static TheoryData<string> RequiredFieldCaseNames() => new(RequiredFieldCases.Keys);

        [Theory]
        [MemberData(nameof(RequiredFieldCaseNames))]
        public async Task Required_fields_are_checked_before_sending(string name)
        {
            var (wireName, send) = RequiredFieldCases[name];
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => send(client.Lookup));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith($"{wireName} is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task Required_fields_accept_an_empty_string()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");

            await client.Lookup.TinLookupAsync(new TinLookupRequest { Number = "", Channel = "" });

            http.SingleRequest.Body.ShouldBe("""{"number":"","channel":""}""");
        }
    }
}
