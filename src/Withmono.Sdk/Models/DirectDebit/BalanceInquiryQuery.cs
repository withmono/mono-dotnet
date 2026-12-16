namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// Query parameters of Balance Inquiry (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.BalanceInquiryAsync"/>).
    /// </summary>
    public sealed class BalanceInquiryQuery
    {
        /// <summary><c>amount</c>: the amount to verify for debit, in kobo. When set, Mono runs a sufficient-funds check
        /// (<c>has_sufficient_balance</c>); when omitted, Mono returns the current balance (<c>account_balance</c>).
        /// The two checks are billed differently. Whole kobo (NGN 1 = 100 kobo).</summary>
        public long? Amount { get; set; }
    }
}
