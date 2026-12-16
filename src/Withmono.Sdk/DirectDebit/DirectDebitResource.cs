using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Withmono.Sdk.Http;
using Withmono.Sdk.Models.DirectDebit;

namespace Withmono.Sdk.DirectDebit
{
    /// <inheritdoc cref="IDirectDebitResource"/>
    public sealed class DirectDebitResource : IDirectDebitResource
    {
        // Base path of every mandate operation except Get Banks, Initiate Mandate Authorisation and
        // Retrieve Biometric Verification Data.
        private const string MandatesPath = "/v3/payments/mandates";

        private readonly IMonoTransport _transport;

        internal DirectDebitResource(IMonoTransport transport)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        /// <inheritdoc/>
        public Task<MonoResponse<BalanceInquiryData>> BalanceInquiryAsync(
            string id,
            BalanceInquiryQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/balance-inquiry";
            var httpRequest = MonoRequest.Get(path)
                .WithQuery("amount", query?.Amount);
            return _transport.SendAsync<BalanceInquiryData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<DebitAccountData>> DebitAccountAsync(
            string id,
            DebitAccountRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/debit";
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.Amount, "amount", nameof(request));
            MonoPath.Required(request.Reference, "reference", nameof(request));
            MonoPath.Required(request.Narration, "narration", nameof(request));
            var httpRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<DebitAccountData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<RetrieveAllDebitsItem>>> RetrieveAllDebitsAsync(
            RetrieveAllDebitsQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get($"{MandatesPath}/debits")
                .WithQuery("status", query?.Status)
                .WithQuery("start_date", query?.StartDate)
                .WithQuery("end_date", query?.EndDate);
            return _transport.SendAsync<IReadOnlyList<RetrieveAllDebitsItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveADebitData>> RetrieveADebitAsync(
            string id,
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/debits/{MonoPath.Segment(reference, nameof(reference))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<RetrieveADebitData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<FetchAllDebitsForAMandateItem>>> FetchAllDebitsForAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/debits";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<IReadOnlyList<FetchAllDebitsForAMandateItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> CancelAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/cancel";
            var httpRequest = MonoRequest.Patch(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        // Create a Mandate has two overloads, one per documented debit type (variable and fixed). Both POST to
        // the mandates path; the request DTO carries the "debit_type".

        /// <inheritdoc/>
        public Task<MonoResponse<CreateAMandateData>> CreateAMandateAsync(
            CreateAMandateVariableRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            RequireCreateFields(request.Customer, request.MandateType, request.DebitType, request.Amount, request.Reference,
                request.Description, request.StartDate, request.EndDate);
            CheckCreateAMandate(request, request.DebitType, null, null, null, null, null, null, request.AccountNumber, request.BankCode);
            return PostAsync<CreateAMandateData>(MandatesPath, request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<CreateAMandateData>> CreateAMandateAsync(
            CreateAMandateFixedRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            RequireCreateFields(request.Customer, request.MandateType, request.DebitType, request.Amount, request.Reference,
                request.Description, request.StartDate, request.EndDate);
            CheckCreateAMandate(
                request, request.DebitType, request.Frequency, request.Interval, request.RetrialFrequency,
                request.GracePeriod, request.MinimumDue, request.Account, request.AccountNumber, request.BankCode);
            return PostAsync<CreateAMandateData>(MandatesPath, request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<IReadOnlyList<GetAllMandatesItem>>> GetAllMandatesAsync(
            GetAllMandatesQuery? query = null,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.Required(query?.Limit, "limit", nameof(query));
            MonoPath.Required(query?.Page, "page", nameof(query));
            var httpRequest = MonoRequest.Get(MandatesPath)
                .WithQuery("limit", query?.Limit)
                .WithQuery("page", query?.Page)
                .WithQuery("from", query?.From)
                .WithQuery("to", query?.To);
            return _transport.SendAsync<IReadOnlyList<GetAllMandatesItem>>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<GetBanksData>> GetBanksAsync(
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var httpRequest = MonoRequest.Get("/v3/banks/list");
            return _transport.SendAsync<GetBanksData>(httpRequest, options, cancellationToken);
        }

        // Initiate Mandate Authorisation has two overloads, one per debit type, on the Payments initiate route
        // (/v2/payments/initiate). The request DTOs carry "type", "method" and "debit_type".

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateMandateAuthorisationData>> InitiateMandateAuthorisationAsync(
            InitiateMandateAuthorisationVariableRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            RequireInitiateFields(request.Amount, request.Description, request.Reference, request.Customer, request.MandateType,
                request.DebitType, request.StartDate, request.EndDate);
            CheckInitiateMandateAuthorisation(request, request.DebitType, null, null, null, null, null, null, null);
            return PostAsync<InitiateMandateAuthorisationData>("/v2/payments/initiate", request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<InitiateMandateAuthorisationData>> InitiateMandateAuthorisationAsync(
            InitiateMandateAuthorisationFixedRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            MonoPath.NotNull(request, nameof(request));
            RequireInitiateFields(request.Amount, request.Description, request.Reference, request.Customer, request.MandateType,
                request.DebitType, request.StartDate, request.EndDate);
            CheckInitiateMandateAuthorisation(
                request, request.DebitType, request.Frequency, request.Interval, request.RetrialFrequency,
                request.InitialDebitDate, request.InitialDebitAmount, request.GracePeriod, request.MinimumDue);
            return PostAsync<InitiateMandateAuthorisationData>("/v2/payments/initiate", request, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> PauseAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/pause";
            var httpRequest = MonoRequest.Patch(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> ReinstateAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/reinstate";
            var httpRequest = MonoRequest.Patch(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        // Retrieve a Mandate and Retrieve a Mandate via Reference share GET /v3/payments/mandates/{id}: the
        // path segment is either the mandate id or the mandate reference.

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveAMandateData>> RetrieveAMandateAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<RetrieveAMandateData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<RetrieveAMandateViaReferenceData>> RetrieveAMandateViaReferenceAsync(
            string reference,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(reference, nameof(reference))}";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<RetrieveAMandateViaReferenceData>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> RetrieveBiometricVerificationDataAsync(
            string id,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            // Unlike the other mandate routes, this path has no "/payments".
            var path = $"/v3/mandates/{MonoPath.Segment(id, nameof(id))}/verification_data";
            var httpRequest = MonoRequest.Get(path);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<MonoResponse<JToken>> TogglePartialSweepAsync(
            string id,
            TogglePartialSweepRequest request,
            RequestOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            var path = $"{MandatesPath}/{MonoPath.Segment(id, nameof(id))}/partial-sweep/toggle";
            MonoPath.NotNull(request, nameof(request));
            MonoPath.Required(request.AllowPartialSweep, "allow_partial_sweep", nameof(request));
            var httpRequest = MonoRequest.Patch(path).WithBody(request);
            return _transport.SendAsync<JToken>(httpRequest, options, cancellationToken);
        }

        /// <summary>
        /// Sends a JSON <c>POST</c> for the operations whose only argument is a request DTO (the mandate
        /// creation and authorisation overloads). <paramref name="request"/> must not be null; the request is
        /// sent exactly once and never retried, because these operations create mandates.
        /// </summary>
        private Task<MonoResponse<TData>> PostAsync<TData>(
            string path,
            MonoModel request,
            RequestOptions? options,
            CancellationToken cancellationToken)
        {
            MonoPath.NotNull(request, nameof(request));
            var httpRequest = MonoRequest.Post(path).WithBody(request);
            return _transport.SendAsync<TData>(httpRequest, options, cancellationToken);
        }

        // Always-required fields of Create a Mandate, in Python's parameter order.
        private static void RequireCreateFields(
            object? customer, object? mandateType, object? debitType, object? amount, object? reference,
            object? description, object? startDate, object? endDate)
        {
            MonoPath.Required(customer, "customer", "request");
            MonoPath.Required(mandateType, "mandate_type", "request");
            MonoPath.Required(debitType, "debit_type", "request");
            MonoPath.Required(amount, "amount", "request");
            MonoPath.Required(reference, "reference", "request");
            MonoPath.Required(description, "description", "request");
            MonoPath.Required(startDate, "start_date", "request");
            MonoPath.Required(endDate, "end_date", "request");
        }

        // Always-required fields of Initiate Mandate Authorisation, in Python's parameter order.
        private static void RequireInitiateFields(
            object? amount, object? description, object? reference, object? customer, object? mandateType,
            object? debitType, object? startDate, object? endDate)
        {
            MonoPath.Required(amount, "amount", "request");
            MonoPath.Required(description, "description", "request");
            MonoPath.Required(reference, "reference", "request");
            MonoPath.Required(customer, "customer", "request");
            MonoPath.Required(mandateType, "mandate_type", "request");
            MonoPath.Required(debitType, "debit_type", "request");
            MonoPath.Required(startDate, "start_date", "request");
            MonoPath.Required(endDate, "end_date", "request");
        }

        // Python's require_fields: a field counts as given when its property is not null, or when the caller put
        // its wire name in AdditionalProperties (any value, JSON null included), like Python's options["body"].
        private static bool IsGiven(MonoModel request, string wireName, object? value) =>
            value != null || (request.AdditionalProperties != null && request.AdditionalProperties.ContainsKey(wireName));

        private static bool IsCustomFrequency(string? frequency) =>
            frequency == "days" || frequency == "weeks" || frequency == "months";

        // Throws one ArgumentException naming every missing field: "<operation> is missing a, b (required when x); c (required when y)".
        private static void RequireWhen(
            string operation,
            MonoModel request,
            List<(string Condition, (string WireName, object? Value)[] Fields)> rules)
        {
            var problems = new List<string>();
            foreach (var (condition, fields) in rules)
            {
                var missing = new List<string>();
                foreach (var (wireName, value) in fields)
                {
                    if (!IsGiven(request, wireName, value))
                    {
                        missing.Add(wireName);
                    }
                }

                if (missing.Count > 0)
                {
                    problems.Add($"{string.Join(", ", missing)} (required when {condition})");
                }
            }

            if (problems.Count > 0)
            {
                throw new ArgumentException($"{operation} is missing {string.Join("; ", problems)}", nameof(request));
            }
        }

        private static void CheckCreateAMandate(
            MonoModel request, string? debitType, string? frequency, object? interval, object? retrialFrequency,
            object? gracePeriod, object? minimumDue, string? account, string? accountNumber, string? bankCode)
        {
            var rules = new List<(string Condition, (string WireName, object? Value)[] Fields)>();
            var bankDetails = new (string WireName, object? Value)[] { ("account_number", accountNumber), ("bank_code", bankCode) };
            if (debitType == "fixed")
            {
                rules.Add(("debit_type is \"fixed\"", new (string WireName, object? Value)[]
                {
                    ("frequency", frequency),
                    ("retrial_frequency", retrialFrequency),
                    ("grace_period", gracePeriod),
                    ("minimum_due", minimumDue),
                }));
                if (IsCustomFrequency(frequency))
                {
                    rules.Add(($"frequency is \"{frequency}\"", new (string WireName, object? Value)[] { ("interval", interval) }));
                }

                if (!IsGiven(request, "account", account))
                {
                    rules.Add(("account is not given", bankDetails));
                }
            }
            else if (debitType == "variable")
            {
                rules.Add(("debit_type is \"variable\"", bankDetails));
            }

            RequireWhen("create_a_mandate", request, rules);
        }

        private static void CheckInitiateMandateAuthorisation(
            MonoModel request, string? debitType, string? frequency, object? interval, object? retrialFrequency,
            object? initialDebitDate, object? initialDebitAmount, object? gracePeriod, object? minimumDue)
        {
            var rules = new List<(string Condition, (string WireName, object? Value)[] Fields)>();
            if (debitType == "fixed")
            {
                rules.Add(("debit_type is \"fixed\"", new (string WireName, object? Value)[]
                {
                    ("frequency", frequency),
                    ("retrial_frequency", retrialFrequency),
                    ("initial_debit_date", initialDebitDate),
                    ("initial_debit_amount", initialDebitAmount),
                    ("grace_period", gracePeriod),
                    ("minimum_due", minimumDue),
                }));
                if (IsCustomFrequency(frequency))
                {
                    rules.Add(($"frequency is \"{frequency}\"", new (string WireName, object? Value)[] { ("interval", interval) }));
                }
            }

            RequireWhen("initiate_mandate_authorisation", request, rules);
        }
    }
}
