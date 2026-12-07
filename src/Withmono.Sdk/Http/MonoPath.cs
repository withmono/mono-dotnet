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
            if (value == null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("The value cannot be empty.", paramName);
            }

            if (value == "." || value == "..")
            {
                throw new ArgumentException("The value cannot be a relative path segment.", paramName);
            }

            return Uri.EscapeDataString(value);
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
    }
}
