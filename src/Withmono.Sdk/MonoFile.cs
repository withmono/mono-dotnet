using System;
using System.IO;

namespace Withmono.Sdk
{
    /// <summary>
    /// A file to upload with a multipart/form-data operation (for example the enrichment CSV uploads).
    /// </summary>
    public sealed class MonoFile
    {
        /// <summary>The content type used when none is given.</summary>
        public const string DefaultContentType = "application/octet-stream";

        /// <summary>Creates a file from a stream.</summary>
        /// <param name="content">
        /// The file content, read from its current position. The SDK does not dispose the stream.
        /// </param>
        /// <param name="fileName">The file name reported to Mono, e.g. <c>transactions.csv</c>.</param>
        /// <param name="contentType">The MIME type, e.g. <c>text/csv</c>. Defaults to <see cref="DefaultContentType"/>.</param>
        public MonoFile(Stream content, string fileName, string? contentType = null)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentException("A file name is required.", nameof(fileName));
            }

            FileName = fileName;
            ContentType = string.IsNullOrWhiteSpace(contentType) ? DefaultContentType : contentType!;
        }

        /// <summary>The file content.</summary>
        public Stream Content { get; }

        /// <summary>The file name reported to Mono.</summary>
        public string FileName { get; }

        /// <summary>The MIME type of the file.</summary>
        public string ContentType { get; }

        /// <summary>Creates a file from an in-memory buffer.</summary>
        public static MonoFile FromBytes(byte[] content, string fileName, string? contentType = null)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            return new MonoFile(new MemoryStream(content, writable: false), fileName, contentType);
        }
    }
}
