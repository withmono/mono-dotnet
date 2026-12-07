using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.Connect;
using Newtonsoft.Json.Linq;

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
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/balance");
            return _transport.SendAsync<AccountBalanceData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> CreditWorthinessAsync(
            string id,
            CreditWorthinessRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            var monoRequest = MonoRequest.Post($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/creditworthiness").WithBody(request);
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AccountDetailsData>> AccountDetailsAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}");
            return _transport.SendAsync<AccountDetailsData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<GetCustomerAccountsItem>>> GetCustomerAccountsAsync(
            GetCustomerAccountsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get("/v2/accounts").WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<GetCustomerAccountsItem>>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<AccountIdentityData>> AccountIdentityAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/identity");
            return _transport.SendAsync<AccountIdentityData>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> IncomeAsync(
            string id,
            IncomeQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/income")
                .WithQuery("period", query?.Period);
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<IncomeRecordsItem>>> IncomeRecordsAsync(
            string id,
            IncomeRecordsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Get($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/income-records")
                .WithQuery("page", query?.Page);
            return _transport.SendAsync<IReadOnlyList<IncomeRecordsItem>>(monoRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> UnlinkAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var monoRequest = MonoRequest.Post($"/v2/accounts/{MonoPath.Segment(id, nameof(id))}/unlink");
            return _transport.SendAsync<JToken>(monoRequest, options, cancellationToken);
        }
    }
}
