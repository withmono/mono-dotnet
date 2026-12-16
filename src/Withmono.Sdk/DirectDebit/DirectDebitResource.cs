using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.DirectDebit;

namespace Withmono.Sdk.DirectDebit
{
    /// <inheritdoc cref="IDirectDebitResource"/>
    public sealed class DirectDebitResource : IDirectDebitResource
    {
        // Base path of every mandate operation except Get Banks, Initiate Mandate Authorisation and
        // Retrieve Biometric Verification Data.
        private const string MandatesPath = "/v3/payments/mandates";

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
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/balance-inquiry";
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("amount", query?.Amount);
            return _transport.SendAsync<BalanceInquiryData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<DebitAccountData>> DebitAccountAsync(
            string id,
            DebitAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/debit";
            MonoPath.NotNull(request, nameof(request));
            var httpRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<DebitAccountData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<RetrieveAllDebitsItem>>> RetrieveAllDebitsAsync(
            RetrieveAllDebitsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get($"{MandatesPath}/debits")
                .WithQuery("status", query?.Status)
                .WithQuery("start_date", query?.StartDate)
                .WithQuery("end_date", query?.EndDate);
            return _transport.SendAsync<IReadOnlyList<RetrieveAllDebitsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveADebitData>> RetrieveADebitAsync(
            string id,
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/debits/{MonoPath.Segment(reference, nameof(reference))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<RetrieveADebitData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<FetchAllDebitsForAMandateItem>>> FetchAllDebitsForAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/debits";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<IReadOnlyList<FetchAllDebitsForAMandateItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> CancelAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/cancel";
            var httpRequest = MonoRequest.Patch(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        // Create a Mandate has two overloads, one per documented debit type (variable and fixed). Both POST to
        // the mandates path; the request DTO carries the "debit_type".

        /// <inheritdoc/>
        public Task<MonoResponse<CreateAMandateData>> CreateAMandateAsync(
            CreateAMandateVariableRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            return PostAsync<CreateAMandateData>(MandatesPath, request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateAMandateData>> CreateAMandateAsync(
            CreateAMandateFixedRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            return PostAsync<CreateAMandateData>(MandatesPath, request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<GetAllMandatesItem>>> GetAllMandatesAsync(
            GetAllMandatesQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get(MandatesPath)
                .WithQuery("limit", query?.Limit)
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<GetAllMandatesItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<GetBanksData>> GetBanksAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v3/banks/list");
            return _transport.SendAsync<GetBanksData>(httpRequest, options, cancellationToken);
        }

        // Initiate Mandate Authorisation has two overloads, one per debit type, on the Payments initiate route
        // (/v2/payments/initiate). The request DTOs carry "type", "method" and "debit_type".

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
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/pause";
            var httpRequest = MonoRequest.Patch(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> ReinstateAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/reinstate";
            var httpRequest = MonoRequest.Patch(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        // Retrieve a Mandate and Retrieve a Mandate via Reference share GET /v3/payments/mandates/{id}: the
        // path segment is either the mandate id or the mandate reference.

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveAMandateData>> RetrieveAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<RetrieveAMandateData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveAMandateViaReferenceData>> RetrieveAMandateViaReferenceAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(reference, nameof(reference))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<RetrieveAMandateViaReferenceData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> RetrieveBiometricVerificationDataAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Unlike the other mandate routes, this path has no "/payments".
            var path = $"/v3/mandates/{MonoPath.Segment(id, nameof(id))}/verification_data";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> TogglePartialSweepAsync(
            string id,
            TogglePartialSweepRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/partial-sweep/toggle";
            MonoPath.NotNull(request, nameof(request));
            var httpRequest = MonoRequest.Patch(path).WithBody(request);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <summary>
        /// Sends a JSON <c>POST</c> for the operations whose only argument is a request DTO (the mandate
        /// creation and authorisation overloads). <paramref name="request"/> must not be null; the request is
        /// sent exactly once and never retried, because these operations create mandates.
        /// </summary>
        private Task<MonoResponse<TData>> PostAsync<TData>(
            string path,
            MonoModel request,
            RequestOptions? options,
            CancellationToken cancellationToken)
        {
            MonoPath.NotNull(request, nameof(request));
            var httpRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<TData>(httpRequest, options, cancellationToken);
        }
    }
}
