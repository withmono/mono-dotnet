using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.WhatsAppPayments;
using Newtonsoft.Json.Linq;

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

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsBeneficiary>>> GetAllBeneficiariesAsync(
            GetAllBeneficiariesQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/owo/v1/beneficiaries")
                .WithQuery("phone", query?.Phone)
                .WithQuery("limit", query?.Limit)
                .WithQuery("offset", query?.Offset);
            return _transport.SendAsync<IReadOnlyList<WhatsAppPaymentsBeneficiary>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<WhatsAppPaymentsBeneficiary>> GetBeneficiaryAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/owo/v1/beneficiaries/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<WhatsAppPaymentsBeneficiary>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<LinkData>> LinkAsync(
            LinkRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/owo/v1/beneficiaries/link").WithBody(request);
            return _transport.SendAsync<LinkData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> UnlinkAsync(
            UnlinkRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/owo/v1/beneficiaries/unlink").WithBody(request);
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsFundRequest>>> AllFundRequestsAsync(
            AllFundRequestsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/owo/v1/fund-requests")
                .WithQuery("limit", query?.Limit)
                .WithQuery("phone", query?.Phone)
                .WithQuery("offset", query?.Offset);
            return _transport.SendAsync<IReadOnlyList<WhatsAppPaymentsFundRequest>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<WhatsAppPaymentsFundRequest>> GetFundingRequestByIdAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get($"/owo/v1/fund-requests/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<WhatsAppPaymentsFundRequest>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateOneTimeFundRequestData>> InitiateOneTimeFundRequestAsync(
            InitiateOneTimeFundRequestRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/owo/v1/fund-requests").WithBody(request);
            return _transport.SendAsync<InitiateOneTimeFundRequestData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateRecurringFundRequestData>> InitiateRecurringFundRequestAsync(
            InitiateRecurringFundRequestRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/owo/v1/fund-requests").WithBody(request);
            return _transport.SendAsync<InitiateRecurringFundRequestData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<WhatsAppPaymentsPayment>>> AllFundRequestPaymentsAsync(
            string fundRequestId,
            AllFundRequestPaymentsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest
                .Get($"/owo/v1/fund-requests/{MonoPath.Segment(fundRequestId, nameof(fundRequestId))}/payments")
                .WithQuery("limit", query?.Limit)
                .WithQuery("offset", query?.Offset);
            return _transport.SendAsync<IReadOnlyList<WhatsAppPaymentsPayment>>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<WhatsAppPaymentsPayment>> GetASpecificPaymentDetailAsync(
            string fundRequestId,
            string paymentId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get(
                $"/owo/v1/fund-requests/{MonoPath.Segment(fundRequestId, nameof(fundRequestId))}/payments/{MonoPath.Segment(paymentId, nameof(paymentId))}");
            return _transport.SendAsync<WhatsAppPaymentsPayment>(request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CheckUserStatusData>> CheckUserStatusAsync(
            CheckUserStatusQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var request = MonoRequest.Get("/owo/v1/users/status").WithQuery("phone", query?.Phone);
            return _transport.SendAsync<CheckUserStatusData>(request, options, cancellationToken);
        }
    }
}
