using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;

namespace Withmono.Sdk.Http
{
    /// <summary>
    /// Describes one API call for <see cref="IMonoTransport"/>. Build it with the static factories and the
    /// fluent <c>With...</c> methods:
    /// <code>
    /// MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/transactions")
    ///     .WithQuery("paginate", query?.Paginate)
    ///     .WithQuery("limit", query?.Limit);
    /// </code>
    /// </summary>
    internal sealed class MonoRequest
    {
        // netstandard2.0 has no HttpMethod.Patch.
        private static readonly HttpMethod PatchMethod = new HttpMethod("PATCH");

        private MonoRequest(HttpMethod method, string path)
        {
            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            if (path.Length == 0 || path[0] != '/' || path.IndexOf('?') >= 0 || path.IndexOf('#') >= 0)
            {
                throw new ArgumentException(
                    "The path must start with '/' and must not contain a query string; use WithQuery for parameters.",
                    nameof(path));
            }

            Method = method;
            Path = path;
        }

        /// <summary>The HTTP method.</summary>
        public HttpMethod Method { get; }

        /// <summary>The path relative to the base URL, starting with '/', with its arguments already escaped.</summary>
        public string Path { get; }

        /// <summary>Query parameters in the order they were added (already formatted, not yet URL-encoded).</summary>
        public List<KeyValuePair<string, string>> Query { get; } = new List<KeyValuePair<string, string>>();

        /// <summary>Operation-specific request headers.</summary>
        public Dictionary<string, string> Headers { get; } =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>The object serialized as the JSON body, or null for no JSON body.</summary>
        public object? Body { get; private set; }

        /// <summary>Text fields of a multipart/form-data body.</summary>
        public List<KeyValuePair<string, string>> FormFields { get; } = new List<KeyValuePair<string, string>>();

        /// <summary>File parts of a multipart/form-data body, keyed by form field name.</summary>
        public List<KeyValuePair<string, MonoFile>> Files { get; } = new List<KeyValuePair<string, MonoFile>>();

        /// <summary>True when the request has form fields or files and is sent as multipart/form-data.</summary>
        public bool IsMultipart => FormFields.Count > 0 || Files.Count > 0;

        /// <summary>
        /// How the response body is read: through the <c>{status, message, data}</c> envelope (the default),
        /// whole as the data, or either, depending on the body.
        /// </summary>
        public MonoEnvelopeMode EnvelopeMode { get; private set; } = MonoEnvelopeMode.Enveloped;

        public static MonoRequest Get(string path) => new MonoRequest(HttpMethod.Get, path);

        public static MonoRequest Post(string path) => new MonoRequest(HttpMethod.Post, path);

        public static MonoRequest Put(string path) => new MonoRequest(HttpMethod.Put, path);

        public static MonoRequest Patch(string path) => new MonoRequest(PatchMethod, path);

        public static MonoRequest Delete(string path) => new MonoRequest(HttpMethod.Delete, path);

        /// <summary>
        /// Adds a query parameter. A null value is skipped. Booleans are written as <c>true</c>/<c>false</c>,
        /// numbers with the invariant culture, <see cref="DateTime"/>/<see cref="DateTimeOffset"/> as ISO 8601.
        /// A non-string sequence adds the parameter once per non-null element. When the API documents its own
        /// date format (e.g. <c>dd-MM-yyyy</c>), format the value yourself and pass a string.
        /// </summary>
        public MonoRequest WithQuery(string name, object? value)
        {
            RequireName(name, "A query parameter name is required.");

            // A string is also an IEnumerable (of chars), so it must be ruled out before the sequence case.
            if (!(value is string) && value is IEnumerable sequence)
            {
                foreach (var item in sequence)
                {
                    AddQueryValue(name, item);
                }
            }
            else
            {
                AddQueryValue(name, value);
            }

            return this;
        }

        /// <summary>Sets the JSON body. It is serialized with Newtonsoft.Json, omitting null properties.</summary>
        public MonoRequest WithBody(object body)
        {
            Body = body ?? throw new ArgumentNullException(nameof(body));
            return this;
        }

        /// <summary>Adds an operation-specific header. A null value is skipped.</summary>
        public MonoRequest WithHeader(string name, string? value)
        {
            RequireName(name, "A header name is required.");

            if (value != null)
            {
                Headers[name] = value;
            }

            return this;
        }

        /// <summary>Adds a text field to a multipart/form-data body. A null value is skipped.</summary>
        public MonoRequest WithFormField(string name, object? value)
        {
            RequireName(name, "A form field name is required.");

            if (value != null)
            {
                FormFields.Add(new KeyValuePair<string, string>(name, FormatValue(value)));
            }

            return this;
        }

        /// <summary>Adds a file part to a multipart/form-data body.</summary>
        public MonoRequest WithFile(string name, MonoFile file)
        {
            RequireName(name, "A form field name is required.");

            Files.Add(new KeyValuePair<string, MonoFile>(name, file ?? throw new ArgumentNullException(nameof(file))));
            return this;
        }

        /// <summary>Marks the response as un-enveloped: the whole body is deserialized into the data type.</summary>
        public MonoRequest AsUnenveloped()
        {
            EnvelopeMode = MonoEnvelopeMode.Unenveloped;
            return this;
        }

        /// <summary>
        /// Lets the response decide: a JSON object with <c>data</c> alongside <c>status</c> and/or
        /// <c>message</c> is read as the standard envelope; any other body is deserialized whole into the data
        /// type, as with <see cref="AsUnenveloped"/>.
        /// </summary>
        public MonoRequest AsEnvelopeDetected()
        {
            EnvelopeMode = MonoEnvelopeMode.Detect;
            return this;
        }

        /// <summary>Formats a query or form value the same way on every platform and culture.</summary>
        internal static string FormatValue(object value)
        {
            switch (value)
            {
                case string text:
                    return text;
                case bool flag:
                    return flag ? "true" : "false";
                case DateTime dateTime:
                    return dateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture);
                case DateTimeOffset dateTimeOffset:
                    return dateTimeOffset.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz", CultureInfo.InvariantCulture);
                case IFormattable formattable:
                    return formattable.ToString(null, CultureInfo.InvariantCulture);
                default:
                    return value.ToString() ?? string.Empty;
            }
        }

        private static void RequireName(string name, string message)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException(message, nameof(name));
            }
        }

        private void AddQueryValue(string name, object? value)
        {
            if (value != null)
            {
                Query.Add(new KeyValuePair<string, string>(name, FormatValue(value)));
            }
        }
    }
}
