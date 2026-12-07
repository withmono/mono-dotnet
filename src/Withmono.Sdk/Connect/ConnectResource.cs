using System;
using Withmono.Sdk.Http;

namespace Withmono.Sdk.Connect
{
    /// <inheritdoc cref="IConnectResource"/>
    public sealed class ConnectResource : IConnectResource
    {
        internal ConnectResource(IMonoTransport transport)
        {
            if (transport == null)
            {
                throw new ArgumentNullException(nameof(transport));
            }

            Auth = new ConnectAuthResource(transport);
            Accounts = new ConnectAccountsResource(transport);
            Transactions = new ConnectTransactionsResource(transport);
            Statements = new ConnectStatementsResource(transport);
            Enrichment = new ConnectEnrichmentResource(transport);
            Investments = new ConnectInvestmentsResource(transport);
            Partners = new ConnectPartnersResource(transport);
        }

        /// <inheritdoc/>
        public IConnectAuthResource Auth { get; }

        /// <inheritdoc/>
        public IConnectAccountsResource Accounts { get; }

        /// <inheritdoc/>
        public IConnectTransactionsResource Transactions { get; }

        /// <inheritdoc/>
        public IConnectStatementsResource Statements { get; }

        /// <inheritdoc/>
        public IConnectEnrichmentResource Enrichment { get; }

        /// <inheritdoc/>
        public IConnectInvestmentsResource Investments { get; }

        /// <inheritdoc/>
        public IConnectPartnersResource Partners { get; }
    }
}
