using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Models.Lookup;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Lookup
{
    /// <summary>
    /// BVN lookup: initiate, verify OTP and fetch BVN details.
    /// </summary>
    /// <remarks>
    /// The consent flow has three steps that share one session: <see cref="InitiateBvnLookupAsync"/> returns
    /// <see cref="InitiateBvnLookupData.SessionId"/>, which is passed as the <c>sessionId</c> argument of
    /// <see cref="VerifyBvnOtpAsync"/> (sends the OTP to the user) and then <see cref="FetchBvnDetailsAsync"/>
    /// (exchanges the OTP for the BVN details).
    /// </remarks>
    public interface ILookupBvnResource
    {
        /// <summary>
        /// Fetch BVN Details: retrieves the BVN information requested, using the OTP the user received.
        /// <para><c>POST /v3/lookup/bvn/details</c> - https://docs.mono.co/api/bvn/fetch-bvn</para>
        /// </summary>
        /// <param name="sessionId">
        /// The session id returned by <see cref="InitiateBvnLookupAsync"/>
        /// (<see cref="InitiateBvnLookupData.SessionId"/>); sent as the required <c>x-session-id</c> header.
        /// </param>
        /// <param name="request">The OTP the user received.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        /// <exception cref="System.ArgumentException"><c>otp</c> is null, or <paramref name="sessionId"/> is empty or whitespace.</exception>
        Task<MonoResponse<FetchBvnDetailsData>> FetchBvnDetailsAsync(
            string sessionId,
            FetchBvnDetailsRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Fetch BVN Details on the bare <c>/v3/lookup/bvn</c> route. Mono lists this operation but it is not in
        /// Mono's API reference: the request declares <c>bvn</c> (any other field goes through
        /// <see cref="MonoModel.AdditionalProperties"/> of the request) and the response data is returned untyped.
        /// Prefer <see cref="FetchBvnDetailsAsync"/>, the documented operation. If the route needs a session id,
        /// set <see cref="RequestOptions.SessionId"/>.
        /// <para><c>POST /v3/lookup/bvn</c> - no API reference page</para>
        /// </summary>
        /// <param name="request">The BVN to look up.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        Task<MonoResponse<JToken>> FetchBvnAsync(
            FetchBvnRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Initiate BVN Lookup: starts a BVN consent request and returns the session id and the available OTP
        /// verification methods. All BVN lookup requests are billable, including failed ones.
        /// <para><c>POST /v3/lookup/bvn/initiate</c> - https://docs.mono.co/api/bvn/initiate</para>
        /// </summary>
        /// <param name="request">The BVN to look up and the scope (<c>identity</c> or <c>bank_accounts</c>).</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        /// <exception cref="System.ArgumentException"><c>bvn</c> is null.</exception>
        Task<MonoResponse<InitiateBvnLookupData>> InitiateBvnLookupAsync(
            InitiateBvnLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Verify BVN OTP: chooses the verification method and sends the OTP to the user. The documented response
        /// has no <c>data</c>; the masked destination of the OTP is in <see cref="MonoResponse.Message"/>.
        /// <para><c>POST /v3/lookup/bvn/verify</c> - https://docs.mono.co/api/bvn/verify-otp</para>
        /// </summary>
        /// <param name="sessionId">
        /// The session id returned by <see cref="InitiateBvnLookupAsync"/>
        /// (<see cref="InitiateBvnLookupData.SessionId"/>); sent as the required <c>x-session-id</c> header.
        /// </param>
        /// <param name="request">The verification method and, when the method is <c>phone</c>, <c>phone_1</c> or <c>alternate_phone</c>, the phone number.</param>
        /// <param name="options">Optional per-call settings.</param>
        /// <param name="cancellationToken">Cancels the call.</param>
        /// <exception cref="MonoApiException">Mono returned an error.</exception>
        /// <exception cref="System.ArgumentException"><c>method</c> is null, or <c>method</c> is <c>phone</c>, <c>phone_1</c> or <c>alternate_phone</c> and <c>phone_number</c> is missing. Thrown before any request is sent; an <c>AdditionalProperties["phone_number"]</c> entry counts as given.</exception>
        Task<MonoResponse<JToken>> VerifyBvnOtpAsync(
            string sessionId,
            VerifyBvnOtpRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default);
    }
}
