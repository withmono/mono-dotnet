// Withmono.Sdk sample: a few representative calls against the Mono API.
//
//   MONO_SECRET_KEY=test_sk_... dotnet run --project samples/SampleApp
//
// Environment variables:
//   MONO_SECRET_KEY      required. Your Mono secret key (a test_sk_ key is enough). It is never printed.
//   MONO_ACCOUNT_ID      optional. A linked Connect account id; enables the balance example.
//   MONO_WEBHOOK_SECRET  optional. Your webhook secret; a placeholder is used for the local example otherwise.

using Withmono.Sdk;
using Withmono.Sdk.Models.Customers;

var secretKey = Environment.GetEnvironmentVariable("MONO_SECRET_KEY");
if (string.IsNullOrWhiteSpace(secretKey))
{
    Console.Error.WriteLine("MONO_SECRET_KEY is not set. Set it to your Mono secret key to run this sample, for example:");
    Console.Error.WriteLine("  MONO_SECRET_KEY=test_sk_... dotnet run --project samples/SampleApp");
    return 2;
}

var accountId = Environment.GetEnvironmentVariable("MONO_ACCOUNT_ID");
var webhookSecret = Environment.GetEnvironmentVariable("MONO_WEBHOOK_SECRET");

// One client for the whole application; it is thread-safe. Never log or print the secret key.
using var client = new MonoClient(new MonoClientOptions(secretKey) { Timeout = TimeSpan.FromSeconds(30) });

var failures = 0;
await RunAsync("Customers: list, following pagination", () => ListCustomersAsync(client));
await RunAsync("Connect: account balance with a real-time sync", () => AccountBalanceAsync(client, accountId));
await RunAsync("Lookup: banks that support account-number lookup", () => ListLookupBanksAsync(client));
await RunAsync("Errors: retrieving a customer that does not exist", () => RetrieveMissingCustomerAsync(client));
VerifyWebhook(webhookSecret);
return failures == 0 ? 0 : 1;

// Lists customers page by page. Pagination comes back on the response; the page number goes in the query.
static async Task ListCustomersAsync(IMonoClient client)
{
    const int maxPages = 3;
    for (var page = 1; page <= maxPages; page++)
    {
        var response = await client.Customers.ListAllCustomersAsync(new ListAllCustomersQuery { Page = page });
        var customers = response.Data ?? Array.Empty<ListAllCustomersItem>();
        Console.WriteLine($"  page {page} of {response.Pagination?.Pages?.ToString() ?? "?"}: " +
                          $"{customers.Count} customer(s), {response.Pagination?.Total?.ToString() ?? "?"} in total");
        foreach (var customer in customers.Take(5))
        {
            Console.WriteLine($"    {customer.Id}  {customer.Type}  {customer.Name ?? customer.BusinessName}");
        }

        // "next" is null on the last page.
        if (customers.Count == 0 || response.Pagination?.Next == null)
        {
            break;
        }
    }
}

// RequestOptions.Realtime sends "x-realtime: true"; the outcome is reported in response headers.
static async Task AccountBalanceAsync(IMonoClient client, string? accountId)
{
    if (string.IsNullOrWhiteSpace(accountId))
    {
        Console.WriteLine("  skipped: set MONO_ACCOUNT_ID to a linked account id to run this example.");
        return;
    }

    var response = await client.Connect.Accounts.AccountBalanceAsync(accountId, new RequestOptions { Realtime = true });
    var balance = response.Data;

    // Amounts are returned in the unit Mono uses (minor units, e.g. kobo); the SDK never converts them.
    Console.WriteLine($"  {balance?.Name} ({balance?.AccountNumber}): {balance?.Balance} {balance?.Currency}");
    Console.WriteLine($"  real-time sync: new data = {response.HasNewData?.ToString() ?? "n/a"}, " +
                      $"job = {response.JobId ?? "n/a"}, job status = {response.JobStatus ?? "n/a"}");
}

// A call with no arguments. The typed data (banks) is on response.Data; status, HTTP code and body are on the response.
static async Task ListLookupBanksAsync(IMonoClient client)
{
    var response = await client.Lookup.BanksListingNipAsync();
    var banks = response.Data?.Banks;
    Console.WriteLine($"  {banks?.Count ?? 0} bank(s)");
    foreach (var bank in (banks ?? []).Take(5))
    {
        Console.WriteLine($"    {bank.Name}  bank code {bank.BankCode}  NIP code {bank.NipCode}");
    }

    // Anything the typed model does not cover is still available on the response.
    Console.WriteLine($"  status: {response.Status}, HTTP {(int)response.StatusCode}, raw body: {response.RawBody.Length} characters");
}

// Shows what a typed API error carries. Catch the specific exception types you want to handle differently.
static async Task RetrieveMissingCustomerAsync(IMonoClient client)
{
    try
    {
        await client.Customers.RetrieveACustomerAsync("000000000000000000000000");
        Console.WriteLine("  unexpectedly found a customer with that id.");
    }
    catch (MonoNotFoundException ex)
    {
        Console.WriteLine($"  MonoNotFoundException as expected: HTTP {(int)ex.StatusCode}, message: {ex.ApiMessage}");
    }
    catch (MonoValidationException ex)
    {
        Console.WriteLine($"  MonoValidationException: HTTP {(int)ex.StatusCode}, message: {ex.ApiMessage}");
    }
}

// Runs one example and reports SDK failures, most specific first. The SDK never retries by itself.
async Task RunAsync(string title, Func<Task> example)
{
    Console.WriteLine();
    Console.WriteLine(title);
    try
    {
        await example();
    }
    catch (MonoAuthenticationException ex)
    {
        failures++;
        Console.WriteLine($"  Mono rejected the secret key (HTTP {(int)ex.StatusCode}): {ex.ApiMessage}");
    }
    catch (MonoRateLimitException ex)
    {
        failures++;
        Console.WriteLine($"  rate limited; retry after {ex.RetryAfter?.TotalSeconds.ToString() ?? "an unspecified number of"} seconds.");
    }
    catch (MonoApiException ex)
    {
        // Every other non-2xx response: the status, Mono's message and the raw body are all available.
        failures++;
        Console.WriteLine($"  {ex.GetType().Name}: HTTP {(int)ex.StatusCode}, message: {ex.ApiMessage}");
    }
    catch (MonoTimeoutException ex)
    {
        // The outcome is unknown. For a call that moves money, look it up by reference before repeating it.
        failures++;
        Console.WriteLine($"  timed out after {ex.Timeout.TotalSeconds} seconds.");
    }
    catch (MonoException ex)
    {
        // Network failures and unreadable responses.
        failures++;
        Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}");
    }
}

// Webhooks need no API call: Mono sends your webhook secret in the "mono-webhook-secret" header and
// MonoWebhook compares it in constant time before parsing the payload. This runs on a local sample payload.
void VerifyWebhook(string? configuredSecret)
{
    Console.WriteLine();
    Console.WriteLine("Webhooks: verifying a local sample payload");

    var expectedSecret = string.IsNullOrEmpty(configuredSecret) ? "sample-webhook-secret" : configuredSecret;
    const string payload =
        """
        {
          "event": "mono.events.account_updated",
          "data": {
            "account": { "_id": "5f171a530295e231abca1153", "name": "SAMUEL OLAMIDE", "currency": "NGN", "balance": 22644 },
            "meta": { "data_status": "AVAILABLE", "auth_method": "internet_banking" }
          }
        }
        """;

    // In a real endpoint these come from the request body and the request header (MonoWebhook.SecretHeaderName).
    var receivedSecret = expectedSecret;
    var webhook = MonoWebhook.ConstructEvent(payload, receivedSecret, expectedSecret);
    var update = webhook.GetData<AccountUpdated>();
    Console.WriteLine($"  verified {webhook.Event}: account {update?.Account?.Id}, data status {update?.Meta?.DataStatus}");

    try
    {
        MonoWebhook.ConstructEvent(payload, "not-the-secret", expectedSecret);
        failures++;
        Console.WriteLine("  a wrong secret was accepted; this should never happen.");
    }
    catch (MonoWebhookVerificationException)
    {
        Console.WriteLine("  a delivery with the wrong secret was rejected (answer it with HTTP 401).");
    }
}

// Your own types for the webhook events you handle; MonoWebhookEvent.GetData<T>() fills them.
internal sealed record AccountUpdated(
    [property: Newtonsoft.Json.JsonProperty("account")] AccountUpdatedAccount? Account,
    [property: Newtonsoft.Json.JsonProperty("meta")] AccountUpdatedMeta? Meta);

internal sealed record AccountUpdatedAccount(
    [property: Newtonsoft.Json.JsonProperty("_id")] string? Id,
    [property: Newtonsoft.Json.JsonProperty("name")] string? Name);

internal sealed record AccountUpdatedMeta(
    [property: Newtonsoft.Json.JsonProperty("data_status")] string? DataStatus);
