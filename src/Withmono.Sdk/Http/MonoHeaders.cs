using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Withmono.Sdk.Http
{
    /// <summary>Shared helpers for response header dictionaries.</summary>
    internal static class MonoHeaders
    {
        /// <summary>An empty, read-only, case-insensitive header dictionary, used when no headers were given.</summary>
        public static readonly IReadOnlyDictionary<string, string> Empty =
            new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
    }
}
