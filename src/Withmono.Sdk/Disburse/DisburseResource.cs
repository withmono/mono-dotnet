using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Disburse;

namespace Withmono.Sdk.Disburse
{
    /// <inheritdoc cref="IDisburseResource"/>
    public sealed class DisburseResource : IDisburseResource
    {
        private const string SourceAccountsPath = "/v3/payments/disburse/source-accounts";
        private const string DisbursementsPath = "/v3/payments/disburse/disbursements";

        private readonly IMonoTransport _transport;

        internal DisburseResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        // Source accounts

        /// <inheritdoc/>
        public Task<MonoResponse<CreateSourceAccountData>> CreateSourceAccountAsync(
            CreateSourceAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.App, "app", nameof(request));
            MonoPath.Required(request.AccountNumber, "account_number", nameof(request));
            MonoPath.Required(request.BankCode, "bank_code", nameof(request));
            MonoPath.Required(request.Email, "email", nameof(request));
            var httpRequest = MonoRequest.Post(SourceAccountsPath).WithBody(request);
            return _transport.SendAsync<CreateSourceAccountData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchAllSourceAccountsData>> FetchAllSourceAccountsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get(SourceAccountsPath);
            return _transport.SendAsync<FetchAllSourceAccountsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchSourceAccountData>> FetchSourceAccountAsync(
            string accountId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{SourceAccountsPath}/{MonoPath.Segment(accountId, nameof(accountId))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<FetchSourceAccountData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<UpdateSourceAccountData>> UpdateSourceAccountAsync(
            string accountId,
            UpdateSourceAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Action, "action", nameof(request));
            var path = $"{SourceAccountsPath}/{MonoPath.Segment(accountId, nameof(accountId))}/status";
            var httpRequest = MonoRequest.Put(path).WithBody(request);
            return _transport.SendAsync<UpdateSourceAccountData>(httpRequest, options, cancellationToken);
        }

        // Disbursement batches
        // Instant and scheduled disbursements share POST .../disbursements; the request DTO carries the "type".

        /// <inheritdoc/>
        public Task<MonoResponse<CreateInstantDisbursementData>> CreateInstantDisbursementAsync(
            CreateInstantDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            MonoPath.Required(request.Source, "source", nameof(request));
            MonoPath.Required(request.Account, "account", nameof(request));
            MonoPath.Required(request.TotalAmount, "total_amount", nameof(request));
            MonoPath.Required(request.Distribution, "distribution", nameof(request));
            var httpRequest = MonoRequest.Post(DisbursementsPath).WithBody(request);
            return _transport.SendAsync<CreateInstantDisbursementData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateScheduledDisbursementData>> CreateScheduledDisbursementAsync(
            CreateScheduledDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            MonoPath.Required(request.Source, "source", nameof(request));
            MonoPath.Required(request.Account, "account", nameof(request));
            MonoPath.Required(request.TotalAmount, "total_amount", nameof(request));
            var httpRequest = MonoRequest.Post(DisbursementsPath).WithBody(request);
            return _transport.SendAsync<CreateScheduledDisbursementData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchAllDisbursementsData>> FetchAllDisbursementsAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get(DisbursementsPath);
            return _transport.SendAsync<FetchAllDisbursementsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchADisbursementData>> FetchADisbursementAsync(
            string batchId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{DisbursementsPath}/{MonoPath.Segment(batchId, nameof(batchId))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<FetchADisbursementData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<TransitionDisbursementData>> TransitionDisbursementAsync(
            string batchId,
            TransitionDisbursementRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Action, "action", nameof(request));
            var path = $"{DisbursementsPath}/{MonoPath.Segment(batchId, nameof(batchId))}/transition";
            var httpRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<TransitionDisbursementData>(httpRequest, options, cancellationToken);
        }

        // Distributions within a batch

        /// <inheritdoc/>
        public Task<MonoResponse<AddDistributionsToBatchData>> AddDistributionsToBatchAsync(
            string batchId,
            AddDistributionsToBatchRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Distribution, "distribution", nameof(request));
            var path = $"{DisbursementsPath}/{MonoPath.Segment(batchId, nameof(batchId))}/distributions";
            var httpRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<AddDistributionsToBatchData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchAllDistributionsInBatchData>> FetchAllDistributionsInBatchAsync(
            string batchId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{DisbursementsPath}/{MonoPath.Segment(batchId, nameof(batchId))}/distributions";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<FetchAllDistributionsInBatchData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<FetchASingleDistributionData>> FetchASingleDistributionAsync(
            string batchId,
            string distributionId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = DistributionPath(batchId, distributionId);
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<FetchASingleDistributionData>(httpRequest, options, cancellationToken);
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
            var path = DistributionPath(batchId, distributionId);
            var httpRequest = MonoRequest.Patch(path).WithBody(request);
            return _transport.SendAsync<UpdateDistributionInBatchData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> DeleteDistributionInBatchAsync(
            string batchId,
            string distributionId,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = DistributionPath(batchId, distributionId);
            var httpRequest = MonoRequest.Delete(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <summary>
        /// <c>/v3/payments/disburse/disbursements/{batch_id}/distributions/{distribution_id}</c>, shared by the
        /// fetch, update and delete operations on a single distribution. Validates <paramref name="batchId"/>
        /// first, then <paramref name="distributionId"/>.
        /// </summary>
        private static string DistributionPath(string batchId, string distributionId)
        {
            return $"{DisbursementsPath}/{MonoPath.Segment(batchId, nameof(batchId))}/distributions/{MonoPath.Segment(distributionId, nameof(distributionId))}";
        }
    }
}
