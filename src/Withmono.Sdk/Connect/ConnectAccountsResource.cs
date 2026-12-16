using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectAccountsResource"/>
    public sealed class ConnectAccountsResource : IConnectAccountsResource
    {
        private readonly IMonoTransport _transport;

        internal ConnectAccountsResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AccountBalanceData>> AccountBalanceAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/balance";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<AccountBalanceData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> CreditWorthinessAsync(
            string id,
            CreditWorthinessRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/creditworthiness";
            MonoPath.Required(request.Bvn, "bvn", nameof(request));
            MonoPath.Required(request.Principal, "principal", nameof(request));
            MonoPath.Required(request.InterestRate, "interest_rate", nameof(request));
            MonoPath.Required(request.Term, "term", nameof(request));
            MonoPath.Required(request.RunCreditCheck, "run_credit_check", nameof(request));
            var httpRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AccountDetailsData>> AccountDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<AccountDetailsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<GetCustomerAccountsItem>>> GetCustomerAccountsAsync(
            GetCustomerAccountsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v2/accounts")
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<GetCustomerAccountsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AccountIdentityData>> AccountIdentityAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/identity";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<AccountIdentityData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> IncomeAsync(
            string id,
            IncomeQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/income";
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("period", query?.Period);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IncomeRecordsData>> IncomeRecordsAsync(
            string id,
            IncomeRecordsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/income-records";
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IncomeRecordsData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> UnlinkAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/unlink";
            var httpRequest = MonoRequest.Post(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }
    }
}
