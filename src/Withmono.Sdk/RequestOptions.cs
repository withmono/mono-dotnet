using System;
using System.Collections.Generic;

namespace Withmono.Sdk
{
    /// <summary>
    /// Optional per-call settings accepted by every SDK operation.
    /// </summary>
    /// <example>
    /// <code>
    /// var balance = await client.Connect.Accounts.AccountBalanceAsync(
    ///     accountId, new RequestOptions { Realtime = true });
    /// </code>
    /// </example>
    public sealed class RequestOptions
    {
        /// <summary>
        /// Extra request headers. They are applied last, so they override headers set by the SDK
        /// (including <see cref="Realtime"/> and <see cref="SessionId"/>).
        /// </summary>
        public IDictionary<string, string> Headers { get; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Extra query-string parameters, for parameters the SDK does not model yet.
        /// An entry replaces a parameter of the same name set by the operation.
        /// </summary>
        public IDictionary<string, string> QueryParameters { get; } =
            new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>Overrides <see cref="MonoClientOptions.Timeout"/> for this call.</summary>
        public TimeSpan? Timeout { get; set; }

        /// <summary>
        /// When <c>true</c>, sends <c>x-realtime: true</c> to request a real-time data sync on the Connect
        /// endpoints that support it. The outcome is reported through <see cref="MonoResponse.HasNewData"/>,
        /// <see cref="MonoResponse.JobId"/> and <see cref="MonoResponse.JobStatus"/>.
        /// </summary>
        public bool Realtime { get; set; }

        /// <summary>
        /// When set, sends the <c>x-session-id</c> header. Operations that document this header as required
        /// take the session id as a method argument instead; this property overrides that value.
        /// </summary>
        public string? SessionId { get; set; }
    }
}
