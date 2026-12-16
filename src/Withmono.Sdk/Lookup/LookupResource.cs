using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Lookup;

namespace Withmono.Sdk.Lookup
{
    /// <inheritdoc cref="ILookupResource"/>
    public sealed class LookupResource : ILookupResource
    {
        private readonly IMonoTransport _transport;

        internal LookupResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));

            Bvn = new LookupBvnResource(transport);
            Cac = new LookupCacResource(transport);
            Phone = new LookupPhoneResource(transport);
            Watchlist = new LookupWatchlistResource(transport);
        }

        /// <inheritdoc/>
        public ILookupBvnResource Bvn { get; }

        /// <inheritdoc/>
        public ILookupCacResource Cac { get; }

        /// <inheritdoc/>
        public ILookupPhoneResource Phone { get; }

        /// <inheritdoc/>
        public ILookupWatchlistResource Watchlist { get; }

        /// <inheritdoc/>
        public Task<MonoResponse<AccountNumberLookupData>> AccountNumberLookupAsync(
            AccountNumberLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.NipCode, "nip_code", nameof(request));
            MonoPath.Required(request.AccountNumber, "account_number", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/account-number").WithBody(request);
            return _transport.SendAsync<AccountNumberLookupData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<HouseAddressVerificationData>> HouseAddressVerificationAsync(
            HouseAddressVerificationRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.MeterNumber, "meter_number", nameof(request));
            MonoPath.Required(request.Address, "address", nameof(request));
            MonoPath.Required(request.DiscoCode, "disco_code", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/address").WithBody(request);
            return _transport.SendAsync<HouseAddressVerificationData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<BanksListingNipData>> BanksListingNipAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v3/lookup/banks");
            return _transport.SendAsync<BanksListingNipData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreditHistoryData>> CreditHistoryAsync(
            string provider,
            CreditHistoryRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v3/lookup/credit-history/{MonoPath.Segment(provider, nameof(provider))}";
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Bvn, "bvn", nameof(request));
            var httpRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<CreditHistoryData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<DriversLicenseLookupData>> DriversLicenseLookupAsync(
            DriversLicenseLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // The documented path uses an underscore: /driver_license.
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.LicenseNumber, "license_number", nameof(request));
            MonoPath.Required(request.DateOfBirth, "date_of_birth", nameof(request));
            MonoPath.Required(request.FirstName, "first_name", nameof(request));
            MonoPath.Required(request.LastName, "last_name", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/driver_license").WithBody(request);
            return _transport.SendAsync<DriversLicenseLookupData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InternationalPassportLookupData>> InternationalPassportLookupAsync(
            InternationalPassportLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.PassportNumber, "passport_number", nameof(request));
            MonoPath.Required(request.LastName, "last_name", nameof(request));
            MonoPath.Required(request.DateOfBirth, "date_of_birth", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/passport").WithBody(request);
            return _transport.SendAsync<InternationalPassportLookupData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<MashupLookupData>> MashupLookupAsync(
            MashupLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Nin, "nin", nameof(request));
            MonoPath.Required(request.Bvn, "bvn", nameof(request));
            MonoPath.Required(request.DateOfBirth, "date_of_birth", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/mashup").WithBody(request);
            return _transport.SendAsync<MashupLookupData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<PollNinJobData>> PollNinJobAsync(
            string jobId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v3/lookup/nin/{MonoPath.Segment(jobId, nameof(jobId))}/job";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<PollNinJobData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<NinLookupData>> NinLookupAsync(
            NinLookupRequest request,
            NinLookupQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // A POST with both a JSON body and a query parameter (?output=pdf).
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Nin, "nin", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/nin")
                .WithQuery("output", query?.Output)
                .WithBody(request);
            return _transport.SendAsync<NinLookupData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TinLookupData>> TinLookupAsync(
            TinLookupRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Number, "number", nameof(request));
            MonoPath.Required(request.Channel, "channel", nameof(request));
            var httpRequest = MonoRequest.Post("/v3/lookup/tin").WithBody(request);
            return _transport.SendAsync<TinLookupData>(httpRequest, options, cancellationToken);
        }
    }
}
