using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Shouldly;
using Withmono.Sdk.Lookup;
using Withmono.Sdk.Models.Lookup;
using Withmono.Sdk.Tests.Infrastructure;
using Xunit;

namespace Withmono.Sdk.Tests.Lookup
{
    // One case per golden request of the Python SDK's Lookup tests. The body is compared as the exact compact
    // string the SDK sends (not structurally), so a duplicate key or an extra field fails the case.
    public class LookupGoldenRequestTests
    {
        private const string SessionId = "sess-1";
        private const string PdfAccept = "application/pdf, application/json";

        private const string IndividualJson =
            """{"type":"individual","name":"Amina Kolade","date_of_birth":"1941-08-17","gender":"female","bvn":"22300000000","country":"ng"}""";

        private const string EntityJson = """{"type":"entity","name":"Rosneft","address":"russia","country":"ru"}""";

        private static readonly Dictionary<string, Golden> Cases = BuildCases().ToDictionary(c => c.Name);

        public static TheoryData<string> CaseNames()
        {
            var data = new TheoryData<string>();
            foreach (var name in Cases.Keys)
            {
                data.Add(name);
            }

            return data;
        }

        [Theory]
        [MemberData(nameof(CaseNames))]
        public async Task Sends_the_golden_request(string name)
        {
            var golden = Cases[name];
            var (client, http) = MonoTestClient.Create();
            if (golden.IsFile)
            {
                http.EnqueueBytes(new byte[] { 0x25, 0x50, 0x44, 0x46 });
            }
            else
            {
                http.EnqueueJson("""{"status":"successful","message":"ok","data":null}""");
            }

            await golden.Send(client);

            var request = http.SingleRequest;
            request.Method.ShouldBe(golden.Method);
            request.PathAndQuery.ShouldBe(golden.PathAndQuery);
            request.Body.ShouldBe(golden.Body);
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            foreach (var header in golden.Headers)
            {
                request.Header(header.Key).ShouldBe(header.Value, $"header {header.Key}");
            }
        }

        [Fact]
        public void Every_lookup_operation_has_a_golden_case()
        {
            var operations = new[] { typeof(ILookupResource), typeof(ILookupBvnResource), typeof(ILookupCacResource), typeof(ILookupPhoneResource), typeof(ILookupWatchlistResource) }
                .SelectMany(t => t.GetMethods())
                .Where(m => !m.IsSpecialName)
                .Select(m => m.Name)
                .Distinct()
                .ToList();

            operations.Count.ShouldBe(33);
            foreach (var operation in operations)
            {
                Cases.Keys.ShouldContain(k => k.StartsWith(operation + ":", StringComparison.Ordinal), operation);
            }
        }

        private static IEnumerable<Golden> BuildCases()
        {
            var noSession = new Dictionary<string, string?> { ["x-session-id"] = null };
            var session = new Dictionary<string, string?> { ["x-session-id"] = SessionId };
            var json = new Dictionary<string, string?> { ["Accept"] = "application/json" };
            var pdf = new Dictionary<string, string?> { ["Accept"] = PdfAccept };

            // ---------------------------------------------------------------- Lookup
            yield return Post(
                "AccountNumberLookupAsync:default",
                c => c.Lookup.AccountNumberLookupAsync(new AccountNumberLookupRequest { NipCode = "000015", AccountNumber = "0123456789" }),
                "/v3/lookup/account-number",
                """{"nip_code":"000015","account_number":"0123456789"}""",
                noSession);
            yield return Post(
                "HouseAddressVerificationAsync:default",
                c => c.Lookup.HouseAddressVerificationAsync(new HouseAddressVerificationRequest { MeterNumber = "123", Address = "1 Road", DiscoCode = "IKEJA" }),
                "/v3/lookup/address",
                """{"meter_number":"123","address":"1 Road","disco_code":"IKEJA"}""");
            yield return Get("BanksListingNipAsync:default", c => c.Lookup.BanksListingNipAsync(), "/v3/lookup/banks");
            yield return Post(
                "CreditHistoryAsync:xds",
                c => c.Lookup.CreditHistoryAsync("xds", new CreditHistoryRequest { Bvn = "22400000012" }),
                "/v3/lookup/credit-history/xds",
                """{"bvn":"22400000012"}""");
            yield return Post(
                "CreditHistoryAsync:escaped provider",
                c => c.Lookup.CreditHistoryAsync("a/b c", new CreditHistoryRequest { Bvn = "22400000012" }),
                "/v3/lookup/credit-history/a%2Fb%20c",
                """{"bvn":"22400000012"}""");
            yield return Post(
                "DriversLicenseLookupAsync:default",
                c => c.Lookup.DriversLicenseLookupAsync(new DriversLicenseLookupRequest
                {
                    LicenseNumber = "AAD23208212298",
                    DateOfBirth = "2020-06-01",
                    FirstName = "Samuel",
                    LastName = "Olamide",
                }),
                "/v3/lookup/driver_license",
                """{"license_number":"AAD23208212298","date_of_birth":"2020-06-01","first_name":"Samuel","last_name":"Olamide"}""");
            yield return Post(
                "InternationalPassportLookupAsync:default",
                c => c.Lookup.InternationalPassportLookupAsync(new InternationalPassportLookupRequest
                {
                    PassportNumber = "B50500882",
                    LastName = "Hassan",
                    DateOfBirth = "1996-05-06",
                }),
                "/v3/lookup/passport",
                """{"passport_number":"B50500882","last_name":"Hassan","date_of_birth":"1996-05-06"}""");
            yield return Post(
                "MashupLookupAsync:default",
                c => c.Lookup.MashupLookupAsync(new MashupLookupRequest { Nin = "12345678901", Bvn = "10987654321", DateOfBirth = "1960-10-01" }),
                "/v3/lookup/mashup",
                """{"nin":"12345678901","bvn":"10987654321","date_of_birth":"1960-10-01"}""");
            yield return Get("PollNinJobAsync:default", c => c.Lookup.PollNinJobAsync("5"), "/v3/lookup/nin/5/job");
            yield return Get("PollNinJobAsync:escaped id", c => c.Lookup.PollNinJobAsync("a/b"), "/v3/lookup/nin/a%2Fb/job");
            yield return Post(
                "NinLookupAsync:pdf output",
                c => c.Lookup.NinLookupAsync(new NinLookupRequest { Nin = "09876543212", DateOfBirth = "1990-01-01" }, new NinLookupQuery { Output = "pdf" }),
                "/v3/lookup/nin?output=pdf",
                """{"nin":"09876543212","date_of_birth":"1990-01-01"}""");
            yield return Post(
                "NinLookupAsync:no query",
                c => c.Lookup.NinLookupAsync(new NinLookupRequest { Nin = "09876543212" }),
                "/v3/lookup/nin",
                """{"nin":"09876543212"}""");
            yield return Post(
                "TinLookupAsync:default",
                c => c.Lookup.TinLookupAsync(new TinLookupRequest { Number = "12345075-0001", Channel = "TIN" }),
                "/v3/lookup/tin",
                """{"number":"12345075-0001","channel":"TIN"}""");

            // ---------------------------------------------------------------- Lookup.Bvn
            yield return Post(
                "FetchBvnDetailsAsync:default",
                c => c.Lookup.Bvn.FetchBvnDetailsAsync(SessionId, new FetchBvnDetailsRequest { Otp = "123456" }),
                "/v3/lookup/bvn/details",
                """{"otp":"123456"}""",
                session);
            yield return Post(
                "FetchBvnAsync:typed bvn overrides the extra bvn",
                c => c.Lookup.Bvn.FetchBvnAsync(new FetchBvnRequest
                {
                    Bvn = "12345678901",
                    AdditionalProperties = { ["bvn"] = "old", ["extra"] = 1 },
                }),
                "/v3/lookup/bvn",
                """{"bvn":"12345678901","extra":1}""",
                noSession);
            yield return Post(
                "FetchBvnAsync:bvn only",
                c => c.Lookup.Bvn.FetchBvnAsync(new FetchBvnRequest { Bvn = "1" }),
                "/v3/lookup/bvn",
                """{"bvn":"1"}""",
                noSession);
            yield return Post(
                "FetchBvnAsync:extra null kept",
                c => c.Lookup.Bvn.FetchBvnAsync(new FetchBvnRequest { AdditionalProperties = { ["anything"] = JValue.CreateNull() } }),
                "/v3/lookup/bvn",
                """{"anything":null}""",
                noSession);
            yield return Post(
                "FetchBvnAsync:empty sends no body",
                c => c.Lookup.Bvn.FetchBvnAsync(new FetchBvnRequest()),
                "/v3/lookup/bvn",
                null,
                noSession);
            yield return Post(
                "InitiateBvnLookupAsync:with scope",
                c => c.Lookup.Bvn.InitiateBvnLookupAsync(new InitiateBvnLookupRequest { Bvn = "12345678901", Scope = "bank_accounts" }),
                "/v3/lookup/bvn/initiate",
                """{"bvn":"12345678901","scope":"bank_accounts"}""",
                noSession);
            yield return Post(
                "InitiateBvnLookupAsync:without scope",
                c => c.Lookup.Bvn.InitiateBvnLookupAsync(new InitiateBvnLookupRequest { Bvn = "12345678901" }),
                "/v3/lookup/bvn/initiate",
                """{"bvn":"12345678901"}""",
                noSession);
            foreach (var method in new[] { "phone", "phone_1", "alternate_phone" })
            {
                yield return Post(
                    $"VerifyBvnOtpAsync:{method} with typed phone_number",
                    c => c.Lookup.Bvn.VerifyBvnOtpAsync(SessionId, new VerifyBvnOtpRequest { Method = method, PhoneNumber = "0801" }),
                    "/v3/lookup/bvn/verify",
                    $$"""{"method":"{{method}}","phone_number":"0801"}""",
                    session);
                yield return Post(
                    $"VerifyBvnOtpAsync:{method} with extra phone_number",
                    c => c.Lookup.Bvn.VerifyBvnOtpAsync(SessionId, new VerifyBvnOtpRequest
                    {
                        Method = method,
                        AdditionalProperties = { ["phone_number"] = "0801" },
                    }),
                    "/v3/lookup/bvn/verify",
                    $$"""{"method":"{{method}}","phone_number":"0801"}""",
                    session);
            }

            foreach (var method in new[] { "email", "Phone", "phone_2", "whatsapp" })
            {
                yield return Post(
                    $"VerifyBvnOtpAsync:{method} unchecked",
                    c => c.Lookup.Bvn.VerifyBvnOtpAsync(SessionId, new VerifyBvnOtpRequest { Method = method }),
                    "/v3/lookup/bvn/verify",
                    $$"""{"method":"{{method}}"}""",
                    session);
            }

            yield return Post(
                "VerifyBvnOtpAsync:email keeps phone_number",
                c => c.Lookup.Bvn.VerifyBvnOtpAsync(SessionId, new VerifyBvnOtpRequest { Method = "email", PhoneNumber = "0801" }),
                "/v3/lookup/bvn/verify",
                """{"method":"email","phone_number":"0801"}""",
                session);

            // ---------------------------------------------------------------- Lookup.Cac
            yield return Get(
                "LookupABusinessAsync:exact true",
                c => c.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Search = "mono", Exact = true }),
                "/v3/lookup/cac?search=mono&exact=true");
            yield return Get(
                "LookupABusinessAsync:search only",
                c => c.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Search = "mono" }),
                "/v3/lookup/cac?search=mono");
            yield return Get(
                "LookupABusinessAsync:exact false",
                c => c.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Search = "mono", Exact = false }),
                "/v3/lookup/cac?search=mono&exact=false");

            var companyOperations = new (string Name, string Suffix, Func<MonoClient, string, Task> Send)[]
            {
                ("LookupChangeOfNameAsync", "/change-of-name", (c, id) => c.Lookup.Cac.LookupChangeOfNameAsync(id)),
                ("LookupTheDirectorsAsync", "/directors", (c, id) => c.Lookup.Cac.LookupTheDirectorsAsync(id)),
                ("LookupPreviousAddressAsync", "/previous-address", (c, id) => c.Lookup.Cac.LookupPreviousAddressAsync(id)),
                ("LookupPersonsWithSignificantControlAsync", "/psc", (c, id) => c.Lookup.Cac.LookupPersonsWithSignificantControlAsync(id)),
                ("LookupASecretaryAsync", "/secretary", (c, id) => c.Lookup.Cac.LookupASecretaryAsync(id)),
                ("LookupShareholderDetailsAsync", string.Empty, (c, id) => c.Lookup.Cac.LookupShareholderDetailsAsync(id)),
            };
            foreach (var operation in companyOperations)
            {
                var send = operation.Send;
                yield return Get(
                    $"{operation.Name}:default",
                    c => send(c, "1234567"),
                    $"/v3/lookup/cac/company/1234567{operation.Suffix}",
                    json);
                yield return Get(
                    $"{operation.Name}:escaped id",
                    c => send(c, "a/b c"),
                    $"/v3/lookup/cac/company/a%2Fb%20c{operation.Suffix}",
                    json);
            }

            yield return Get(
                "LookupCompanyProfileAsync:default",
                c => c.Lookup.Cac.LookupCompanyProfileAsync("3333333"),
                "/v3/lookup/cac/profile/3333333");
            yield return Get(
                "LookupCompanyProfileAsync:escaped rc number",
                c => c.Lookup.Cac.LookupCompanyProfileAsync("RC/12 3"),
                "/v3/lookup/cac/profile/RC%2F12%203");
            yield return File(
                "CacStatusReportAsync:default",
                c => c.Lookup.Cac.CacStatusReportAsync("1234567"),
                "/v3/lookup/cac/company/1234567/status-report",
                pdf);
            yield return File(
                "CacStatusReportAsync:escaped id",
                c => c.Lookup.Cac.CacStatusReportAsync("a/b c"),
                "/v3/lookup/cac/company/a%2Fb%20c/status-report",
                pdf);
            yield return File(
                "CacStatusReportAsync:options override accept",
                c => c.Lookup.Cac.CacStatusReportAsync("1234567", new RequestOptions { Headers = { ["Accept"] = "application/pdf" } }),
                "/v3/lookup/cac/company/1234567/status-report",
                new Dictionary<string, string?> { ["Accept"] = "application/pdf" });

            // ---------------------------------------------------------------- Lookup.Phone
            yield return Post(
                "InitiatePhoneNumberNinLookupAsync:default",
                c => c.Lookup.Phone.InitiatePhoneNumberNinLookupAsync(new InitiatePhoneNumberNinLookupRequest { PhoneNumber = "+2347012300000" }),
                "/v3/lookup/phone/initiate",
                """{"phone_number":"+2347012300000"}""",
                noSession);
            yield return Post(
                "PhoneNumberNinLookupAsync:default",
                c => c.Lookup.Phone.PhoneNumberNinLookupAsync(new PhoneNumberNinLookupRequest { PhoneNumber = "07012300000" }),
                "/v3/lookup/phone",
                """{"phone_number":"07012300000"}""",
                noSession);
            yield return Post(
                "VerifyPhoneNumberNinOtpAsync:default",
                c => c.Lookup.Phone.VerifyPhoneNumberNinOtpAsync(new VerifyPhoneNumberNinOtpRequest { Reference = "ref-1", Otp = "449127" }),
                "/v3/lookup/phone/verify",
                """{"reference":"ref-1","otp":"449127"}""",
                noSession);

            // ---------------------------------------------------------------- Lookup.Watchlist
            yield return Post(
                "BatchScreeningAsync:default",
                c => c.Lookup.Watchlist.BatchScreeningAsync(new BatchScreeningRequest
                {
                    Entries = new List<BatchScreeningEntry>
                    {
                        new() { Type = "individual", Name = "Amina Kolade", DateOfBirth = "1941-08-17", Gender = "female", Bvn = "22300000000", Country = "ng" },
                        new() { Type = "entity", Name = "Rosneft", Address = "russia", Country = "ru" },
                    },
                }),
                "/v3/lookup/watchlist/batch",
                "{\"entries\":[" + IndividualJson + "," + EntityJson + "]}");

            foreach (var (id, path) in new[] { ("aml_scr_1", "aml_scr_1"), ("a/b c", "a%2Fb%20c") })
            {
                var label = id == "aml_scr_1" ? "default" : "escaped id";
                yield return Get(
                    $"GetAuditLogAsync:{label}",
                    c => c.Lookup.Watchlist.GetAuditLogAsync(id),
                    $"/v3/lookup/watchlist/{path}/audit-log",
                    json);
                yield return File(
                    $"GetScreeningReportAsync:{label}",
                    c => c.Lookup.Watchlist.GetScreeningReportAsync(id),
                    $"/v3/lookup/watchlist/{path}/report",
                    pdf);
                yield return Get(
                    $"GetScreeningResultAsync:{label}",
                    c => c.Lookup.Watchlist.GetScreeningResultAsync(id),
                    $"/v3/lookup/watchlist/{path}",
                    json);
                yield return new Golden(
                    $"StopMonitoringAsync:{label}",
                    c => c.Lookup.Watchlist.StopMonitoringAsync(id),
                    HttpMethod.Delete,
                    $"/v3/lookup/watchlist/monitor/{path}",
                    null,
                    IsFile: false,
                    new Dictionary<string, string?>());
            }

            yield return File(
                "GetScreeningReportAsync:options override accept",
                c => c.Lookup.Watchlist.GetScreeningReportAsync("aml_scr_1", new RequestOptions { Headers = { ["Accept"] = "application/pdf" } }),
                "/v3/lookup/watchlist/aml_scr_1/report",
                new Dictionary<string, string?> { ["Accept"] = "application/pdf" });

            yield return Post(
                "StartMonitoringAsync:individual",
                c => c.Lookup.Watchlist.StartMonitoringAsync(new StartMonitoringRequest
                {
                    Type = "individual", Name = "Amina Kolade", DateOfBirth = "1941-08-17", Gender = "female", Bvn = "22300000000", Country = "ng",
                }),
                "/v3/lookup/watchlist/monitor",
                IndividualJson);
            yield return Post(
                "StartMonitoringAsync:entity",
                c => c.Lookup.Watchlist.StartMonitoringAsync(new StartMonitoringRequest { Type = "entity", Name = "Rosneft", Address = "russia", Country = "ru" }),
                "/v3/lookup/watchlist/monitor",
                EntityJson);
            yield return Post(
                "SubmitScreeningAsync:individual",
                c => c.Lookup.Watchlist.SubmitScreeningAsync(new SubmitScreeningRequest
                {
                    Type = "individual", Name = "Amina Kolade", DateOfBirth = "1941-08-17", Gender = "female", Bvn = "22300000000", Country = "ng",
                }),
                "/v3/lookup/watchlist",
                IndividualJson);
            yield return Post(
                "SubmitScreeningAsync:entity",
                c => c.Lookup.Watchlist.SubmitScreeningAsync(new SubmitScreeningRequest { Type = "entity", Name = "Rosneft", Address = "russia", Country = "ru" }),
                "/v3/lookup/watchlist",
                EntityJson);
            yield return Post(
                "SubmitScreeningAsync:unknown type sent as given",
                c => c.Lookup.Watchlist.SubmitScreeningAsync(new SubmitScreeningRequest { Type = "Individual", Name = "Amina Kolade", Country = "ng" }),
                "/v3/lookup/watchlist",
                """{"type":"Individual","name":"Amina Kolade","country":"ng"}""");
        }

        private static Golden Post(
            string name, Func<MonoClient, Task> send, string pathAndQuery, string? body, Dictionary<string, string?>? headers = null) =>
            new(name, send, HttpMethod.Post, pathAndQuery, body, IsFile: false, headers ?? new Dictionary<string, string?>());

        private static Golden Get(
            string name, Func<MonoClient, Task> send, string pathAndQuery, Dictionary<string, string?>? headers = null) =>
            new(name, send, HttpMethod.Get, pathAndQuery, null, IsFile: false, headers ?? new Dictionary<string, string?>());

        private static Golden File(
            string name, Func<MonoClient, Task> send, string pathAndQuery, Dictionary<string, string?> headers) =>
            new(name, send, HttpMethod.Get, pathAndQuery, null, IsFile: true, headers);

        private sealed record Golden(
            string Name,
            Func<MonoClient, Task> Send,
            HttpMethod Method,
            string PathAndQuery,
            string? Body,
            bool IsFile,
            Dictionary<string, string?> Headers);
    }
}
