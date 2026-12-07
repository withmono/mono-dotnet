using System;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Disburse;
using Newtonsoft.Json.Linq;

namespace Withmono.Sdk.Disburse
{
    /// <inheritdoc cref="IDisburseResource"/>
    public sealed class DisburseResource : IDisburseResource
    {
        private readonly IMonoTransport _transport;

        internal DisburseResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateSourceAccountData>> CreateSourceAccountAsync(
            CreateSourceAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v3/payments/disburse/source-accounts").WithBody(request);
            return _transport.SendAsync<CreateSourceAccountData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchAllSourceAccountsData>> FetchAllSourceAccountsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get("/v3/payments/disburse/source-accounts");
            return _transport.SendAsync<FetchAllSourceAccountsData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchSourceAccountData>> FetchSourceAccountAsync(
            string accountId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v3/payments/disburse/source-accounts/{MonoPath.Segment(accountId, nameof(accountId))}");
            return _transport.SendAsync<FetchSourceAccountData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<UpdateSourceAccountData>> UpdateSourceAccountAsync(
            string accountId,
            UpdateSourceAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Put($"/v3/payments/disburse/source-accounts/{MonoPath.Segment(accountId, nameof(accountId))}/status").WithBody(request);
            return _transport.SendAsync<UpdateSourceAccountData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateInstantDisbursementData>> CreateInstantDisbursementAsync(
            CreateInstantDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v3/payments/disburse/disbursements").WithBody(request);
            return _transport.SendAsync<CreateInstantDisbursementData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateScheduledDisbursementData>> CreateScheduledDisbursementAsync(
            CreateScheduledDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post("/v3/payments/disburse/disbursements").WithBody(request);
            return _transport.SendAsync<CreateScheduledDisbursementData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchAllDisbursementsData>> FetchAllDisbursementsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get("/v3/payments/disburse/disbursements");
            return _transport.SendAsync<FetchAllDisbursementsData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchADisbursementData>> FetchADisbursementAsync(
            string batchId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v3/payments/disburse/disbursements/{MonoPath.Segment(batchId, nameof(batchId))}");
            return _transport.SendAsync<FetchADisbursementData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TransitionDisbursementData>> TransitionDisbursementAsync(
            string batchId,
            TransitionDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post($"/v3/payments/disburse/disbursements/{MonoPath.Segment(batchId, nameof(batchId))}/transition").WithBody(request);
            return _transport.SendAsync<TransitionDisbursementData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AddDistributionsToBatchData>> AddDistributionsToBatchAsync(
            string batchId,
            AddDistributionsToBatchRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post($"/v3/payments/disburse/disbursements/{MonoPath.Segment(batchId, nameof(batchId))}/distributions").WithBody(request);
            return _transport.SendAsync<AddDistributionsToBatchData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchAllDistributionsInBatchData>> FetchAllDistributionsInBatchAsync(
            string batchId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v3/payments/disburse/disbursements/{MonoPath.Segment(batchId, nameof(batchId))}/distributions");
            return _transport.SendAsync<FetchAllDistributionsInBatchData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchASingleDistributionData>> FetchASingleDistributionAsync(
            string batchId,
            string distributionId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v3/payments/disburse/disbursements/{MonoPath.Segment(batchId, nameof(batchId))}/distributions/{MonoPath.Segment(distributionId, nameof(distributionId))}");
            return _transport.SendAsync<FetchASingleDistributionData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<UpdateDistributionInBatchData>> UpdateDistributionInBatchAsync(
            string batchId,
            string distributionId,
            UpdateDistributionInBatchRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Patch($"/v3/payments/disburse/disbursements/{MonoPath.Segment(batchId, nameof(batchId))}/distributions/{MonoPath.Segment(distributionId, nameof(distributionId))}").WithBody(request);
            return _transport.SendAsync<UpdateDistributionInBatchData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> DeleteDistributionInBatchAsync(
            string batchId,
            string distributionId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Delete($"/v3/payments/disburse/disbursements/{MonoPath.Segment(batchId, nameof(batchId))}/distributions/{MonoPath.Segment(distributionId, nameof(distributionId))}");
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }
    }
}
