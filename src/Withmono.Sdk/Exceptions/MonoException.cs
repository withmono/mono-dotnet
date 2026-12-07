using System;

namespace Withmono.Sdk
{
    /// <summary>
    /// Base class for every exception thrown by the SDK itself. Argument errors
    /// (<see cref="ArgumentException"/>) and caller cancellation (<see cref="OperationCanceledException"/>)
    /// are thrown as their standard .NET types.
    /// </summary>
    public class MonoException : Exception
    {
        /// <summary>Creates the exception.</summary>
        public MonoException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// The request could not be sent or the response could not be read (DNS, connection, TLS, ...).
    /// The request may or may not have reached Mono; the SDK never retries on its own.
    /// </summary>
    public sealed class MonoNetworkException : MonoException
    {
        /// <summary>Creates the exception.</summary>
        public MonoNetworkException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// The request did not complete within the configured timeout. The request may still have been processed
    /// by Mono; the SDK never retries on its own. Cancellation requested by the caller is not reported with
    /// this type but as <see cref="OperationCanceledException"/>.
    /// </summary>
    public sealed class MonoTimeoutException : MonoException
    {
        /// <summary>Creates the exception.</summary>
        public MonoTimeoutException(TimeSpan timeout, Exception? innerException = null)
            : base($"The request to Mono timed out (configured timeout: {timeout}).", innerException)
        {
            Timeout = timeout;
        }

        /// <summary>The timeout that was configured for the call.</summary>
        public TimeSpan Timeout { get; }
    }
}
