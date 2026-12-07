namespace Withmono.Sdk.Connect
{
    /// <summary>
    /// Mono Connect (financial data). Operations are grouped into sub-resources.
    /// </summary>
    public interface IConnectResource
    {
        /// <inheritdoc cref="IConnectAuthResource"/>
        IConnectAuthResource Auth { get; }

        /// <inheritdoc cref="IConnectAccountsResource"/>
        IConnectAccountsResource Accounts { get; }

        /// <inheritdoc cref="IConnectTransactionsResource"/>
        IConnectTransactionsResource Transactions { get; }

        /// <inheritdoc cref="IConnectStatementsResource"/>
        IConnectStatementsResource Statements { get; }

        /// <inheritdoc cref="IConnectEnrichmentResource"/>
        IConnectEnrichmentResource Enrichment { get; }

        /// <inheritdoc cref="IConnectInvestmentsResource"/>
        IConnectInvestmentsResource Investments { get; }

        /// <inheritdoc cref="IConnectPartnersResource"/>
        IConnectPartnersResource Partners { get; }
    }
}
