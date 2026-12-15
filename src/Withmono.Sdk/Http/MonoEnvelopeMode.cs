namespace Withmono.Sdk.Http
{
    /// <summary>How <see cref="IMonoTransport"/> reads the body of a successful JSON response.</summary>
    internal enum MonoEnvelopeMode
    {
        /// <summary>
        /// The standard <c>{status, message, timestamp, data}</c> envelope: the data is read from <c>data</c>.
        /// </summary>
        Enveloped,

        /// <summary>No envelope: the whole body is deserialized into the data type.</summary>
        Unenveloped,

        /// <summary>
        /// Decided per response: read as <see cref="Enveloped"/> when the body is a JSON object with a
        /// <c>data</c> key alongside <c>status</c> and/or <c>message</c>, as <see cref="Unenveloped"/> otherwise.
        /// For endpoints documented without the envelope that have been seen to return it.
        /// </summary>
        Detect,
    }
}
