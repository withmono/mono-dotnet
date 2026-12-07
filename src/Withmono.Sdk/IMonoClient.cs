using Withmono.Sdk.Connect;
using Withmono.Sdk.Customers;
using Withmono.Sdk.DirectDebit;
using Withmono.Sdk.Disburse;
using Withmono.Sdk.Lookup;
using Withmono.Sdk.Misc;
using Withmono.Sdk.MoneyOperations;
using Withmono.Sdk.Payments;
using Withmono.Sdk.Prove;
using Withmono.Sdk.Telco;
using Withmono.Sdk.WhatsAppPayments;

namespace Withmono.Sdk
{
    /// <summary>
    /// The Mono API, grouped by resource as in the API reference (https://docs.mono.co/api).
    /// Implemented by <see cref="MonoClient"/>; depend on this interface to substitute the client in tests.
    /// </summary>
    public interface IMonoClient
    {
        /// <inheritdoc cref="ICustomersResource"/>
        ICustomersResource Customers { get; }

        /// <inheritdoc cref="IConnectResource"/>
        IConnectResource Connect { get; }

        /// <inheritdoc cref="IPaymentsResource"/>
        IPaymentsResource Payments { get; }

        /// <inheritdoc cref="IDirectDebitResource"/>
        IDirectDebitResource DirectDebit { get; }

        /// <inheritdoc cref="IDisburseResource"/>
        IDisburseResource Disburse { get; }

        /// <inheritdoc cref="IMoneyOperationsResource"/>
        IMoneyOperationsResource MoneyOperations { get; }

        /// <inheritdoc cref="ILookupResource"/>
        ILookupResource Lookup { get; }

        /// <inheritdoc cref="IProveResource"/>
        IProveResource Prove { get; }

        /// <inheritdoc cref="ITelcoResource"/>
        ITelcoResource Telco { get; }

        /// <inheritdoc cref="IWhatsAppPaymentsResource"/>
        IWhatsAppPaymentsResource WhatsAppPayments { get; }

        /// <inheritdoc cref="IMiscResource"/>
        IMiscResource Misc { get; }
    }
}
