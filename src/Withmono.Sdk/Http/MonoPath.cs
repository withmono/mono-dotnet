using System;

namespace Withmono.Sdk.Http
{
    /// <summary>Helpers for building request paths and validating operation arguments.</summary>
    internal static class MonoPath
    {
        /// <summary>
        /// Validates and escapes one path argument. Use it for every value interpolated into a path:
        /// <c>$"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/balance"</c>.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// <paramref name="value"/> is empty, whitespace, or a dot segment (<c>.</c> / <c>..</c>).
        /// </exception>
        public static string Segment(string? value, string paramName)
        {
            var segment = NotNullOrEmpty(value, paramName);

            // Escaping leaves dots alone, so "." or ".." would change which resource the path points at.
            if (segment == "." || segment == "..")
            {
                throw new ArgumentException("The value cannot be a relative path segment.", paramName);
            }

            return Uri.EscapeDataString(segment);
        }

        /// <summary>Throws <see cref="ArgumentNullException"/> when a required argument (e.g. a request DTO) is null.</summary>
        public static T NotNull<T>(T? value, string paramName)
            where T : class
        {
            return value ?? throw new ArgumentNullException(paramName);
        }

        /// <summary>
        /// Validates a required string that is not a path argument (e.g. a required header value) and returns it.
        /// </summary>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="value"/> is empty or whitespace.</exception>
        public static string NotNullOrEmpty(string? value, string paramName)
        {
            if (value == null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("The value cannot be empty.", paramName);
            }

            return value;
        }

        /// <summary>
        /// Throws when a field Mono requires is null. The message names the field by its wire name, as the Python
        /// SDK does, so both SDKs reject the same calls before anything is sent.
        /// </summary>
        /// <exception cref="ArgumentException"><paramref name="value"/> is null.</exception>
        public static void Required(object? value, string wireName, string paramName)
        {
            if (value == null)
            {
                throw new ArgumentException($"{wireName} is required.", paramName);
            }
        }
    }
}
