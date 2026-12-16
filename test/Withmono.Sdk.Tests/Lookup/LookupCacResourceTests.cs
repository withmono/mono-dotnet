using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Lookup;
using Withmono.Sdk.Models.Lookup;
using Withmono.Sdk.Tests.Infrastructure;
using Newtonsoft.Json.Linq;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Lookup
{
    // The documented example responses are in LookupCacResourceTests.Examples.cs.
    public partial class LookupCacResourceTests
    {
        private const string NotFoundMessage =
            "We couldn't find any matching records based on the information you provided. Please double-check the parameters you passed and try again";

        private static void ShouldBeAPlainGet(RecordedRequest request, string pathAndQuery)
        {
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe(pathAndQuery);
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();
        }

        // ------------------------------------------------------------------ Lookup a Business

        [Fact]
        public async Task LookupABusinessAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LookupABusinessJson);

            var response = await client.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Search = "mono", Exact = true });

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac?search=mono&exact=true");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("CAC lookup successful");
            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 2, 15, 10, 23, 18, 940, TimeSpan.Zero));
            var business = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            business.NatureOfBusinessName.ShouldBeJsonNull();
            business.ClassificationId.ShouldBe(1);
            business.DelistingStatus.ShouldBeJsonNull();
            business.CompanyTypeName.ShouldBeJsonNull();
            business.Active.ShouldBe(true);
            business.Id.ShouldBe(1234567L);
            business.Classification.ShouldBeNull();
            business.BusinessCommencementDate.ShouldBe("2020-10-12T23:00:00.000+00:00");
            business.ApprovedName.ShouldBe("ABC CONCEPT");
            business.BranchAddress.ShouldBe("ABC SALOON");
            business.RegistrationApproved.ShouldBe(true);
            business.HeadOfficeAddress.ShouldBeJsonNull();
            business.Objectives.ShouldBeNull();
            business.RegistrationDate.ShouldBe("2021-02-08T02:19:11.002+00:00");
            business.Email.ShouldBe("abc@gmail.com");
            business.Address.ShouldBe("ABC SALOON");
            business.City.ShouldBe("JALINGO");
            business.Lga.ShouldBe("Jalingo");
            business.RcNumber.ShouldBe("7654321");
            business.State.ShouldBe("TARABA");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task LookupABusinessAsync_encodes_the_search_term_and_omits_unset_parameters()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LookupABusinessJson);
            http.EnqueueJson(LookupABusinessJson);

            await client.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Search = "abc & sons", Exact = false });
            await client.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Search = "7654321" });

            http.Requests[0].PathAndQuery.ShouldBe("/v3/lookup/cac?search=abc%20%26%20sons&exact=false");
            http.Requests[1].PathAndQuery.ShouldBe("/v3/lookup/cac?search=7654321");
        }

        [Fact]
        public async Task LookupABusinessAsync_requires_search()
        {
            var (client, http) = MonoTestClient.Create();

            var withoutQuery = await Should.ThrowAsync<ArgumentException>(() => client.Lookup.Cac.LookupABusinessAsync());
            var withoutSearch = await Should.ThrowAsync<ArgumentException>(
                () => client.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Exact = true }));

            foreach (var ex in new[] { withoutQuery, withoutSearch })
            {
                ex.ParamName.ShouldBe("query");
                ex.Message.ShouldStartWith("search is required.");
            }

            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task LookupABusinessAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(BusinessNotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(
                () => client.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Search = "nothing" }));

            ex.StatusCode.ShouldBe(HttpStatusCode.NotFound);
            ex.Status.ShouldBe("failed");
            ex.ApiMessage.ShouldBe(NotFoundMessage);
        }

        // ------------------------------------------------------------------ Directors / Shareholders / Secretary

        [Fact]
        public async Task LookupTheDirectorsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LookupTheDirectorsJson);

            var response = await client.Lookup.Cac.LookupTheDirectorsAsync("1234567");

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/company/1234567/directors");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("CAC lookup successful");
            var director = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            director.Id.ShouldBe(6706910L);
            director.Surname.ShouldBe("SAMUEL");
            director.Firstname.ShouldBe("OLAMIDE");
            director.OtherName.ShouldBe("NOMO");
            director.Email.ShouldBe(string.Empty);
            director.BusinessEmail.ShouldBe("samuel@neem.com");
            director.PhoneNumber.ShouldBeNull();
            director.Gender.ShouldBe("MALE");
            director.Age.ShouldBe(56);
            director.State.ShouldBe("LAGOS");
            director.AccreditationNumber.ShouldBe(string.Empty);
            director.LastVisit.ShouldBe(0L);
            director.FormType.ShouldBe("International Passport");
            director.IsChairman.ShouldBeNull();
            director.NumSharesAlloted.ShouldBe(1L);
            director.TypeOfShares.ShouldBe("ORDINARY");
            director.DateOfBirth.ShouldBe("1995-05-05T23:00:00.000+00:00");
            director.Status.ShouldBe("ACTIVE");
            director.DateOfAppointment.ShouldBeNull();
            director.IdentityNumber.ShouldBe("A0345456618");
            var processType = director.ProcessTypeFk.ShouldNotBeNull();
            processType.Id.ShouldBe(6564L);
            processType.Name.ShouldBe("COMPANY_REGISTRATION");
            processType.Description.ShouldBe("Company Registration");
            processType.Amount.ShouldBe(1m);
            processType.Type.ShouldBeJsonNull();
            processType.ProductId.ShouldBe("511111119");
            processType.BankCode.ShouldBe("25670");
            var country = director.CountryFk.ShouldNotBeNull();
            country.Id.ShouldBe(1L);
            country.Name.ShouldBe("NIGERIA");
            country.Code.ShouldBe("NIGERIA");
            director.Nationality.ShouldBeNull();
            director.Address.ShouldBe("40, BUHARI CRESCENT GRA");
            director.BusinessAddress.ShouldBe("25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA");
            director.AffiliatesResidentialAddress.ShouldBeJsonNull();
            director.AffiliatesPscInformation.ShouldBe(67364910L);
            director.LegalOwnersOfInterests.ShouldBeOfType<JArray>().ShouldBeEmpty();
            director.LegalOwnersOfVotingRights.ShouldBeOfType<JArray>().ShouldBeEmpty();
            director.StockExchangeSoes.ShouldBeOfType<JArray>().ShouldBeEmpty();
            director.FullAddress2.ShouldBe("39, KOLA AMODU CRESCENT MAGODA GRA, LAGOS");
            var affiliateType = director.AffiliateTypeFk.ShouldNotBeNull();
            affiliateType.Id.ShouldBe(7516L);
            affiliateType.Name.ShouldBe("SHAREHOLDER");
            affiliateType.Description.ShouldBe("SHAREHOLDER");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task LookupShareholderDetailsAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LookupShareholderDetailsJson);

            var response = await client.Lookup.Cac.LookupShareholderDetailsAsync("1234567");

            // The shareholder route is the company route itself, with no trailing segment.
            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/company/1234567");

            response.Status.ShouldBe("successful");
            var shareholder = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            shareholder.Id.ShouldBe(6706910L);
            shareholder.Surname.ShouldBe("SAMUEL");
            shareholder.Firstname.ShouldBe("OLAMIDE");
            shareholder.OtherName.ShouldBe("NOMO");
            shareholder.BusinessEmail.ShouldBe("samuel@neem.com");
            shareholder.PhoneNumber.ShouldBe(string.Empty);
            shareholder.Age.ShouldBe(56);
            shareholder.NumSharesAlloted.ShouldBe(1L);
            shareholder.TypeOfShares.ShouldBe("ORDINARY");
            shareholder.DateOfBirth.ShouldBe("1995-05-05T23:00:00.000+00:00");
            shareholder.Status.ShouldBe("ACTIVE");
            shareholder.IdentityNumber.ShouldBe("A0345456618");
            shareholder.ProcessTypeFk.ShouldNotBeNull().BankCode.ShouldBe("25670");
            shareholder.CountryFk.ShouldNotBeNull().Name.ShouldBe("NIGERIA");
            shareholder.BusinessAddress.ShouldBe("25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA");
            shareholder.AffiliatesPscInformation.ShouldBe(67364910L);
            shareholder.AffiliateTypeFk.ShouldNotBeNull().Name.ShouldBe("SHAREHOLDER");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task LookupASecretaryAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LookupASecretaryJson);

            var response = await client.Lookup.Cac.LookupASecretaryAsync("1234567");

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/company/1234567/secretary");

            response.Status.ShouldBe("successful");
            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 2, 16, 7, 45, 34, 130, TimeSpan.Zero));
            var secretary = response.Data.ShouldNotBeNull().ShouldHaveSingleItem();
            secretary.Id.ShouldBe(19667380L);
            secretary.Surname.ShouldBe("SAMUEL");
            secretary.Email.ShouldBe("NOMO@devrel.co");
            secretary.PhoneNumber.ShouldBe("09042658500");
            secretary.Gender.ShouldBe("FEMALE");
            secretary.Age.ShouldBe(0);
            secretary.City.ShouldBe("LAGOS");
            secretary.CorporationName.ShouldBe("NOMO TECHNOLOGIES");
            secretary.RcNumber.ShouldBe("1343485");
            secretary.IsChairman.ShouldBe(false);
            secretary.NumSharesAlloted.ShouldBeNull();
            secretary.DateOfBirth.ShouldBeNull();
            secretary.DateOfTermination.ShouldBe("2021-04-21T23:00:00.000+00:00");
            secretary.DateOfAppointment.ShouldBe("2021-04-21T23:00:00.000+00:00");
            secretary.IdentityNumber.ShouldBe("C08923468");
            secretary.OtherDirectorshipDetails.ShouldBeNull();
            secretary.ProcessTypeFk.ShouldNotBeNull().ProductId.ShouldBe("5252348309");
            secretary.Nationality.ShouldBe("NIGERIA");
            secretary.Address.ShouldBe(" NUMBER 13, VICTORIA ESTATES, LEKKI ");
            secretary.AffiliatesResidentialAddress.ShouldNotBeNull().Value<long>().ShouldBe(345689L);
            secretary.AffiliatesPscInformation.ShouldBe(12347380L);
            var affiliateType = secretary.AffiliateTypeFk.ShouldNotBeNull();
            affiliateType.Id.ShouldBe(5678L);
            affiliateType.Name.ShouldBe("SECRETARY_COMPANY");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        // ------------------------------------------------------------------ Persons with Significant Control

        [Fact]
        public async Task LookupPersonsWithSignificantControlAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LookupPersonsWithSignificantControlJson);

            var response = await client.Lookup.Cac.LookupPersonsWithSignificantControlAsync("1234567");

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/company/1234567/psc");

            response.Status.ShouldBe("successful");
            var persons = response.Data.ShouldNotBeNull();
            persons.Count.ShouldBe(2);
            var first = persons[0];
            first.Id.ShouldBe(58392011L);
            first.Surname.ShouldBe("OLAMIDE");
            first.Firstname.ShouldBe("CHIBUZOR");
            first.OtherName.ShouldBe("CIROMA");
            first.Email.ShouldBe("chibuzor.olamide@example.com");
            first.PhoneNumber.ShouldBeNull();
            first.BusinessEmail.ShouldBe("samuel@neem.com");
            first.Gender.ShouldBe("MALE");
            first.City.ShouldBe("VICTORIA ISLAND");
            first.Occupation.ShouldBe("Investor");
            first.RcNumber.ShouldBeNull();
            first.State.ShouldBe("LAGOS");
            first.Lga.ShouldBe("Eti-Osa");
            first.FormType.ShouldBe("National ID");
            first.IdentityNumber.ShouldBe("NIN123456789");
            first.NumSharesAlloted.ShouldBe(250000L);
            first.TypeOfShares.ShouldBe("PREFERENCE");
            first.DateOfBirth.ShouldBe("1988-11-02T00:00:00.000+00:00");
            first.Status.ShouldBe("ACTIVE");
            first.DateOfAppointment.ShouldBe("2023-07-15T09:20:30.000+00:00");
            first.Nationality.ShouldBe("NIGERIA");
            first.Address.ShouldBe("24 Adeola Odeku Street, Victoria Island, Lagos");
            first.BusinessAddress.ShouldBe("25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA");
            first.Postcode.ShouldBe("101241");
            first.StreetNumber.ShouldBe("24");
            first.AffiliatesResidentialAddress.ShouldNotBeNull().Value<string>()
                .ShouldBe("24 Adeola Odeku Street, Victoria Island, Lagos");
            first.AffiliatesPscInformation.ShouldBe(91234L);
            first.AffiliateTypeFk.ShouldNotBeNull().Name.ShouldBe("PSC");
            first.AffiliateTypeFk.Description.ShouldBe("PERSONS WITH SIGNIFICANT CONTROL");
            first.CountryFk.ShouldNotBeNull().Code.ShouldBe("NGA");
            first.IsChairman.ShouldBe(false);

            var second = persons[1];
            second.Id.ShouldBe(72419003L);
            second.Surname.ShouldBe("PATEL");
            second.RcNumber.ShouldBe(string.Empty);
            second.Lga.ShouldBeNull();
            second.NumSharesAlloted.ShouldBe(750000L);
            second.CountryFk.ShouldNotBeNull().Id.ShouldBe(102L);
            second.CountryFk.Code.ShouldBe("IND");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        // ------------------------------------------------------------------ Company profile

        [Fact]
        public async Task LookupCompanyProfileAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LookupCompanyProfileJson);

            var response = await client.Lookup.Cac.LookupCompanyProfileAsync("3333333");

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/profile/3333333");

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("CAC lookup successful");
            var data = response.Data.ShouldNotBeNull();
            data.ApprovedName.ShouldBe("ELITE SYNERGY VENTURES");
            data.NatureOfBusinessName.ShouldBeJsonNull();
            data.RegistrationDate.ShouldBe("2021-10-26T07:13:37.772Z");
            data.RcNumber.ShouldBe("3333333");
            data.Id.ShouldBe(7648693L);
            data.Classification.ShouldBe("BUSINESS_NAME");
            data.ClassificationId.ShouldBe(1);
            data.Active.ShouldBe(true);
            data.RegistrationApproved.ShouldBeNull();
            data.BranchAddress.ShouldBe("17 WUSE 2, ABUJA");
            data.BusinessCommencementDate.ShouldBe("2018-03-08T00:00:00.000Z");
            data.Objectives.ShouldBe("To DEVELOP DATA SOLUTIONS");
            data.City.ShouldBeNull();
            data.Email.ShouldBe("samuel@neem.com");
            data.Address.ShouldBe("25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA");
            data.BusinessEmail.ShouldBe("samuel@neem.com");
            data.BusinessAddress.ShouldBe("25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA");
            data.TaxId.ShouldBe("0010001111001");

            var director = data.Directors.ShouldNotBeNull().ShouldHaveSingleItem();
            director.Id.ShouldBeNull();
            director.Surname.ShouldBe("ADEKUNLE");
            director.Firstname.ShouldBe("MUSA");
            director.OtherName.ShouldBe("EBUKA");
            director.Email.ShouldBe("samuel@neem.com");
            director.PhoneNumber.ShouldBe("01234567899");
            director.Gender.ShouldBe("MALE");
            director.RcNumber.ShouldBe("3333333");
            director.DateOfBirth.ShouldBe("1985-05-15T00:00:00.000Z");
            director.Status.ShouldBe("ACTIVE");
            director.DateOfAppointment.ShouldBe("2021-10-26T00:00:00.000Z");
            director.Nationality.ShouldBe("NIGERIA");
            director.Address.ShouldBe("25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA");
            director.AffiliatesResidentialAddress.ShouldBe("25, ADEMOLA AJAIYE CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA");
            director.AffiliateTypeFk.ShouldBe("DIRECTOR");
            director.CountryFk.ShouldBeJsonNull();
            director.IsChairman.ShouldBeNull();

            var shareholder = data.Shareholders.ShouldNotBeNull().ShouldHaveSingleItem();
            shareholder.Surname.ShouldBe("ADEKUNLE");
            shareholder.PhoneNumber.ShouldBe("01234567890");
            shareholder.DateOfAppointment.ShouldBeNull();
            shareholder.AffiliatesResidentialAddress.ShouldBe("25, ADEMOLA BUHARI CRESCENT, WUSE 2, ABUJA, FCT, NIGERIA");
            shareholder.AffiliateTypeFk.ShouldBe("SHAREHOLDER");
            LookupCacWatchlistAssert.ShouldMapEveryDocumentedField(response);
        }

        [Fact]
        public async Task LookupCompanyProfileAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(ProfileNotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Lookup.Cac.LookupCompanyProfileAsync("0000000"));

            ex.StatusCode.ShouldBe(HttpStatusCode.NotFound);
            ex.RawBody.ShouldBe(ProfileNotFoundJson);
        }

        // ------------------------------------------------------------------ Change of name / Previous address

        [Fact]
        public async Task LookupChangeOfNameAsync_sends_the_mapped_request_and_keeps_the_data_untyped()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"CAC lookup successful","data":[{"id":1,"former_name":"OLD"}]}""");

            var response = await client.Lookup.Cac.LookupChangeOfNameAsync("1234567");

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/company/1234567/change-of-name");
            response.Status.ShouldBe("successful");
            var data = response.Data.ShouldBeOfType<JArray>();
            data[0]["former_name"]!.Value<string>().ShouldBe("OLD");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task LookupPreviousAddressAsync_sends_the_mapped_request_and_keeps_the_data_untyped()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"CAC lookup successful","data":{"former_address":"1 OLD ROAD"}}""");

            var response = await client.Lookup.Cac.LookupPreviousAddressAsync("1234567");

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/company/1234567/previous-address");
            response.Status.ShouldBe("successful");
            response.Data.ShouldBeOfType<JObject>()["former_address"]!.Value<string>().ShouldBe("1 OLD ROAD");
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Theory]
        [InlineData(nameof(ILookupCacResource.LookupChangeOfNameAsync))]
        [InlineData(nameof(ILookupCacResource.LookupPreviousAddressAsync))]
        public void Change_of_name_and_previous_address_are_not_obsolete(string method)
        {
            foreach (var type in new[] { typeof(ILookupCacResource), typeof(LookupCacResource) })
            {
                var info = type.GetMethod(method).ShouldNotBeNull();
                Attribute.IsDefined(info, typeof(ObsoleteAttribute)).ShouldBeFalse();
            }
        }

        // ------------------------------------------------------------------ CAC Status Report (PDF)

        [Fact]
        public async Task CacStatusReportAsync_sends_the_documented_request()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.OK);

            await client.Lookup.Cac.CacStatusReportAsync("1234567");

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/company/1234567/status-report");
            http.SingleRequest.Header("Accept").ShouldBe("application/pdf, application/json");
        }

        [Fact]
        public async Task CacStatusReportAsync_lets_options_override_the_accept_header()
        {
            var (client, http) = MonoTestClient.Create();
            http.Enqueue(HttpStatusCode.OK);

            await client.Lookup.Cac.CacStatusReportAsync("1234567", new RequestOptions { Headers = { ["Accept"] = "application/pdf" } });

            http.SingleRequest.Header("Accept").ShouldBe("application/pdf");
        }

        [Fact]
        public async Task CacStatusReportAsync_returns_the_documented_pdf_untouched()
        {
            // Bytes that are not valid UTF-8, so any text decoding along the way would corrupt them.
            var pdf = System.Text.Encoding.ASCII.GetBytes("%PDF-1.7\n").Concat(new byte[] { 0x00, 0xFF, 0xFE, 0x80 }).ToArray();
            var (client, http) = MonoTestClient.Create();
            http.EnqueueBytes(pdf, "application/pdf", fileName: "status-report.pdf");

            MonoFileResponse report = await client.Lookup.Cac.CacStatusReportAsync("1234567");

            ShouldBeAPlainGet(http.SingleRequest, "/v3/lookup/cac/company/1234567/status-report");
            report.StatusCode.ShouldBe(HttpStatusCode.OK);
            report.ContentType.ShouldBe("application/pdf");
            report.FileName.ShouldBe("status-report.pdf");
            report.Content.ShouldBe(pdf);
            report.Headers["Content-Type"].ShouldBe("application/pdf");

            using var saved = new System.IO.MemoryStream();
            await report.WriteToAsync(saved);
            saved.ToArray().ShouldBe(pdf);
        }

        [Fact]
        public async Task CacStatusReportAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(StatusReportNotFoundJson, HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Lookup.Cac.CacStatusReportAsync("1"));

            ex.Status.ShouldBe("failed");
            ex.ApiMessage.ShouldBe(NotFoundMessage);
            ex.RawBody.ShouldBe(StatusReportNotFoundJson);
            ex.Json.ShouldNotBeNull();
        }

        // ------------------------------------------------------------------ Path arguments

        public static IEnumerable<object[]> CompanyOperations()
        {
            yield return Operation("change-of-name", (c, id) => c.Lookup.Cac.LookupChangeOfNameAsync(id));
            yield return Operation("directors", (c, id) => c.Lookup.Cac.LookupTheDirectorsAsync(id));
            yield return Operation("previous-address", (c, id) => c.Lookup.Cac.LookupPreviousAddressAsync(id));
            yield return Operation("psc", (c, id) => c.Lookup.Cac.LookupPersonsWithSignificantControlAsync(id));
            yield return Operation("secretary", (c, id) => c.Lookup.Cac.LookupASecretaryAsync(id));
            yield return Operation(null, (c, id) => c.Lookup.Cac.LookupShareholderDetailsAsync(id));
            yield return Operation("status-report", (c, id) => c.Lookup.Cac.CacStatusReportAsync(id));

            static object[] Operation(string? segment, Func<MonoClient, string, Task> call) => new object[] { segment!, call };
        }

        [Fact]
        public void Every_company_operation_has_a_distinct_route()
        {
            var segments = CompanyOperations().Select(operation => (string?)operation[0]).ToList();

            segments.Count.ShouldBe(7);
            segments.Distinct().Count().ShouldBe(7);
        }

        [Theory]
        [MemberData(nameof(CompanyOperations))]
        public async Task Company_operations_escape_the_company_id(string? segment, Func<MonoClient, string, Task> call)
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");

            await call(client, "a/b c");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v3/lookup/cac/company/a%2Fb%20c" + (segment == null ? string.Empty : "/" + segment));
        }

        [Theory]
        [MemberData(nameof(CompanyOperations))]
        public async Task Company_operations_reject_a_missing_company_id(string? segment, Func<MonoClient, string, Task> call)
        {
            _ = segment;
            foreach (var id in new[] { null, "", " ", ".." })
            {
                var (client, http) = MonoTestClient.Create();

                var ex = await Should.ThrowAsync<ArgumentException>(() => call(client, id!));

                ex.ParamName.ShouldBe("id");
                http.Requests.ShouldBeEmpty();
            }
        }

        [Fact]
        public async Task LookupCompanyProfileAsync_escapes_the_rc_number()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(LookupCompanyProfileJson);

            await client.Lookup.Cac.LookupCompanyProfileAsync("RC 12/34");

            http.SingleRequest.PathAndQuery.ShouldBe("/v3/lookup/cac/profile/RC%2012%2F34");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task LookupCompanyProfileAsync_rejects_a_missing_rc_number(string? rcnumber)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Lookup.Cac.LookupCompanyProfileAsync(rcnumber!));

            ex.ParamName.ShouldBe("rcnumber");
            http.Requests.ShouldBeEmpty();
        }
    }
}
