using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Lookup;

namespace Withmono.Sdk.Lookup
{
    /// <inheritdoc cref="ILookupPhoneResource"/>
    public sealed class LookupPhoneResource : ILookupPhoneResource
    {
        private readonly IMonoTransport _transport;

        internal LookupPhoneResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiatePhoneNumberNinLookupData>> InitiatePhoneNumberNinLookupAsync(
            InitiatePhoneNumberNinLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.PhoneNumber, "phone_number", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/phone/initiate").WithBody(request);
            return _transport.SendAsync<InitiatePhoneNumberNinLookupData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> PhoneNumberNinLookupAsync(
            PhoneNumberNinLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.PhoneNumber, "phone_number", nameof(request));

            // One phone_number key: an AdditionalProperties entry replaces the typed value, as options["body"] does in Python.
            var body = new JObject { ["phone_number"] = request.PhoneNumber };
            foreach (var extra in request.AdditionalProperties)
            {
                body[extra.Key] = extra.Value ?? JValue.CreateNull();
            }

            var httpRequest = MonoRequest.Post("/v3/lookup/phone").WithBody(body);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<VerifyPhoneNumberNinOtpData>> VerifyPhoneNumberNinOtpAsync(
            VerifyPhoneNumberNinOtpRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            MonoPath.Required(request.Otp, "otp", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/phone/verify").WithBody(request);
            return _transport.SendAsync<VerifyPhoneNumberNinOtpData>(httpRequest, options, cancellationToken);
        }
    }
}
