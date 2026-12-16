# Withmono.Sdk

A .NET SDK for the [Mono](https://mono.co) open-banking API. It is for .NET developers who want to call Mono from server-side code without hand-writing HTTP requests.

It covers Customers, Connect (financial data), Payments, Direct Debit, Disburse, Money Operations, Lookup, Prove, Telco, WhatsApp Payments and Misc. You get:

- Typed responses that also keep the raw JSON.
- Typed exceptions.
- Webhook verification.

API reference: <https://docs.mono.co/api>

## Contents

- [Quick start](#quick-start)
- [Installation](#installation)
- [Creating a client](#creating-a-client)
- [Examples by resource](#examples-by-resource)
- [Responses](#responses)
- [Per-request options](#per-request-options)
- [Error handling](#error-handling)
- [No automatic retries](#no-automatic-retries)
- [Webhooks](#webhooks)
- [Amounts](#amounts)
- [Coverage](#coverage)
- [Build and test](#build-and-test)

## Quick start

1. Install the package:

   ```sh
   dotnet add package Withmono.Sdk
   ```

2. Create a client with your secret key from the [Mono dashboard](https://app.withmono.com/apps), then make a call:

   ```csharp
   using Withmono.Sdk;
   using Withmono.Sdk.Models.Customers;

   using var client = new MonoClient("test_sk_xxxxxxxxxx");

   var customers = await client.Customers.ListAllCustomersAsync(new ListAllCustomersQuery { Page = 1 });
   ```

More examples for each resource are in [Examples by resource](#examples-by-resource).

## Installation

```sh
dotnet add package Withmono.Sdk
```

- Supported targets: `netstandard2.0` and `net8.0`.
- The only dependency is Newtonsoft.Json.

## Creating a client

Get your secret key from the [Mono dashboard](https://app.withmono.com/apps). The SDK sends it in the `mono-sec-key` header and never writes it to exceptions, logs or `ToString()` output.

```csharp
using Withmono.Sdk;

using var client = new MonoClient("test_sk_xxxxxxxxxx");
```

If no key is given, the client reads the `MONO_SEC_KEY` environment variable: `using var client = new MonoClient();`.

With options:

```csharp
var client = new MonoClient(new MonoClientOptions("live_sk_xxxxxxxxxx")
{
    Timeout = TimeSpan.FromSeconds(30),                 // default 30 seconds
    // BaseUrl = "https://api.withmono.com",            // default; override for tests or proxies
});
```

Good to know:

- **Sandbox and production use the same host** (`https://api.withmono.com`). The key you use selects the environment. There is no separate sandbox URL.
- `MonoClient` is thread-safe. Create one and reuse it.
- Depend on `IMonoClient` in your own code so you can substitute it in tests.

### Injecting an `HttpClient`

`new MonoClient(options, httpClient)` sends through an `HttpClient` you supply.

- The SDK does not modify or dispose it. It leaves `BaseAddress` and default headers alone and sends absolute URIs with per-request headers.
- The supplied client's own `HttpClient.Timeout` (100 seconds unless you change it) still applies, in addition to `MonoClientOptions.Timeout`.
- Configure the supplied client not to follow redirects (`AllowAutoRedirect = false` on its handler). Otherwise a redirect would re-send the `mono-sec-key` header to another host.

With `IHttpClientFactory` (the `Microsoft.Extensions.Http` package, included in ASP.NET Core), register `MonoClient` as a typed client:

```csharp
builder.Services.AddHttpClient<IMonoClient, MonoClient>((httpClient, sp) =>
    new MonoClient(
        new MonoClientOptions(sp.GetRequiredService<IConfiguration>()["Mono:SecretKey"]!),
        httpClient));
```

```csharp
builder.Services.AddHttpClient<IMonoClient, MonoClient>((httpClient, sp) => /* as above */)
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
```

A typed client is transient. Each time `IMonoClient` is resolved, the factory builds a `MonoClient` around a new `HttpClient` that shares the factory's pooled, rotated handlers. Constructing a `MonoClient` is cheap.

- Inject it into scoped or transient services (controllers, minimal-API handlers).
- Do not store it in a singleton. Do not build one yourself around a single `CreateClient()` result and keep it for the life of the process. A factory-created `HttpClient` that is held indefinitely stops benefiting from handler rotation, so DNS changes are not picked up.
- If you want one long-lived client, use `new MonoClient(options)` instead, or pass an `HttpClient` whose `SocketsHttpHandler.PooledConnectionLifetime` you have set.

## Examples by resource

How operations work:

- Every operation is an asynchronous method that returns `Task<MonoResponse<T>>`.
- The two PDF downloads under [Lookup](#lookup) return `Task<MonoFileResponse>`.
- Every operation takes an optional `RequestOptions? options` and a `CancellationToken`.
- Methods are named after the operation in the API reference.
- Request and response types live in `Withmono.Sdk.Models.<Resource>`.

### Customers

```csharp
using Withmono.Sdk.Models.Customers;

var created = await client.Customers.CreateACustomerIndividualAsync(new CreateACustomerIndividualRequest
{
    FirstName = "Ada",
    LastName = "Obi",
    Email = "ada@example.com",
    Phone = "08012345678",
    Address = "12 Marina, Lagos",
    Identity = new CustomersIdentity { Type = "bvn", Number = "12345678901" },
});
Console.WriteLine(created.Data?.Id);

var customers = await client.Customers.ListAllCustomersAsync(new ListAllCustomersQuery { Page = 1 });
```

### Connect

`Connect` is split into `Auth`, `Accounts`, `Transactions`, `Statements`, `Enrichment`, `Investments` and `Partners`.

```csharp
using Withmono.Sdk.Models.Connect;

// After the user links an account with Mono Connect, exchange the code for an account id.
var exchange = await client.Connect.Auth.ExchangeTokenAsync(new ExchangeTokenRequest { Code = "code_xxxx" });
var accountId = exchange.Data!.Id!;

var balance = await client.Connect.Accounts.AccountBalanceAsync(accountId);
Console.WriteLine($"{balance.Data?.Balance} {balance.Data?.Currency}");

var transactions = await client.Connect.Transactions.TransactionsAsync(
    accountId, new TransactionsQuery { Start = "01-01-2025", End = "31-01-2025", Paginate = true });
```

### Payments

```csharp
using Withmono.Sdk.Models.Payments;

var payment = await client.Payments.InitiateOnetimePaymentAsync(new InitiateOnetimePaymentRequest
{
    Amount = 20000,                       // kobo, as the API documents it
    Reference = "order-1001",
    Description = "Order 1001",
    RedirectUrl = "https://example.com/done",
    Customer = new InitiateOnetimePaymentCustomer { Name = "Ada Obi", Email = "ada@example.com" },
});
Console.WriteLine(payment.Data?.MonoUrl);

var status = await client.Payments.VerifyPaymentStatusAsync("order-1001");
```

### Direct Debit

```csharp
using Withmono.Sdk.Models.DirectDebit;

var debit = await client.DirectDebit.DebitAccountAsync("mandate_id", new DebitAccountRequest
{
    Amount = 50000,
    Reference = "debit-0001",
    Narration = "Monthly subscription",
    Beneficiary = new DebitAccountBeneficiary { Nuban = "0123456789", NipCode = "058" },
});
Console.WriteLine(debit.Data?.Status);

var mandates = await client.DirectDebit.GetAllMandatesAsync(new GetAllMandatesQuery { Limit = 10, Page = 1 });
```

`CreateAMandateAsync` and `InitiateMandateAuthorisationAsync` each have two overloads, one for variable and one for fixed mandates (`CreateAMandateVariableRequest` / `CreateAMandateFixedRequest`, and the equivalents for authorisation).

### Disburse

```csharp
using Withmono.Sdk.Models.Disburse;

var batch = await client.Disburse.CreateInstantDisbursementAsync(new CreateInstantDisbursementRequest
{
    Reference = "payroll-2025-01",
    Source = "mandate",
    Account = "source_account_id",
    TotalAmount = 100000,
    Description = "January payroll",
    Distribution = new List<CreateInstantDisbursementDistribution>
    {
        new CreateInstantDisbursementDistribution
        {
            Reference = "payroll-2025-01-ada",
            Amount = 100000,
            Narration = "Salary",
            Account = new DisburseRecipientAccount { AccountNumber = "0123456789", BankCode = "058" },
        },
    },
});
Console.WriteLine(batch.Data?.Status);

var sources = await client.Disburse.FetchAllSourceAccountsAsync();
```

### Money Operations

```csharp
using Withmono.Sdk.Models.MoneyOperations;

var refund = await client.MoneyOperations.RefundAsync(new RefundRequest
{
    Reference = "order-1001",
    Source = "wallet",
});

var payouts = await client.MoneyOperations.PayoutsAsync(new PayoutsQuery { Status = "settled" });
```

### Lookup

`Lookup` has account-number, address, credit-history, licence, passport, NIN and TIN operations directly, plus the sub-resources `Bvn`, `Cac`, `Phone` and `Watchlist`.

```csharp
using Withmono.Sdk.Models.Lookup;

var account = await client.Lookup.AccountNumberLookupAsync(new AccountNumberLookupRequest
{
    NipCode = "058",
    AccountNumber = "0123456789",
});
Console.WriteLine(account.Data?.Name);

var companies = await client.Lookup.Cac.LookupABusinessAsync(new LookupABusinessQuery { Search = "Mono" });
var rc = await client.Lookup.Cac.LookupCompanyProfileAsync("1234567");

// Two operations return a PDF, not JSON: a MonoFileResponse with Content (bytes), ContentType, FileName.
MonoFileResponse report = await client.Lookup.Cac.CacStatusReportAsync("1234567");
using (var file = File.Create(report.FileName ?? "status-report.pdf"))
{
    await report.WriteToAsync(file);
}
```

`Lookup.Cac.CacStatusReportAsync` and `Lookup.Watchlist.GetScreeningReportAsync` return `MonoFileResponse` (PDF bytes, content type, file name, status code, headers; `OpenRead()` and `WriteToAsync(...)` for convenience). Errors still throw the exceptions below.

### Prove

```csharp
using Withmono.Sdk.Models.Prove;

var prove = await client.Prove.InitiateProveAsync(new InitiateProveRequest
{
    Reference = "kyc-ada-1",
    KycLevel = "tier_1",
    BankAccounts = true,
    RedirectUrl = "https://example.com/done",
    Customer = new InitiateProveCustomer { Name = "Ada Obi", Email = "ada@example.com", Phone = "08012345678" },
});
Console.WriteLine(prove.Data?.MonoUrl);

var customer = await client.Prove.FetchCustomerDetailsAsync("kyc-ada-1");
```

### Telco

```csharp
using Withmono.Sdk.Models.Telco;

var login = await client.Telco.TelcoLoginAsync(new TelcoLoginRequest { Phone = "08012345678", Provider = "airtel" });

// x-session-id is a required header on this operation, so the session id is an explicit argument.
var verified = await client.Telco.TelcoOtpVerificationAsync(
    login.Data!.SessionId!, new TelcoOtpVerificationRequest { Otp = "123456" });
```

### WhatsApp Payments

These operations use the `/owo/v1` routes.

```csharp
using Withmono.Sdk.Models.WhatsAppPayments;

var user = await client.WhatsAppPayments.CheckUserStatusAsync(new CheckUserStatusQuery { Phone = "2348012345678" });
Console.WriteLine(user.Data?.Status);

var requests = await client.WhatsAppPayments.AllFundRequestsAsync(new AllFundRequestsQuery());
Console.WriteLine(requests.Pagination?.HasMore);
```

### Misc

```csharp
using Withmono.Sdk.Models.Misc;

var banks = await client.Misc.BankCoverageAsync(new BankCoverageQuery { Country = "ng" });
```

## Responses

Every operation returns `MonoResponse<T>`, except the two PDF downloads, which return [`MonoFileResponse`](#lookup):

| Member | Meaning |
| --- | --- |
| `Data` | The typed payload (the envelope's `data`, or the whole body for endpoints Mono returns without an envelope). Null when Mono returned none. |
| `Pagination` | A `MonoPagination` (`Total`, `Pages`, `Page`, `Previous`, `Next`, `Limit`, `Offset`, `HasMore`, and the original `Json`) for list responses. All members are nullable because Mono's pagination shape varies by endpoint. |
| `Json` / `RawBody` | The full response body as a `JToken` and as the original string. Use these for anything the typed model does not cover. |
| `Status`, `Message`, `Timestamp`, `ResponseCode` | Envelope fields. `ResponseCode` reads `response_code` and `responseCode`. |
| `StatusCode`, `Headers` | HTTP details. Header names are case-insensitive. |
| `HasNewData`, `JobId`, `JobStatus` | The realtime response headers (see below). |
| `DeserializationWarnings` | Values that could not be converted to the typed model. They are left at their default instead of failing the call. |

Response DTOs derive from `MonoModel`.

- Every property is nullable.
- Fields the SDK does not model are kept in `AdditionalProperties` (a `Dictionary<string, JToken>`). New fields from Mono never break deserialization and are never lost.
- Request DTOs derive from `MonoModel` too, so `AdditionalProperties` is also how you send a field the SDK does not model yet.

```csharp
var response = await client.Connect.Accounts.AccountDetailsAsync(accountId);

var name = response.Data?.Account?.Name;                         // typed
var extra = response.Data?.AdditionalProperties;                  // undocumented fields
var raw = response.Json?["data"]?["account"]?["something_new"];   // anything at all
```

## Per-request options

Every operation accepts a `RequestOptions`:

```csharp
var balance = await client.Connect.Accounts.AccountBalanceAsync(accountId, new RequestOptions
{
    Realtime = true,                              // sends x-realtime: true
    Timeout = TimeSpan.FromSeconds(120),          // overrides MonoClientOptions.Timeout for this call
    SessionId = "session_xxx",                    // sends x-session-id
    Headers = { ["x-my-header"] = "value" },      // extra headers, applied last
    QueryParameters = { ["page"] = "2" },         // query parameters the SDK does not model
});
```

- `Realtime` is only meaningful on the Connect operations whose reference documents `x-realtime`. The outcome is on the response: `HasNewData` (`x-has-new-data`, whether new data was fetched and billed), `JobId` (`x-job-id`) and `JobStatus` (`x-job-status`, documented values `finished`, `processing`, `failed`).
- Operations whose reference marks `x-session-id` as required (Partners, BVN, Telco) take the session id as a method argument. `RequestOptions.SessionId` overrides it.
- `Headers` are applied last, so they override headers the SDK sets, including `Realtime` and `SessionId`.

## Error handling

Non-2xx responses and transport failures throw subclasses of `MonoException` (namespace `Withmono.Sdk`):

| Exception | When |
| --- | --- |
| `MonoValidationException` | HTTP 400 or 422 |
| `MonoAuthenticationException` | HTTP 401 |
| `MonoRequestFailedException` | HTTP 402 |
| `MonoPermissionException` | HTTP 403 |
| `MonoNotFoundException` | HTTP 404 |
| `MonoConflictException` | HTTP 409 |
| `MonoRateLimitException` | HTTP 429. `RetryAfter` reads the `Retry-After` header when it is a number of seconds. |
| `MonoServerException` | HTTP 5xx |
| `MonoApiException` | Any other non-2xx status. It is also the base class of all the exceptions above. |
| `MonoInvalidResponseException` | A 2xx response whose body is not valid JSON. It is not a `MonoApiException`; it has its own `StatusCode`, `RawBody` and `Headers`. A non-2xx response with a non-JSON body throws the exception for its status instead. |
| `MonoNetworkException` | The request could not be sent or the connection failed |
| `MonoTimeoutException` | The configured timeout elapsed (`Timeout` property), or the `Timeout` of an injected `HttpClient` |
| `MonoWebhookException`, `MonoWebhookVerificationException` | Webhook handling (see below) |

A `MonoApiException` carries `StatusCode`, `ApiMessage`, `Status`, `ResponseCode`, `RawBody`, `Json` and `Headers`.

Two cases are not `MonoException`s:

- Invalid arguments (a null request, an empty path argument, a missing required field) throw the standard `ArgumentException` types before any request is sent.
- Cancelling the `CancellationToken` you passed throws `OperationCanceledException`.

```csharp
try
{
    var status = await client.Payments.VerifyPaymentStatusAsync("order-1001");
}
catch (MonoNotFoundException)
{
    // unknown reference
}
catch (MonoRateLimitException ex)
{
    var wait = ex.RetryAfter;     // you decide whether and when to retry
}
catch (MonoApiException ex)
{
    Console.WriteLine($"{(int)ex.StatusCode}: {ex.ApiMessage}");
    Console.WriteLine(ex.RawBody);
}
catch (MonoTimeoutException)
{
    // the outcome is unknown: check before you repeat a mutating call
}
```

Catch the more specific exceptions before `MonoApiException`.

## No automatic retries

The SDK sends each call exactly once and never retries, whatever the failure. One method call is one HTTP request.

This matters for payments. If a debit, a payout or a disbursement times out, Mono may already have processed it. A blind retry could move money twice.

Retrying is your decision:

- After a `MonoTimeoutException` or `MonoNetworkException`, look the operation up by its `reference` (for example `Payments.VerifyPaymentStatusAsync` or `DirectDebit.RetrieveADebitAsync`) before you send it again.
- Use unique references so Mono can reject duplicates.
- For read-only calls, wrapping the call in your own retry policy is safe.

## Webhooks

Mono sends the secret you configured for the webhook in the `mono-webhook-secret` header of each delivery. It is a shared secret, not a signature of the payload.

`MonoWebhook` compares it to yours in constant time and parses the payload.

```csharp
using Withmono.Sdk;

var webhookSecret = builder.Configuration["Mono:WebhookSecret"]!;

app.MapPost("/webhooks/mono", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var payload = await reader.ReadToEndAsync();

    try
    {
        var evt = MonoWebhook.ConstructEvent(
            payload, request.Headers[MonoWebhook.SecretHeaderName].ToString(), webhookSecret);

        if (evt.Event == "mono.events.account_updated")
        {
            // evt.Data is a JToken; evt.GetData<T>() converts it to your own type
        }

        return Results.Ok();
    }
    catch (MonoWebhookVerificationException)   // must come first: it derives from MonoWebhookException
    {
        return Results.Unauthorized();
    }
    catch (MonoWebhookException)
    {
        return Results.BadRequest();
    }
});
```

`MonoWebhookEvent` exposes `Event`, `EventId`, `Timestamp`, `Data`, `RawBody` and `Json`.

| Method | What it does |
| --- | --- |
| `MonoWebhook.ConstructEvent` | Verifies the secret and parses the payload. Prefer this. |
| `MonoWebhook.VerifySecret(received, expected)` | Does the check alone. |
| `MonoWebhook.ParseEvent(payload)` | Parses without verifying. |

## Amounts

Amounts are passed through in the units the API uses and are never converted, scaled or rounded.

- Mono generally uses minor currency units (kobo). Not every page states the unit; where it does not, the XML docs say so.
- Amounts are `decimal?` on the models, except `BalanceInquiryQuery.Amount`, which is `long?` because it is sent in the query string as whole kobo.

## Coverage

135 documented operations, one SDK method each. Operations that share a route stay separate methods.

| Group | Property on `IMonoClient` | Operations |
| --- | --- | --- |
| Customers | `Customers` | 8 |
| Connect | `Connect` (`Auth` 3, `Accounts` 8, `Transactions` 3, `Statements` 2, `Enrichment` 7, `Investments` 2, `Partners` 6) | 31 |
| Payments | `Payments` | 3 |
| Direct Debit | `DirectDebit` | 16 |
| Disburse | `Disburse` | 14 |
| Money Operations | `MoneyOperations` | 5 |
| Lookup | `Lookup` (core 10, `Bvn` 4, `Cac` 9, `Phone` 3, `Watchlist` 7) | 33 |
| Prove | `Prove` | 6 |
| Telco | `Telco` | 7 |
| WhatsApp Payments | `WhatsAppPayments` | 11 |
| Misc | `Misc` | 1 |
| **Total** | | **135** |

Notes:

- `Lookup.Bvn.FetchBvnAsync` (`POST /v3/lookup/bvn`) has no page in Mono's API reference. The sandbox answers it with the same record as the three-step BVN flow.

## Build and test

```sh
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test test/Withmono.Sdk.Tests --configuration Release --no-build
```

- Building the solution needs the .NET 10 SDK. The library targets `netstandard2.0` and `net8.0`, and the test project and the sample target `net10.0`.
- The tests use in-memory fakes and need no credentials or network.
- [`samples/SampleApp`](https://github.com/withmono/mono-dotnet/tree/main/samples/SampleApp) is a console example that reads `MONO_SEC_KEY` from the environment.

## License

MIT
