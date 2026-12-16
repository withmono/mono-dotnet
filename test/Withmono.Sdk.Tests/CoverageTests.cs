using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Withmono.Sdk.Tests
{
    /// <summary>
    /// Pins the SDK's public surface to the 135 documented operations, one method each (two overloads for
    /// <c>CreateAMandateAsync</c> and <c>InitiateMandateAuthorisationAsync</c>). The Http and Path columns
    /// document the mapping; each operation's method and path are proven by its golden-request test.
    /// </summary>
    public class CoverageTests
    {
        private static readonly (string Resource, string Method, string Http, string Path)[] Operations =
        {
            // Customers (8)
            ("Customers", "CreateACustomerIndividualAsync", "POST", "/v2/customers"),
            ("Customers", "DeleteACustomerAsync", "DELETE", "/v2/customers/{id}"),
            ("Customers", "CreateACustomerBusinessAsync", "POST", "/v2/customers"),
            ("Customers", "FetchAllLinkedAccountsAsync", "GET", "/v2/accounts"),
            ("Customers", "GetAllCustomerTransactionsAsync", "GET", "/v2/customers/{id}/transactions"),
            ("Customers", "ListAllCustomersAsync", "GET", "/v2/customers"),
            ("Customers", "RetrieveACustomerAsync", "GET", "/v2/customers/{id}"),
            ("Customers", "UpdateACustomerAsync", "PATCH", "/v2/customers/{id}"),
            // Connect.Auth (3)
            ("Connect.Auth", "ExchangeTokenAsync", "POST", "/v2/accounts/auth"),
            ("Connect.Auth", "InitiateAccountLinkingAsync", "POST", "/v2/accounts/initiate"),
            ("Connect.Auth", "AccountReauthorisationAsync", "POST", "/v2/accounts/initiate"),
            // Connect.Accounts (8)
            ("Connect.Accounts", "IncomeRecordsAsync", "GET", "/v2/accounts/{id}/income-records"),
            ("Connect.Accounts", "CreditWorthinessAsync", "POST", "/v2/accounts/{id}/creditworthiness"),
            ("Connect.Accounts", "UnlinkAsync", "POST", "/v2/accounts/{id}/unlink"),
            ("Connect.Accounts", "AccountBalanceAsync", "GET", "/v2/accounts/{id}/balance"),
            ("Connect.Accounts", "AccountDetailsAsync", "GET", "/v2/accounts/{id}"),
            ("Connect.Accounts", "GetCustomerAccountsAsync", "GET", "/v2/accounts"),
            ("Connect.Accounts", "AccountIdentityAsync", "GET", "/v2/accounts/{id}/identity"),
            ("Connect.Accounts", "IncomeAsync", "GET", "/v2/accounts/{id}/income"),
            // Connect.Transactions (3)
            ("Connect.Transactions", "TransactionsAsync", "GET", "/v2/accounts/{id}/transactions"),
            ("Connect.Transactions", "CreditsAsync", "GET", "/v2/accounts/{id}/credits"),
            ("Connect.Transactions", "DebitsAsync", "GET", "/v2/accounts/{id}/debits"),
            // Connect.Statements (2)
            ("Connect.Statements", "StatementsAsync", "GET", "/v2/accounts/{id}/statement"),
            ("Connect.Statements", "PollPdfStatusAsync", "GET", "/v2/accounts/{id}/statement/jobs/{jobId}"),
            // Connect.Enrichment (7)
            ("Connect.Enrichment", "TransactionCategorisationUploadAsync", "POST", "/v2/enrichments/transaction-categorisation"),
            ("Connect.Enrichment", "TransactionMetadataUploadAsync", "POST", "/v2/enrichments/transaction-metadata"),
            ("Connect.Enrichment", "EnrichmentRecordsAsync", "GET", "/v2/enrichments/record/{jobId}"),
            ("Connect.Enrichment", "JobTrackerAsync", "GET", "/v2/accounts/jobs/{id}"),
            ("Connect.Enrichment", "StatementInsightsAsync", "GET", "/v2/accounts/{id}/statement/insights"),
            ("Connect.Enrichment", "TransactionCategorisationAsync", "POST", "/v2/accounts/{id}/transactions/categorise"),
            ("Connect.Enrichment", "TransactionMetadataAsync", "POST", "/v2/accounts/{id}/transactions/metadata"),
            // Connect.Investments (2)
            ("Connect.Investments", "AssetsAsync", "GET", "/v2/accounts/{id}/assets"),
            ("Connect.Investments", "EarningsAsync", "GET", "/v2/accounts/{id}/earnings"),
            // Connect.Partners (6)
            ("Connect.Partners", "CreateAccountLinkingSessionAsync", "POST", "/v2/connect/session"),
            ("Connect.Partners", "RetrieveSandboxCredentialsAsync", "GET", "/v2/connect/sandbox"),
            ("Connect.Partners", "LoginAsync", "POST", "/v2/connect/login"),
            ("Connect.Partners", "CommitSessionAsync", "POST", "/v2/connect/commit"),
            ("Connect.Partners", "ReauthLoginAsync", "POST", "/v2/connect/reauth/login"),
            ("Connect.Partners", "ReauthSessionAsync", "POST", "/v2/connect/reauth/session"),
            // Payments (3)
            ("Payments", "InitiateOnetimePaymentAsync", "POST", "/v2/payments/initiate"),
            ("Payments", "VerifyPaymentStatusAsync", "GET", "/v2/payments/verify/{reference}"),
            ("Payments", "FetchAllPaymentsAsync", "GET", "/v2/payments/transactions"),
            // DirectDebit (16)
            ("DirectDebit", "GetBanksAsync", "GET", "/v3/banks/list"),
            ("DirectDebit", "CreateAMandateAsync", "POST", "/v3/payments/mandates"),
            ("DirectDebit", "BalanceInquiryAsync", "GET", "/v3/payments/mandates/{id}/balance-inquiry"),
            ("DirectDebit", "GetAllMandatesAsync", "GET", "/v3/payments/mandates"),
            ("DirectDebit", "InitiateMandateAuthorisationAsync", "POST", "/v2/payments/initiate"),
            ("DirectDebit", "CancelAMandateAsync", "PATCH", "/v3/payments/mandates/{id}/cancel"),
            ("DirectDebit", "DebitAccountAsync", "POST", "/v3/payments/mandates/{id}/debit"),
            ("DirectDebit", "RetrieveAllDebitsAsync", "GET", "/v3/payments/mandates/debits"),
            ("DirectDebit", "RetrieveADebitAsync", "GET", "/v3/payments/mandates/{id}/debits/{reference}"),
            ("DirectDebit", "FetchAllDebitsForAMandateAsync", "GET", "/v3/payments/mandates/{id}/debits"),
            ("DirectDebit", "PauseAMandateAsync", "PATCH", "/v3/payments/mandates/{id}/pause"),
            ("DirectDebit", "ReinstateAMandateAsync", "PATCH", "/v3/payments/mandates/{id}/reinstate"),
            ("DirectDebit", "RetrieveAMandateAsync", "GET", "/v3/payments/mandates/{id}"),
            ("DirectDebit", "RetrieveAMandateViaReferenceAsync", "GET", "/v3/payments/mandates/{id}"),
            ("DirectDebit", "TogglePartialSweepAsync", "PATCH", "/v3/payments/mandates/{id}/partial-sweep/toggle"),
            ("DirectDebit", "RetrieveBiometricVerificationDataAsync", "GET", "/v3/mandates/{id}/verification_data"),
            // Disburse (14)
            ("Disburse", "FetchAllSourceAccountsAsync", "GET", "/v3/payments/disburse/source-accounts"),
            ("Disburse", "FetchSourceAccountAsync", "GET", "/v3/payments/disburse/source-accounts/{account_id}"),
            ("Disburse", "CreateSourceAccountAsync", "POST", "/v3/payments/disburse/source-accounts"),
            ("Disburse", "CreateScheduledDisbursementAsync", "POST", "/v3/payments/disburse/disbursements"),
            ("Disburse", "FetchAllDistributionsInBatchAsync", "GET", "/v3/payments/disburse/disbursements/{batch_id}/distributions"),
            ("Disburse", "FetchASingleDistributionAsync", "GET", "/v3/payments/disburse/disbursements/{batch_id}/distributions/{distribution_id}"),
            ("Disburse", "UpdateDistributionInBatchAsync", "PATCH", "/v3/payments/disburse/disbursements/{batch_id}/distributions/{distribution_id}"),
            ("Disburse", "TransitionDisbursementAsync", "POST", "/v3/payments/disburse/disbursements/{batch_id}/transition"),
            ("Disburse", "AddDistributionsToBatchAsync", "POST", "/v3/payments/disburse/disbursements/{batch_id}/distributions"),
            ("Disburse", "CreateInstantDisbursementAsync", "POST", "/v3/payments/disburse/disbursements"),
            ("Disburse", "DeleteDistributionInBatchAsync", "DELETE", "/v3/payments/disburse/disbursements/{batch_id}/distributions/{distribution_id}"),
            ("Disburse", "FetchADisbursementAsync", "GET", "/v3/payments/disburse/disbursements/{batch_id}"),
            ("Disburse", "FetchAllDisbursementsAsync", "GET", "/v3/payments/disburse/disbursements"),
            ("Disburse", "UpdateSourceAccountAsync", "PUT", "/v3/payments/disburse/source-accounts/{account_id}/status"),
            // MoneyOperations (5)
            ("MoneyOperations", "PayoutsAsync", "GET", "/v2/payments/payouts"),
            ("MoneyOperations", "CreateASubaccountAsync", "POST", "/v2/payments/payout/sub-account"),
            ("MoneyOperations", "FetchAllSubaccountsAsync", "GET", "/v2/payments/payout/sub-accounts"),
            ("MoneyOperations", "PayoutTransactionsAsync", "GET", "/v2/payments/payout/{payout}/transactions"),
            ("MoneyOperations", "RefundAsync", "POST", "/v2/payments/refund"),
            // Lookup (10)
            ("Lookup", "CreditHistoryAsync", "POST", "/v3/lookup/credit-history/{provider}"),
            ("Lookup", "NinLookupAsync", "POST", "/v3/lookup/nin"),
            ("Lookup", "AccountNumberLookupAsync", "POST", "/v3/lookup/account-number"),
            ("Lookup", "HouseAddressVerificationAsync", "POST", "/v3/lookup/address"),
            ("Lookup", "BanksListingNipAsync", "GET", "/v3/lookup/banks"),
            ("Lookup", "DriversLicenseLookupAsync", "POST", "/v3/lookup/driver_license"),
            ("Lookup", "InternationalPassportLookupAsync", "POST", "/v3/lookup/passport"),
            ("Lookup", "MashupLookupAsync", "POST", "/v3/lookup/mashup"),
            ("Lookup", "TinLookupAsync", "POST", "/v3/lookup/tin"),
            ("Lookup", "PollNinJobAsync", "GET", "/v3/lookup/nin/{jobId}/job"),
            // Lookup.Bvn (4)
            ("Lookup.Bvn", "InitiateBvnLookupAsync", "POST", "/v3/lookup/bvn/initiate"),
            ("Lookup.Bvn", "VerifyBvnOtpAsync", "POST", "/v3/lookup/bvn/verify"),
            ("Lookup.Bvn", "FetchBvnAsync", "POST", "/v3/lookup/bvn"),
            ("Lookup.Bvn", "FetchBvnDetailsAsync", "POST", "/v3/lookup/bvn/details"),
            // Lookup.Cac (9)
            ("Lookup.Cac", "LookupABusinessAsync", "GET", "/v3/lookup/cac"),
            ("Lookup.Cac", "LookupCompanyProfileAsync", "GET", "/v3/lookup/cac/profile/{rcnumber}"),
            ("Lookup.Cac", "LookupTheDirectorsAsync", "GET", "/v3/lookup/cac/company/{id}/directors"),
            ("Lookup.Cac", "LookupASecretaryAsync", "GET", "/v3/lookup/cac/company/{id}/secretary"),
            ("Lookup.Cac", "LookupPersonsWithSignificantControlAsync", "GET", "/v3/lookup/cac/company/{id}/psc"),
            ("Lookup.Cac", "LookupChangeOfNameAsync", "GET", "/v3/lookup/cac/company/{id}/change-of-name"),
            ("Lookup.Cac", "LookupPreviousAddressAsync", "GET", "/v3/lookup/cac/company/{id}/previous-address"),
            ("Lookup.Cac", "CacStatusReportAsync", "GET", "/v3/lookup/cac/company/{id}/status-report"),
            ("Lookup.Cac", "LookupShareholderDetailsAsync", "GET", "/v3/lookup/cac/company/{id}"),
            // Lookup.Phone (3)
            ("Lookup.Phone", "PhoneNumberNinLookupAsync", "POST", "/v3/lookup/phone"),
            ("Lookup.Phone", "InitiatePhoneNumberNinLookupAsync", "POST", "/v3/lookup/phone/initiate"),
            ("Lookup.Phone", "VerifyPhoneNumberNinOtpAsync", "POST", "/v3/lookup/phone/verify"),
            // Lookup.Watchlist (7)
            ("Lookup.Watchlist", "SubmitScreeningAsync", "POST", "/v3/lookup/watchlist"),
            ("Lookup.Watchlist", "GetScreeningReportAsync", "GET", "/v3/lookup/watchlist/{id}/report"),
            ("Lookup.Watchlist", "GetAuditLogAsync", "GET", "/v3/lookup/watchlist/{id}/audit-log"),
            ("Lookup.Watchlist", "StartMonitoringAsync", "POST", "/v3/lookup/watchlist/monitor"),
            ("Lookup.Watchlist", "StopMonitoringAsync", "DELETE", "/v3/lookup/watchlist/monitor/{id}"),
            ("Lookup.Watchlist", "BatchScreeningAsync", "POST", "/v3/lookup/watchlist/batch"),
            ("Lookup.Watchlist", "GetScreeningResultAsync", "GET", "/v3/lookup/watchlist/{id}"),
            // Prove (6)
            ("Prove", "InitiateProveAsync", "POST", "/v1/prove/initiate"),
            ("Prove", "FetchCustomerDetailsAsync", "GET", "/v1/prove/customers/:reference"),
            ("Prove", "BlacklistCustomerAsync", "POST", "/v1/prove/customers/blacklist"),
            ("Prove", "WhitelistCustomerAsync", "POST", "/v1/prove/customers/whitelist"),
            ("Prove", "FetchAllSharedCustomersDetailsAsync", "GET", "/v1/prove/customers"),
            ("Prove", "RevokeDataAccessAsync", "DELETE", "/v1/prove/customers/:reference"),
            // Telco (7)
            ("Telco", "TelcoLoginAsync", "POST", "/v2/telecom/auth"),
            ("Telco", "TelcoOtpVerificationAsync", "POST", "/v2/telecom/verify"),
            ("Telco", "TelcoTokenExchangeAsync", "POST", "/v2/accounts/auth"),
            ("Telco", "TelcoDetailsAsync", "GET", "/v2/accounts/{id}"),
            ("Telco", "TelcoIdentityAsync", "GET", "/v2/accounts/{id}/identity"),
            ("Telco", "TelcoBalancesAsync", "GET", "/v2/accounts/{id}/balances"),
            ("Telco", "TelcoTransactionsAsync", "GET", "/v2/accounts/{id}/transactions"),
            // WhatsAppPayments (11)
            ("WhatsAppPayments", "GetAllBeneficiariesAsync", "GET", "/owo/v1/beneficiaries"),
            ("WhatsAppPayments", "GetBeneficiaryAsync", "GET", "/owo/v1/beneficiaries/:id"),
            ("WhatsAppPayments", "LinkAsync", "POST", "/owo/v1/beneficiaries/link"),
            ("WhatsAppPayments", "UnlinkAsync", "POST", "/owo/v1/beneficiaries/unlink"),
            ("WhatsAppPayments", "AllFundRequestsAsync", "GET", "/owo/v1/fund-requests"),
            ("WhatsAppPayments", "GetFundingRequestByIdAsync", "GET", "/owo/v1/fund-requests/:id"),
            ("WhatsAppPayments", "InitiateOneTimeFundRequestAsync", "POST", "/owo/v1/fund-requests"),
            ("WhatsAppPayments", "InitiateRecurringFundRequestAsync", "POST", "/owo/v1/fund-requests"),
            ("WhatsAppPayments", "AllFundRequestPaymentsAsync", "GET", "/owo/v1/fund-requests/{fund_request_id}/payments"),
            ("WhatsAppPayments", "GetASpecificPaymentDetailAsync", "GET", "/owo/v1/fund-requests/{fund_request_id}/payments/{payment_id}"),
            ("WhatsAppPayments", "CheckUserStatusAsync", "GET", "/owo/v1/users/status"),
            // Misc (1)
            ("Misc", "BankCoverageAsync", "GET", "/v3/institutions"),
        };

        [Fact]
        public void Lists_135_distinct_operations()
        {
            Operations.Length.ShouldBe(135);

            var duplicates = Operations
                .GroupBy(o => (o.Resource, o.Method))
                .Where(g => g.Count() > 1)
                .Select(g => $"{g.Key.Resource}.{g.Key.Method}")
                .ToList();

            duplicates.ShouldBeEmpty();
        }

        [Fact]
        public void Every_listed_operation_exists_with_options_last()
        {
            var problems = new List<string>();

            foreach (var (resource, method, _, _) in Operations)
            {
                var name = $"{resource}.{method}";
                var type = ResolveResource(resource);
                if (type == null)
                {
                    problems.Add($"{name}: resource not found");
                    continue;
                }

                var overloads = type.GetMethods().Where(m => m.Name == method).ToList();
                if (overloads.Count == 0)
                {
                    problems.Add($"{name}: method not found");
                    continue;
                }

                foreach (var overload in overloads)
                {
                    var parameters = overload.GetParameters();
                    if (parameters.Length < 2)
                    {
                        problems.Add($"{name}: fewer than two parameters");
                        continue;
                    }

                    var options = parameters[parameters.Length - 2];
                    if (options.ParameterType != typeof(RequestOptions)
                        || options.Name != "options"
                        || !options.IsOptional
                        || options.DefaultValue != null)
                    {
                        problems.Add($"{name}: second-to-last parameter is not 'RequestOptions? options = null'");
                    }

                    var cancellation = parameters[parameters.Length - 1];
                    if (cancellation.ParameterType != typeof(CancellationToken)
                        || cancellation.Name != "cancellationToken"
                        || !cancellation.IsOptional)
                    {
                        problems.Add($"{name}: last parameter is not an optional 'CancellationToken cancellationToken'");
                    }

                    if (!IsOperationReturnType(overload.ReturnType))
                    {
                        problems.Add($"{name}: returns {overload.ReturnType}, not Task<MonoResponse<T>> or Task<MonoFileResponse>");
                    }
                }
            }

            problems.ShouldBeEmpty();
        }

        [Fact]
        public void No_public_operation_is_missing_from_the_list()
        {
            var found = new HashSet<(string Resource, string Method)>();
            Collect(typeof(IMonoClient), null, found);

            var listed = new HashSet<(string Resource, string Method)>(Operations.Select(o => (o.Resource, o.Method)));

            found.Except(listed).Select(p => $"{p.Resource}.{p.Method}").OrderBy(n => n, StringComparer.Ordinal)
                .ShouldBeEmpty("public operations missing from the list");
            listed.Except(found).Select(p => $"{p.Resource}.{p.Method}").OrderBy(n => n, StringComparer.Ordinal)
                .ShouldBeEmpty("listed operations missing from the SDK");
        }

        private static Type? ResolveResource(string resource)
        {
            Type? type = typeof(IMonoClient);
            foreach (var segment in resource.Split('.'))
            {
                type = type?.GetProperty(segment)?.PropertyType;
            }

            return type;
        }

        private static bool IsOperationReturnType(Type type)
        {
            if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(Task<>))
            {
                return false;
            }

            var result = type.GetGenericArguments()[0];
            return result == typeof(MonoFileResponse)
                || (result.IsGenericType && result.GetGenericTypeDefinition() == typeof(MonoResponse<>));
        }

        private static void Collect(Type type, string? resource, HashSet<(string Resource, string Method)> found)
        {
            if (resource != null)
            {
                foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (method.Name.EndsWith("Async", StringComparison.Ordinal))
                    {
                        found.Add((resource, method.Name));
                    }
                }
            }

            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var child = property.PropertyType;
                if (child.IsInterface && child.Namespace != null
                    && child.Namespace.StartsWith("Withmono.Sdk", StringComparison.Ordinal))
                {
                    Collect(child, resource == null ? property.Name : $"{resource}.{property.Name}", found);
                }
            }
        }
    }
}
