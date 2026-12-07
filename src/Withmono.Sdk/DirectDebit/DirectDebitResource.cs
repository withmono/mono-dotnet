using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.DirectDebit;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.DirectDebit
{
    /// <inheritdoc cref="IDirectDebitResource"/>
    public sealed class DirectDebitResource : IDirectDebitResource
    {
        private const string Mandates = "/v3/payments/mandates";

        private readonly IMonoTransport _transport;

        internal DirectDebitResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<BalanceInquiryData>> BalanceInquiryAsync(
            string id,
            BalanceInquiryQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"{Mandates}/{MonoPath.Segment(id, nameof(id))}/balance-inquiry")
                .WithQuery("amount", query?.Amount);
            return _transport.SendAsync<BalanceInquiryData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<DebitAccountData>> DebitAccountAsync(
            string id,
            DebitAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{Mandates}/{MonoPath.Segment(id, nameof(id))}/debit";
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<DebitAccountData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<RetrieveAllDebitsItem>>> RetrieveAllDebitsAsync(
            RetrieveAllDebitsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"{Mandates}/debits")
                .WithQuery("status", query?.Status)
                .WithQuery("start_date", query?.StartDate)
                .WithQuery("end_date", query?.EndDate);
            return _transport.SendAsync<IReadOnlyList<RetrieveAllDebitsItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveADebitData>> RetrieveADebitAsync(
            string id,
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get(
                $"{Mandates}/{MonoPath.Segment(id, nameof(id))}/debits/{MonoPath.Segment(reference, nameof(reference))}");
            return _transport.SendAsync<RetrieveADebitData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<FetchAllDebitsForAMandateItem>>> FetchAllDebitsForAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"{Mandates}/{MonoPath.Segment(id, nameof(id))}/debits");
            return _transport.SendAsync<IReadOnlyList<FetchAllDebitsForAMandateItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> CancelAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Patch($"{Mandates}/{MonoPath.Segment(id, nameof(id))}/cancel");
            return _transport.SendAsync<JToken>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateAMandateData>> CreateAMandateAsync(
            CreateAMandateVariableRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            return PostAsync<CreateAMandateData>(Mandates, request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateAMandateData>> CreateAMandateAsync(
            CreateAMandateFixedRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            return PostAsync<CreateAMandateData>(Mandates, request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<GetAllMandatesItem>>> GetAllMandatesAsync(
            GetAllMandatesQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get(Mandates)
                .WithQuery("limit", query?.Limit)
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<GetAllMandatesItem>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<GetBanksData>> GetBanksAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            return _transport.SendAsync<GetBanksData>(MonoRequest.Get("/v3/banks/list"), options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateMandateAuthorisationData>> InitiateMandateAuthorisationAsync(
            InitiateMandateAuthorisationVariableRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            return PostAsync<InitiateMandateAuthorisationData>("/v2/payments/initiate", request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateMandateAuthorisationData>> InitiateMandateAuthorisationAsync(
            InitiateMandateAuthorisationFixedRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            return PostAsync<InitiateMandateAuthorisationData>("/v2/payments/initiate", request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> PauseAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Patch($"{Mandates}/{MonoPath.Segment(id, nameof(id))}/pause");
            return _transport.SendAsync<JToken>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> ReinstateAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Patch($"{Mandates}/{MonoPath.Segment(id, nameof(id))}/reinstate");
            return _transport.SendAsync<JToken>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveAMandateData>> RetrieveAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"{Mandates}/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<RetrieveAMandateData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveAMandateViaReferenceData>> RetrieveAMandateViaReferenceAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"{Mandates}/{MonoPath.Segment(reference, nameof(reference))}");
            return _transport.SendAsync<RetrieveAMandateViaReferenceData>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete("Mono no longer supports creating signed mandates (sunset on 4 May 2026). Use CreateAMandateAsync or InitiateMandateAuthorisationAsync with an e-mandate or sweep mandate instead.")]
        public Task<MonoResponse<JToken>> SignedMandateApiReferenceDeprecatedAsync(
            SignedMandateApiReferenceDeprecatedRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            return PostAsync<JToken>(Mandates, request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> TogglePartialSweepAsync(
            string id,
            TogglePartialSweepRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{Mandates}/{MonoPath.Segment(id, nameof(id))}/partial-sweep/toggle";
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Patch(path).WithBody(request);
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }

        // One request, sent once: these operations create mandates and must never be retried here.
        private Task<MonoResponse<TData>> PostAsync<TData>(
            string path, MonoModel request, RequestOptions? options, CancellationToken cancellationToken)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<TData>(monoRequest, options, cancellationToken);
        }
    }
}
