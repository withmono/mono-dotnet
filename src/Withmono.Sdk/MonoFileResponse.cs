using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Withmono.Sdk
{
    /// <summary>
    /// A successful Mono API response whose body is a file (for example the PDF returned by the CAC status
    /// report and the watchlist screening report), kept as the exact bytes received.
    /// </summary>
    /// <remarks>
    /// The body is never decoded as text. Check <see cref="ContentType"/> before assuming a format: the SDK
    /// returns whatever a 2xx response carried. Non-2xx responses are not returned as a
    /// <see cref="MonoFileResponse"/>; they throw <see cref="MonoApiException"/> (or a subclass) as for every
    /// other operation.
    /// </remarks>
    public sealed class MonoFileResponse
    {
        private static readonly IReadOnlyDictionary<string, string> NoHeaders =
            new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

        /// <summary>
        /// Creates a file response by hand, for test doubles of the SDK's resource interfaces.
        /// </summary>
        /// <param name="content">The file content.</param>
        /// <param name="contentType">The media type, e.g. <c>application/pdf</c>.</param>
        /// <param name="fileName">The file name, when known.</param>
        /// <param name="statusCode">The HTTP status code.</param>
        /// <param name="headers">Optional response headers (use a case-insensitive dictionary).</param>
        public MonoFileResponse(
            byte[] content,
            string? contentType = null,
            string? fileName = null,
            HttpStatusCode statusCode = HttpStatusCode.OK,
            IReadOnlyDictionary<string, string>? headers = null)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            ContentType = contentType;
            FileName = fileName;
            StatusCode = statusCode;
            Headers = headers ?? NoHeaders;
        }

        /// <summary>The response body exactly as received (empty when there was none).</summary>
        public byte[] Content { get; }

        /// <summary>
        /// The media type from the <c>Content-Type</c> header without its parameters, e.g.
        /// <c>application/pdf</c>; null when the header is absent.
        /// </summary>
        public string? ContentType { get; }

        /// <summary>
        /// The file name from the <c>Content-Disposition</c> header, without any directory part; null when the
        /// header is absent or names no file. It is chosen by the server: validate it before using it in a path.
        /// </summary>
        public string? FileName { get; }

        /// <summary>The HTTP status code.</summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>
        /// The response headers (including content headers). Names are case-insensitive; a header sent
        /// several times has its values joined with <c>", "</c>.
        /// </summary>
        public IReadOnlyDictionary<string, string> Headers { get; }

        /// <summary>Opens a read-only stream over <see cref="Content"/>.</summary>
        public Stream OpenRead() => new MemoryStream(Content, writable: false);

        /// <summary>Writes <see cref="Content"/> to a stream, e.g. a file opened for writing.</summary>
        /// <param name="destination">The stream to write to. It is neither flushed nor disposed.</param>
        /// <param name="cancellationToken">Cancels the write.</param>
        /// <exception cref="ArgumentNullException"><paramref name="destination"/> is null.</exception>
        public Task WriteToAsync(Stream destination, CancellationToken cancellationToken = default)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            return destination.WriteAsync(Content, 0, Content.Length, cancellationToken);
        }
    }
}
