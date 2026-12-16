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
    public class LookupPhoneResourceTests
    {
        // Example responses from https://docs.mono.co/api/phone/initiate
        private const string InitiateJson = """
            {
              "status": "successful",
              "message": "OTP sent",
              "timestamp": "2026-07-23T12:43:35.103Z",
              "data": {
                "reference": "421c9d0b-ec5e-4b03-9895-187531b5673d",
                "expires_in_seconds": 300
              }
            }
            """;

        private const string InvalidPhoneJson = """
            {
              "status": "failed",
              "timestamp": "2026-07-31T10:19:02.070Z",
              "message": "Invalid phone number provided. Please provide a valid Nigerian phone number."
            }
            """;

        // Example response from https://docs.mono.co/api/phone/verify
        private const string VerifyJson = """
            {
              "status": "successful",
              "message": "Lookup Successful",
              "timestamp": "2026-07-31T11:55:37.629Z",
              "data": {
                "nin": "35012345678",
                "first_name": "JOHN",
                "last_name": "DOE",
                "middle_name": "AUSTIN",
                "date_of_birth": "01-12-1980",
                "gender": "m",
                "phone_number": "2348123456789",
                "residence_address_line1": "NO 256, ANON ROAD, GARKI, ABUJA",
                "photo": "base64_image_data",
                "signature": "base64_signature_data"
              }
            }
            """;

        [Fact]
        public async Task InitiatePhoneNumberNinLookupAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InitiateJson);

            var response = await client.Lookup.Phone.InitiatePhoneNumberNinLookupAsync(
                new InitiatePhoneNumberNinLookupRequest { PhoneNumber = "07012300000" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/phone/initiate");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-session-id").ShouldBeNull();
            request.ShouldHaveJsonBody("""{"phone_number":"07012300000"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("OTP sent");
            var data = response.Data.ShouldNotBeNull();
            data.Reference.ShouldBe("421c9d0b-ec5e-4b03-9895-187531b5673d");
            data.ExpiresInSeconds.ShouldBe(300);
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiatePhoneNumberNinLookupAsync_surfaces_the_documented_invalid_phone_number_400()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(InvalidPhoneJson, HttpStatusCode.BadRequest);

            var ex = await Should.ThrowAsync<MonoValidationException>(
                () => client.Lookup.Phone.InitiatePhoneNumberNinLookupAsync(new InitiatePhoneNumberNinLookupRequest { PhoneNumber = "1" }));

            ex.ApiMessage.ShouldBe("Invalid phone number provided. Please provide a valid Nigerian phone number.");
            ex.Status.ShouldBe("failed");
        }

        [Fact]
        public async Task VerifyPhoneNumberNinOtpAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(VerifyJson);

            var response = await client.Lookup.Phone.VerifyPhoneNumberNinOtpAsync(
                new VerifyPhoneNumberNinOtpRequest { Reference = "421c9d0b-ec5e-4b03-9895-787231b1173a", Otp = "449127" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/phone/verify");
            request.Header("x-session-id").ShouldBeNull();
            request.ShouldHaveJsonBody("""{"reference":"421c9d0b-ec5e-4b03-9895-787231b1173a","otp":"449127"}""");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Lookup Successful");
            var data = response.Data.ShouldNotBeNull();
            data.Nin.ShouldBe("35012345678");
            data.FirstName.ShouldBe("JOHN");
            data.LastName.ShouldBe("DOE");
            data.MiddleName.ShouldBe("AUSTIN");
            data.DateOfBirth.ShouldBe("01-12-1980");
            data.Gender.ShouldBe("m");
            data.PhoneNumber.ShouldBe("2348123456789");
            data.ResidenceAddressLine1.ShouldBe("NO 256, ANON ROAD, GARKI, ABUJA");
            data.Photo.ShouldBe("base64_image_data");
            data.Signature.ShouldBe("base64_signature_data");
            data.AdditionalProperties.ShouldBeEmpty();
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task PhoneNumberNinLookupAsync_posts_to_the_bare_route_and_returns_untyped_data()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"Lookup Successful","data":{"nin":"10000000002"}}""");

            var response = await client.Lookup.Phone.PhoneNumberNinLookupAsync(
                new PhoneNumberNinLookupRequest { PhoneNumber = "08000000001" });

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Post);
            request.PathAndQuery.ShouldBe("/v3/lookup/phone");
            request.ShouldHaveJsonBody("""{"phone_number":"08000000001"}""");

            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldBeOfType<JObject>();
            ((string?)data["nin"]).ShouldBe("10000000002");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task Operations_reject_a_null_request()
        {
            var (client, http) = MonoTestClient.Create();
            var phone = client.Lookup.Phone;

            (await Should.ThrowAsync<ArgumentNullException>(() => phone.InitiatePhoneNumberNinLookupAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => phone.VerifyPhoneNumberNinOtpAsync(null!))).ParamName.ShouldBe("request");
            (await Should.ThrowAsync<ArgumentNullException>(() => phone.PhoneNumberNinLookupAsync(null!))).ParamName.ShouldBe("request");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task InitiatePhoneNumberNinLookupAsync_requires_the_phone_number()
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Phone.InitiatePhoneNumberNinLookupAsync(new InitiatePhoneNumberNinLookupRequest()));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith("phone_number is required.");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task PhoneNumberNinLookupAsync_requires_the_phone_number()
        {
            var (client, http) = MonoTestClient.Create();

            var empty = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Phone.PhoneNumberNinLookupAsync(new PhoneNumberNinLookupRequest()));
            // Only the typed property satisfies the required field.
            var extraOnly = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Phone.PhoneNumberNinLookupAsync(
                    new PhoneNumberNinLookupRequest { AdditionalProperties = { ["phone_number"] = "07012300000" } }));

            foreach (var ex in new[] { empty, extraOnly })
            {
                ex.ParamName.ShouldBe("request");
                ex.Message.ShouldStartWith("phone_number is required.");
            }

            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task PhoneNumberNinLookupAsync_sends_one_phone_number_key()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");

            await client.Lookup.Phone.PhoneNumberNinLookupAsync(new PhoneNumberNinLookupRequest
            {
                PhoneNumber = "07012300000",
                AdditionalProperties = { ["phone_number"] = "+2347012300000" },
            });

            http.SingleRequest.Body.ShouldBe("""{"phone_number":"+2347012300000"}""");
        }

        [Fact]
        public async Task PhoneNumberNinLookupAsync_sends_extra_fields_after_the_phone_number()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","data":null}""");

            await client.Lookup.Phone.PhoneNumberNinLookupAsync(new PhoneNumberNinLookupRequest
            {
                PhoneNumber = "07012300000",
                AdditionalProperties = { ["extra"] = 1, ["note"] = JValue.CreateNull() },
            });

            http.SingleRequest.Body.ShouldBe("""{"phone_number":"07012300000","extra":1,"note":null}""");
        }

        [Theory]
        [InlineData("reference")]
        [InlineData("otp")]
        public async Task VerifyPhoneNumberNinOtpAsync_requires_reference_and_otp(string missing)
        {
            var (client, http) = MonoTestClient.Create();
            var request = missing == "reference"
                ? new VerifyPhoneNumberNinOtpRequest { Otp = "449127" }
                : new VerifyPhoneNumberNinOtpRequest { Reference = "ref-1" };

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Lookup.Phone.VerifyPhoneNumberNinOtpAsync(request));

            ex.ParamName.ShouldBe("request");
            ex.Message.ShouldStartWith($"{missing} is required.");
            http.Requests.ShouldBeEmpty();
        }
    }
}
