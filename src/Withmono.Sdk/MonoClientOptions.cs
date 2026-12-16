using System;

namespace Withmono.Sdk
{
    /// <summary>
    /// Configuration for <see cref="MonoClient"/>.
    /// </summary>
    /// <remarks>
    /// The options are copied when the client is constructed; later changes to the instance do not affect
    /// an existing client. The secret key is never included in <see cref="ToString"/>, exceptions or logs.
    /// </remarks>
    public sealed class MonoClientOptions
    {
        /// <summary>The default Mono API base URL. Sandbox and production share this host; the key selects the environment.</summary>
        public const string DefaultBaseUrl = "https://api.withmono.com";

        /// <summary>The default per-request timeout (30 seconds).</summary>
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

        /// <summary>The environment variable read when <see cref="SecretKey"/> is null, empty or whitespace.</summary>
        public const string SecretKeyEnvironmentVariable = "MONO_SEC_KEY";

        /// <summary>Creates options with no secret key set.</summary>
        public MonoClientOptions()
        {
        }

        /// <summary>Creates options for the given secret key.</summary>
        /// <param name="secretKey">Your Mono app's secret key, sent as the <c>mono-sec-key</c> header.</param>
        public MonoClientOptions(string secretKey)
        {
            SecretKey = secretKey;
        }

        /// <summary>Your Mono app's secret key, sent as the <c>mono-sec-key</c> header. When null, empty or whitespace, the <c>MONO_SEC_KEY</c> environment variable is used.</summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>The API base URL. Defaults to <see cref="DefaultBaseUrl"/>; override it for tests or proxies.</summary>
        public string BaseUrl { get; set; } = DefaultBaseUrl;

        /// <summary>
        /// The time allowed for a whole request, including reading the response body. Defaults to
        /// <see cref="DefaultTimeout"/>. Use <see cref="System.Threading.Timeout.InfiniteTimeSpan"/> to disable.
        /// Can be overridden per call with <see cref="RequestOptions.Timeout"/>.
        /// </summary>
        public TimeSpan Timeout { get; set; } = DefaultTimeout;

        /// <summary>Returns a description of the options with the secret key redacted.</summary>
        public override string ToString()
        {
            var key = string.IsNullOrEmpty(SecretKey) ? "(not set)" : "[REDACTED]";
            return $"MonoClientOptions {{ SecretKey = {key}, BaseUrl = {BaseUrl}, Timeout = {Timeout} }}";
        }

        /// <summary>Validates the options and returns a private, normalised copy.</summary>
        internal MonoClientOptions ValidatedCopy() =>
            ValidatedCopy(Environment.GetEnvironmentVariable(SecretKeyEnvironmentVariable));

        /// <summary>For tests: <paramref name="environmentSecretKey"/> stands in for the MONO_SEC_KEY variable.</summary>
        internal MonoClientOptions ValidatedCopy(string? environmentSecretKey)
        {
            var secretKey = ResolveSecretKey(SecretKey, environmentSecretKey);
            ValidateBaseUrl(BaseUrl);
            ValidateTimeout(Timeout, nameof(Timeout));

            return new MonoClientOptions
            {
                SecretKey = secretKey,
                BaseUrl = BaseUrl.Trim().TrimEnd('/'),
                Timeout = Timeout,
            };
        }

        /// <summary>
        /// Accepts a positive timeout that fits <see cref="System.Threading.CancellationTokenSource.CancelAfter(TimeSpan)"/>
        /// (at most <see cref="int.MaxValue"/> milliseconds), or <see cref="System.Threading.Timeout.InfiniteTimeSpan"/>.
        /// </summary>
        internal static void ValidateTimeout(TimeSpan timeout, string paramName)
        {
            if (timeout != System.Threading.Timeout.InfiniteTimeSpan
                && (timeout <= TimeSpan.Zero || timeout.TotalMilliseconds > int.MaxValue))
            {
                throw new ArgumentOutOfRangeException(
                    paramName, "The timeout must be positive (at most about 24 days) or Timeout.InfiniteTimeSpan.");
            }
        }

        // The configured key, else MONO_SEC_KEY. Each is trimmed; a blank value counts as missing.
        // These messages must never include the key itself.
        private static string ResolveSecretKey(string? configured, string? fromEnvironment)
        {
            foreach (var candidate in new[] { configured, fromEnvironment })
            {
                if (candidate == null)
                {
                    continue;
                }

                var key = candidate.Trim();
                if (key.Length == 0)
                {
                    continue;
                }

                foreach (var character in key)
                {
                    // Printable ASCII only: a control character (e.g. CR/LF) could inject extra headers.
                    if (character < 0x20 || character > 0x7E)
                    {
                        throw new ArgumentException(
                            "The Mono secret key contains a control, non-printable or non-ASCII character. "
                            + "Check the value for stray line breaks or copy/paste damage.",
                            nameof(SecretKey));
                    }
                }

                return key;
            }

            throw new ArgumentException(
                "No Mono secret key provided. Set MonoClientOptions.SecretKey or the MONO_SEC_KEY environment variable.",
                nameof(SecretKey));
        }

        private static void ValidateBaseUrl(string baseUrl)
        {
            // Request paths are appended to the base URL as text, so a query or fragment would swallow them.
            if (string.IsNullOrWhiteSpace(baseUrl)
                || !Uri.TryCreate(baseUrl.Trim(), UriKind.Absolute, out var baseUri)
                || (baseUri.Scheme != Uri.UriSchemeHttps && baseUri.Scheme != Uri.UriSchemeHttp)
                || !string.IsNullOrEmpty(baseUri.Query)
                || !string.IsNullOrEmpty(baseUri.Fragment))
            {
                throw new ArgumentException(
                    "BaseUrl must be an absolute http or https URL without a query string or fragment.", nameof(BaseUrl));
            }
        }
    }
}
