using System;
using System.Threading;
using System.Threading.Tasks;

namespace Withmono.Sdk.Http
{
    /// <summary>
    /// The single entry point every resource uses to call the Mono API. It adds authentication and common
    /// headers, serializes the request, sends it exactly once (no retries), and turns the HTTP response into
    /// a <see cref="MonoResponse{T}"/> or one of the SDK exceptions.
    /// </summary>
    internal interface IMonoTransport
    {
        /// <summary>Sends a request and deserializes the response data into <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">
        /// The type of the envelope's <c>data</c> field, or of the whole body when the request's
        /// <see cref="MonoRequest.EnvelopeMode"/> reads it un-enveloped. Use <see cref="Newtonsoft.Json.Linq.JToken"/> for untyped data.
        /// </typeparam>
        /// <exception cref="MonoApiException">Mono returned a non-2xx status (see its subclasses).</exception>
        /// <exception cref="MonoInvalidResponseException">A 2xx response had a non-JSON body.</exception>
        /// <exception cref="MonoNetworkException">The request could not be sent or the response not read.</exception>
        /// <exception cref="MonoTimeoutException">The timeout elapsed.</exception>
        /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
        Task<MonoResponse<T>> SendAsync<T>(MonoRequest request, RequestOptions? options, CancellationToken cancellationToken);

        /// <summary>
        /// Sends a request whose documented success response is a file (e.g. a PDF) and returns the body of a
        /// 2xx response as the exact bytes received, without decoding or parsing it. Non-2xx responses are
        /// handled exactly as in <see cref="SendAsync{T}"/>: the JSON error body is parsed into the exception.
        /// </summary>
        /// <exception cref="MonoApiException">Mono returned a non-2xx status (see its subclasses).</exception>
        /// <exception cref="MonoNetworkException">The request could not be sent or the response not read.</exception>
        /// <exception cref="MonoTimeoutException">The timeout elapsed.</exception>
        /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
        Task<MonoFileResponse> SendFileAsync(MonoRequest request, RequestOptions? options, CancellationToken cancellationToken);
    }
}
