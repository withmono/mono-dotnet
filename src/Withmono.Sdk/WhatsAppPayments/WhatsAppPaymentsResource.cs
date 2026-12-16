using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.WhatsAppPayments;

namespace Withmono.Sdk.WhatsAppPayments
{
    /// <inheritdoc cref="IWhatsAppPaymentsResource"/>
    public sealed class WhatsAppPaymentsResource : IWhatsAppPaymentsResource
    {
        private readonly IMonoTransport _transport;

        internal WhatsAppPaymentsResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        // Beneficiaries

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsBeneficiary>>> GetAllBeneficiariesAsync(
            GetAllBeneficiariesQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/owo/v1/beneficiaries")
                .WithQuery("phone", query?.Phone)
                .WithQuery("limit", query?.Limit)
                .WithQuery("offset", query?.Offset);
            return _transport.SendAsync<IReadOnlyList<WhatsAppPaymentsBeneficiary>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<WhatsAppPaymentsBeneficiary>> GetBeneficiaryAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/owo/v1/beneficiaries/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<WhatsAppPaymentsBeneficiary>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<LinkData>> LinkAsync(
            LinkRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Phone, "phone", nameof(request));
            MonoPath.Required(request.FundBeneficiary, "fund_beneficiary", nameof(request));
            var httpRequest = MonoRequest.Post("/owo/v1/beneficiaries/link").WithBody(request);
            return _transport.SendAsync<LinkData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> UnlinkAsync(
            UnlinkRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Id, "id", nameof(request));
            var httpRequest = MonoRequest.Post("/owo/v1/beneficiaries/unlink").WithBody(request);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        // Fund requests

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsFundRequest>>> AllFundRequestsAsync(
            AllFundRequestsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/owo/v1/fund-requests")
                .WithQuery("limit", query?.Limit)
                .WithQuery("phone", query?.Phone)
                .WithQuery("offset", query?.Offset);
            return _transport.SendAsync<IReadOnlyList<WhatsAppPaymentsFundRequest>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<WhatsAppPaymentsFundRequest>> GetFundingRequestByIdAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/owo/v1/fund-requests/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<WhatsAppPaymentsFundRequest>(httpRequest, options, cancellationToken);
        }

        // One-time and recurring fund requests share POST /owo/v1/fund-requests; the request DTO carries the "type".

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateOneTimeFundRequestData>> InitiateOneTimeFundRequestAsync(
            InitiateOneTimeFundRequestRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Phone, "phone", nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            MonoPath.Required(request.Amount, "amount", nameof(request));
            MonoPath.Required(request.Currency, "currency", nameof(request));
            MonoPath.Required(request.Description, "description", nameof(request));
            var httpRequest = MonoRequest.Post("/owo/v1/fund-requests").WithBody(request);
            return _transport.SendAsync<InitiateOneTimeFundRequestData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateRecurringFundRequestData>> InitiateRecurringFundRequestAsync(
            InitiateRecurringFundRequestRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Phone, "phone", nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            MonoPath.Required(request.Amount, "amount", nameof(request));
            MonoPath.Required(request.Currency, "currency", nameof(request));
            MonoPath.Required(request.Schedule, "schedule", nameof(request));
            MonoPath.Required(request.Description, "description", nameof(request));
            var httpRequest = MonoRequest.Post("/owo/v1/fund-requests").WithBody(request);
            return _transport.SendAsync<InitiateRecurringFundRequestData>(httpRequest, options, cancellationToken);
        }

        // Payments made against a fund request

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsPayment>>> AllFundRequestPaymentsAsync(
            string fundRequestId,
            AllFundRequestPaymentsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/owo/v1/fund-requests/{MonoPath.Segment(fundRequestId, nameof(fundRequestId))}/payments";
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("limit", query?.Limit)
                .WithQuery("offset", query?.Offset);
            return _transport.SendAsync<IReadOnlyList<WhatsAppPaymentsPayment>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<WhatsAppPaymentsPayment>> GetASpecificPaymentDetailAsync(
            string fundRequestId,
            string paymentId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/owo/v1/fund-requests/{MonoPath.Segment(fundRequestId, nameof(fundRequestId))}/payments/{MonoPath.Segment(paymentId, nameof(paymentId))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<WhatsAppPaymentsPayment>(httpRequest, options, cancellationToken);
        }

        // Users

        /// <inheritdoc/>
        public Task<MonoResponse<CheckUserStatusData>> CheckUserStatusAsync(
            CheckUserStatusQuery query,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(query, nameof(query));
            MonoPath.Required(query.Phone, "phone", nameof(query));
            var httpRequest = MonoRequest.Get("/owo/v1/users/status")
                .WithQuery("phone", query.Phone);
            return _transport.SendAsync<CheckUserStatusData>(httpRequest, options, cancellationToken);
        }
    }
}
