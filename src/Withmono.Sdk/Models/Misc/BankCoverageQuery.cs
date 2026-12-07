namespace Withmono.Sdk.Models.Misc
{
    /// <summary>
    /// Query parameters of Bank Coverage (<see cref="Withmono.Sdk.Misc.IMiscResource.BankCoverageAsync"/>).
    /// </summary>
    public sealed class BankCoverageQuery
    {
        /// <summary>The banking type: <c>personal_banking</c>, <c>payment_gateway</c>, <c>mobile_banking</c> or <c>business_banking</c> (<c>type</c>).</summary>
        public string? Type { get; set; }

        /// <summary>The country: <c>ng</c>, <c>ke</c>, <c>gh</c> or <c>sa</c> (<c>country</c>).</summary>
        public string? Country { get; set; }

        /// <summary>The product scope: <c>financial_data</c>, <c>onetime-debit</c> or <c>recurring-debit</c> (<c>scope</c>).</summary>
        public string? Scope { get; set; }

        /// <summary>The authentication method: <c>internet_banking</c>, <c>mobile_banking</c>, <c>account_number</c>, <c>pwa</c>, <c>equity_online</c>, <c>providus_ibs</c> or <c>primus_plus</c> (<c>auth_method</c>).</summary>
        public string? AuthMethod { get; set; }
    }
}
