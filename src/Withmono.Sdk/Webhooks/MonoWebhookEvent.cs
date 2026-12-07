using System;
using Withmono.Sdk.Http;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk
{
    /// <summary>
    /// A webhook delivery from Mono:
    /// <c>{"event":"mono.events.account_updated","event_id":"...","timestamp":"...","data":{...}}</c>.
    /// </summary>
    public sealed class MonoWebhookEvent
    {
        internal MonoWebhookEvent(string rawBody, JObject json)
        {
            RawBody = rawBody;
            Json = json;
            Event = MonoJson.AsString(json["event"]);
            EventId = MonoJson.AsString(json["event_id"]);
            Timestamp = MonoJson.AsDateTimeOffset(json["timestamp"]);
            var data = json["data"];
            Data = data == null || data.Type == JTokenType.Null ? null : data;
        }

        /// <summary>The event name, e.g. <c>mono.events.account_updated</c>.</summary>
        public string? Event { get; }

        /// <summary>The unique id of the event (<c>event_id</c>); not sent with every event type.</summary>
        public string? EventId { get; }

        /// <summary>When the event was sent (<c>timestamp</c>); not sent with every event type.</summary>
        public DateTimeOffset? Timestamp { get; }

        /// <summary>The event's <c>data</c> payload, or null when absent.</summary>
        public JToken? Data { get; }

        /// <summary>The payload exactly as received.</summary>
        public string RawBody { get; }

        /// <summary>The whole payload as JSON.</summary>
        public JObject Json { get; }

        /// <summary>
        /// Converts <see cref="Data"/> to <typeparamref name="T"/> with the same tolerant rules as API
        /// responses: unknown fields are ignored and values that do not fit are left at their default.
        /// Returns <c>default</c> when there is no data.
        /// </summary>
        public T? GetData<T>() => MonoJson.ToObject<T>(Data);
    }
}
