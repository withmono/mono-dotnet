using System;
using System.Security.Cryptography;
using System.Text;
using Withmono.Sdk.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk
{
    /// <summary>
    /// Helpers for receiving Mono webhooks. Mono sends the secret you configured for the webhook in the
    /// <c>mono-webhook-secret</c> header of every delivery; it is a shared secret compared for equality,
    /// not a signature of the payload.
    /// </summary>
    /// <example>
    /// <code>
    /// // ASP.NET Core
    /// var payload = await new StreamReader(Request.Body).ReadToEndAsync();
    /// var evt = MonoWebhook.ConstructEvent(payload, Request.Headers[MonoWebhook.SecretHeaderName], webhookSecret);
    /// if (evt.Event == "mono.events.account_updated") { ... }
    /// </code>
    /// </example>
    public static class MonoWebhook
    {
        /// <summary>The name of the header carrying the webhook secret: <c>mono-webhook-secret</c>.</summary>
        public const string SecretHeaderName = "mono-webhook-secret";

        /// <summary>
        /// Checks the received <c>mono-webhook-secret</c> header value against your configured secret using a
        /// comparison whose duration does not depend on where the values differ.
        /// </summary>
        /// <param name="receivedSecret">The header value from the incoming request; null or empty never verifies.</param>
        /// <param name="expectedSecret">The secret configured for the webhook on the Mono dashboard.</param>
        /// <exception cref="ArgumentException"><paramref name="expectedSecret"/> is null or empty.</exception>
        public static bool VerifySecret(string? receivedSecret, string expectedSecret)
        {
            if (string.IsNullOrEmpty(expectedSecret))
            {
                // Refuse to "verify" against nothing: an empty expected secret would accept an absent header.
                throw new ArgumentException("The expected webhook secret is required.", nameof(expectedSecret));
            }

            if (string.IsNullOrEmpty(receivedSecret))
            {
                return false;
            }

            // Hashing first gives equal-length inputs, so neither the length nor the content leaks via timing.
            using (var sha = SHA256.Create())
            {
                var receivedHash = sha.ComputeHash(Encoding.UTF8.GetBytes(receivedSecret));
                var expectedHash = sha.ComputeHash(Encoding.UTF8.GetBytes(expectedSecret));
                return FixedTimeEquals(receivedHash, expectedHash);
            }
        }

        /// <summary>Verifies the secret and parses the payload into a <see cref="MonoWebhookEvent"/>.</summary>
        /// <param name="payload">The raw request body.</param>
        /// <param name="receivedSecret">The value of the <c>mono-webhook-secret</c> request header.</param>
        /// <param name="expectedSecret">The secret configured for the webhook on the Mono dashboard.</param>
        /// <exception cref="MonoWebhookVerificationException">The secret is missing or does not match.</exception>
        /// <exception cref="MonoWebhookException">The payload is not a JSON object.</exception>
        public static MonoWebhookEvent ConstructEvent(string payload, string? receivedSecret, string expectedSecret)
        {
            if (!VerifySecret(receivedSecret, expectedSecret))
            {
                throw new MonoWebhookVerificationException();
            }

            return ParseEvent(payload);
        }

        /// <summary>
        /// Parses a webhook payload <b>without</b> verifying where it came from. Prefer
        /// <see cref="ConstructEvent"/>; use this only after calling <see cref="VerifySecret"/> yourself.
        /// </summary>
        /// <exception cref="MonoWebhookException">The payload is not a JSON object.</exception>
        public static MonoWebhookEvent ParseEvent(string payload)
        {
            if (payload == null)
            {
                throw new ArgumentNullException(nameof(payload));
            }

            JToken json;
            try
            {
                json = MonoJson.Parse(payload);
            }
            catch (JsonException ex)
            {
                throw new MonoWebhookException("The webhook payload is not valid JSON.", ex);
            }

            if (!(json is JObject body))
            {
                throw new MonoWebhookException("The webhook payload is not a JSON object.");
            }

            return new MonoWebhookEvent(payload, body);
        }

        /// <summary>
        /// Compares two equal-length byte arrays without stopping at the first difference.
        /// (<c>CryptographicOperations.FixedTimeEquals</c> is not available on netstandard2.0.)
        /// </summary>
        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            var difference = 0;
            for (var i = 0; i < right.Length; i++)
            {
                difference |= left[i] ^ right[i];
            }

            return difference == 0;
        }
    }
}
