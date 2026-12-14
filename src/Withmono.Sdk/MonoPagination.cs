using Withmono.Sdk.Http;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk
{
    /// <summary>
    /// Pagination details of a list response, read from wherever the response carries them: <c>meta</c>,
    /// <c>meta.paging</c>, <c>paging</c> or <c>pagination</c> at the top level, or <c>paging</c>, <c>meta</c>
    /// or <c>pagination</c> inside <c>data</c>.
    /// </summary>
    /// <remarks>
    /// Mono is not consistent about these fields between endpoints (page-based endpoints return
    /// <c>total</c>/<c>pages</c>/<c>page</c>/<c>previous</c>/<c>next</c>, offset-based ones
    /// <c>offset</c>/<c>limit</c>/<c>has_more</c>), so every property is nullable and the original object is
    /// kept in <see cref="Json"/>.
    /// </remarks>
    public sealed class MonoPagination
    {
        private static readonly string[] PaginationKeys =
        {
            "total", "pages", "page", "previous", "next", "limit", "offset", "has_more",
        };

        internal MonoPagination(JObject json)
        {
            Json = json;
            Total = MonoJson.AsLong(json["total"]);
            Pages = MonoJson.AsLong(json["pages"]);
            Page = MonoJson.AsLong(json["page"]);
            Previous = MonoJson.AsString(json["previous"]);
            Next = MonoJson.AsString(json["next"]);
            Limit = MonoJson.AsLong(json["limit"]);
            Offset = MonoJson.AsLong(json["offset"]);
            HasMore = MonoJson.AsBool(json["has_more"]);
        }

        /// <summary>The total number of records (<c>total</c>).</summary>
        public long? Total { get; }

        /// <summary>The number of pages (<c>pages</c>).</summary>
        public long? Pages { get; }

        /// <summary>The <c>page</c> value, on endpoints that return it instead of (or as well as) <c>pages</c>.</summary>
        public long? Page { get; }

        /// <summary>The <c>previous</c> value: usually the URL of the previous page, or null on the first page.</summary>
        public string? Previous { get; }

        /// <summary>The <c>next</c> value: usually the URL of the next page, or null on the last page.</summary>
        public string? Next { get; }

        /// <summary>The page size (<c>limit</c>), on endpoints that return it.</summary>
        public long? Limit { get; }

        /// <summary>The number of records skipped before this page (<c>offset</c>), on offset-based endpoints.</summary>
        public long? Offset { get; }

        /// <summary>Whether more records exist after this page (<c>has_more</c>), on offset-based endpoints.</summary>
        public bool? HasMore { get; }

        /// <summary>The pagination object exactly as returned.</summary>
        public JObject Json { get; }

        /// <summary>
        /// Finds pagination in an envelope: top-level <c>meta</c>, <c>meta.paging</c>, <c>paging</c> or
        /// <c>pagination</c>, then <c>paging</c>, <c>meta</c> or <c>pagination</c> inside <c>data</c>. An object
        /// only counts when it has at least one pagination field, because <c>meta</c> is also used for
        /// unrelated metadata.
        /// </summary>
        internal static MonoPagination? FromEnvelope(JObject envelope)
        {
            var data = envelope["data"] as JObject;
            var meta = envelope["meta"] as JObject;

            // Checked in this order; the first match wins.
            var candidates = new[]
            {
                meta, meta?["paging"], envelope["paging"], envelope["pagination"],
                data?["paging"], data?["meta"], data?["pagination"],
            };
            foreach (var candidate in candidates)
            {
                if (candidate is JObject pagination && HasPaginationKey(pagination))
                {
                    return new MonoPagination(pagination);
                }
            }

            return null;
        }

        private static bool HasPaginationKey(JObject candidate)
        {
            foreach (var key in PaginationKeys)
            {
                if (candidate.ContainsKey(key))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
