using System;

namespace Withmono.Sdk
{
    /// <summary>A webhook payload could not be processed (for example, it is not a JSON object).</summary>
    public class MonoWebhookException : MonoException
    {
        /// <summary>Creates the exception.</summary>
        public MonoWebhookException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// The <c>mono-webhook-secret</c> header was missing or did not match the configured secret.
    /// Reject the request (HTTP 401) and do not process its body.
    /// </summary>
    public sealed class MonoWebhookVerificationException : MonoWebhookException
    {
        /// <summary>Creates the exception.</summary>
        public MonoWebhookVerificationException()
            : base("The mono-webhook-secret header is missing or does not match the configured webhook secret.")
        {
        }
    }
}
