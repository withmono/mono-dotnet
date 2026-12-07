using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Withmono.Sdk.Tests.Infrastructure;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests.Connect
{
    public class ConnectAccountsResourceTests
    {
        // Example response from https://docs.mono.co/api/bank-data/accounts/account-balance
        private const string AccountBalanceJson = """
            {
                "status": "successful",
                "message": "Request was successfully completed",
                "timestamp": "2024-05-22T06:44:42.884Z",
                "data": {
                    "id": "61e54d400000007510073257",
                    "name": "SAMUEL OLAMIDE NOMO",
                    "account_number": "01000005899",
                    "balance": 35232,
                    "currency": "NGN"
                }
            }
            """;

        [Fact]
        public async Task AccountBalanceAsync_sends_the_documented_request_and_maps_the_response()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AccountBalanceJson);

            var response = await client.Connect.Accounts.AccountBalanceAsync("61e54d400000007510073257");

            var request = http.SingleRequest;
            request.Method.ShouldBe(HttpMethod.Get);
            request.PathAndQuery.ShouldBe("/v2/accounts/61e54d400000007510073257/balance");
            request.Header("mono-sec-key").ShouldBe(MonoTestClient.SecretKey);
            request.Header("x-realtime").ShouldBeNull();
            request.Body.ShouldBeNull();

            response.Status.ShouldBe("successful");
            response.Message.ShouldBe("Request was successfully completed");
            response.Timestamp.ShouldBe(new DateTimeOffset(2024, 5, 22, 6, 44, 42, 884, TimeSpan.Zero));
            var data = response.Data.ShouldNotBeNull();
            data.Id.ShouldBe("61e54d400000007510073257");
            data.Name.ShouldBe("SAMUEL OLAMIDE NOMO");
            data.AccountNumber.ShouldBe("01000005899");
            data.Balance.ShouldBe(35232m);
            data.Currency.ShouldBe("NGN");
            data.AdditionalProperties.ShouldBeEmpty();
            response.RawBody.ShouldBe(AccountBalanceJson);
            response.DeserializationWarnings.ShouldBeEmpty();
        }

        [Fact]
        public async Task AccountBalanceAsync_supports_realtime()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(
                AccountBalanceJson,
                HttpStatusCode.OK,
                ("x-has-new-data", "true"), ("x-job-id", "job_1"), ("x-job-status", "processing"));

            var response = await client.Connect.Accounts.AccountBalanceAsync("acc_1", new RequestOptions { Realtime = true });

            http.SingleRequest.Header("x-realtime").ShouldBe("true");
            response.HasNewData.ShouldBe(true);
            response.JobId.ShouldBe("job_1");
            response.JobStatus.ShouldBe("processing");
        }

        [Fact]
        public async Task AccountBalanceAsync_escapes_the_account_id()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson(AccountBalanceJson);

            await client.Connect.Accounts.AccountBalanceAsync("a/b c");

            http.SingleRequest.PathAndQuery.ShouldBe("/v2/accounts/a%2Fb%20c/balance");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task AccountBalanceAsync_rejects_a_missing_account_id(string? id)
        {
            var (client, http) = MonoTestClient.Create();

            var ex = await Should.ThrowAsync<ArgumentException>(() => client.Connect.Accounts.AccountBalanceAsync(id!));

            ex.ParamName.ShouldBe("id");
            http.Requests.ShouldBeEmpty();
        }

        [Fact]
        public async Task AccountBalanceAsync_surfaces_the_documented_404()
        {
            var (client, http) = MonoTestClient.Create();
            http.EnqueueJson("""{"status":"failed","message":"This account does not exist.","data":null}""", HttpStatusCode.NotFound);

            var ex = await Should.ThrowAsync<MonoNotFoundException>(() => client.Connect.Accounts.AccountBalanceAsync("missing"));

            ex.ApiMessage.ShouldBe("This account does not exist.");
            ex.Status.ShouldBe("failed");
        }
    }
}
