using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Payments;

namespace Withmono.Sdk.Payments
{
    /// <inheritdoc cref="IPaymentsResource"/>
    public sealed class PaymentsResource : IPaymentsResource
    {
        private readonly IMonoTransport _transport;

        internal PaymentsResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateOnetimePaymentData>> InitiateOnetimePaymentAsync(
            InitiateOnetimePaymentRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Amount, "amount", nameof(request));
            MonoPath.Required(request.Description, "description", nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            var httpRequest = MonoRequest.Post("/v2/payments/initiate").WithBody(request);
            return _transport.SendAsync<InitiateOnetimePaymentData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<VerifyPaymentStatusData>> VerifyPaymentStatusAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/payments/verify/{MonoPath.Segment(reference, nameof(reference))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<VerifyPaymentStatusData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchAllPaymentsData>> FetchAllPaymentsAsync(
            FetchAllPaymentsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v2/payments/transactions")
                .WithQuery("limit", query?.Limit)
                .WithQuery("page", query?.Page)
                .WithQuery("start", query?.Start)
                .WithQuery("end", query?.End)
                .WithQuery("status", query?.Status)
                .WithQuery("account", query?.Account)
                .WithQuery("customer", query?.Customer);
            return _transport.SendAsync<FetchAllPaymentsData>(httpRequest, options, cancellationToken);
        }
    }
}
