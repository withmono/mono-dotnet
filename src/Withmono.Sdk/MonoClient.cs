using System;
using System.Net.Http;
using System.Threading;
using Withmono.Sdk.Connect;
using Withmono.Sdk.Customers;
using Withmono.Sdk.DirectDebit;
using Withmono.Sdk.Disburse;
using Withmono.Sdk.Http;
using Withmono.Sdk.Lookup;
using Withmono.Sdk.Misc;
using Withmono.Sdk.MoneyOperations;
using Withmono.Sdk.Payments;
using Withmono.Sdk.Prove;
using Withmono.Sdk.Telco;
using Withmono.Sdk.WhatsAppPayments;

namespace Withmono.Sdk
{
    /// <summary>
    /// The entry point of the SDK. Create one instance and reuse it; it is safe for concurrent use.
    /// </summary>
    /// <remarks>
    /// <para>Requests are sent exactly once: the SDK never retries, so a mutating call (a debit, a payout)
    /// cannot be duplicated by the SDK. Failures surface as <see cref="MonoException"/> subclasses.</para>
    /// <para>The secret key is only ever written to the <c>mono-sec-key</c> request header.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// using var client = new MonoClient("live_sk_...");
    /// var balance = await client.Connect.Accounts.AccountBalanceAsync(accountId);
    /// Console.WriteLine(balance.Data?.Balance);
    /// </code>
    /// </example>
    public sealed class MonoClient : IMonoClient, IDisposable
    {
        // The HTTP transport behind the public constructors; null when built over a test transport. Disposing
        // it releases the HttpClient only when the transport created it.
        private readonly MonoTransport? _httpTransport;

        /// <summary>Creates a client with default options and the key from the <c>MONO_SEC_KEY</c> environment variable.</summary>
        public MonoClient()
            : this(new MonoClientOptions())
        {
        }

        /// <summary>Creates a client with default options.</summary>
        /// <param name="secretKey">Your Mono app's secret key.</param>
        public MonoClient(string secretKey)
            : this(new MonoClientOptions(secretKey))
        {
        }

        /// <summary>Creates a client that owns its <see cref="HttpClient"/>; dispose the client to release it.</summary>
        /// <param name="options">The client options. They are copied; later changes have no effect.</param>
        public MonoClient(MonoClientOptions options)
            : this(new MonoTransport(Validate(options), CreateHttpClient(), ownsHttpClient: true))
        {
        }

        /// <summary>
        /// Creates a client on top of an existing <see cref="HttpClient"/> (for example one from
        /// <c>IHttpClientFactory</c>). The SDK does not modify or dispose it: its <c>BaseAddress</c> and default
        /// headers are left alone, and requests use absolute URIs with per-request headers. Note that the
        /// <see cref="HttpClient.Timeout"/> of the supplied client still applies in addition to
        /// <see cref="MonoClientOptions.Timeout"/>. Configure the supplied client not to follow redirects
        /// (<c>AllowAutoRedirect = false</c> on its handler). Otherwise a redirect would re-send the
        /// <c>mono-sec-key</c> header to another host.
        /// </summary>
        /// <param name="options">The client options. They are copied; later changes have no effect.</param>
        /// <param name="httpClient">The HTTP client to send requests with.</param>
        public MonoClient(MonoClientOptions options, HttpClient httpClient)
            : this(new MonoTransport(
                Validate(options),
                httpClient ?? throw new ArgumentNullException(nameof(httpClient)),
                ownsHttpClient: false))
        {
        }

        private MonoClient(MonoTransport httpTransport)
            : this((IMonoTransport)httpTransport)
        {
            _httpTransport = httpTransport;
        }

        /// <summary>Creates a client over a custom transport. For tests.</summary>
        internal MonoClient(IMonoTransport transport)
        {
            Transport = transport ?? throw new ArgumentNullException(nameof(transport));
            Customers = new CustomersResource(transport);
            Connect = new ConnectResource(transport);
            Payments = new PaymentsResource(transport);
            DirectDebit = new DirectDebitResource(transport);
            Disburse = new DisburseResource(transport);
            MoneyOperations = new MoneyOperationsResource(transport);
            Lookup = new LookupResource(transport);
            Prove = new ProveResource(transport);
            Telco = new TelcoResource(transport);
            WhatsAppPayments = new WhatsAppPaymentsResource(transport);
            Misc = new MiscResource(transport);
        }

        /// <inheritdoc/>
        public ICustomersResource Customers { get; }

        /// <inheritdoc/>
        public IConnectResource Connect { get; }

        /// <inheritdoc/>
        public IPaymentsResource Payments { get; }

        /// <inheritdoc/>
        public IDirectDebitResource DirectDebit { get; }

        /// <inheritdoc/>
        public IDisburseResource Disburse { get; }

        /// <inheritdoc/>
        public IMoneyOperationsResource MoneyOperations { get; }

        /// <inheritdoc/>
        public ILookupResource Lookup { get; }

        /// <inheritdoc/>
        public IProveResource Prove { get; }

        /// <inheritdoc/>
        public ITelcoResource Telco { get; }

        /// <inheritdoc/>
        public IWhatsAppPaymentsResource WhatsAppPayments { get; }

        /// <inheritdoc/>
        public IMiscResource Misc { get; }

        internal IMonoTransport Transport { get; }

        /// <summary>
        /// Releases the <see cref="HttpClient"/> when this client created it. A client constructed with an
        /// injected <see cref="HttpClient"/> leaves it untouched.
        /// </summary>
        public void Dispose() => _httpTransport?.Dispose();

        private static MonoClientOptions Validate(MonoClientOptions options)
        {
            return (options ?? throw new ArgumentNullException(nameof(options))).ValidatedCopy();
        }

        /// <summary>The handler of the SDK-owned client. Redirects are never followed: a redirect would
        /// re-send the mono-sec-key header to the new host, and can turn a POST into a GET.</summary>
        internal static HttpMessageHandler CreateHandler() => new HttpClientHandler { AllowAutoRedirect = false };

        private static HttpClient CreateHttpClient()
        {
            // The transport enforces the timeout per request, so the client's own must not cut in first.
            return new HttpClient(CreateHandler()) { Timeout = Timeout.InfiniteTimeSpan };
        }
    }
}
