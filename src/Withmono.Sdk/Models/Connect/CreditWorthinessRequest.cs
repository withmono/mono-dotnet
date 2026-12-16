using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of a Credit Worthiness request (<see cref="Withmono.Sdk.Connect.IConnectAccountsResource.CreditWorthinessAsync"/>).
    /// </summary>
    public sealed class CreditWorthinessRequest : MonoModel
    {
        /// <summary>Required. The user's bank verification number (BVN).</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>Required. The principal amount being given to the user, in kobo.</summary>
        [JsonProperty("principal")]
        public decimal? Principal { get; set; }

        /// <summary>Required. The interest rate, e.g. <c>5</c>.</summary>
        [JsonProperty("interest_rate")]
        public decimal? InterestRate { get; set; }

        /// <summary>Required. The term in months, e.g. <c>12</c>.</summary>
        [JsonProperty("term")]
        public decimal? Term { get; set; }

        /// <summary>Required. Whether Mono includes the user's credit bureau history in the calculation.</summary>
        [JsonProperty("run_credit_check")]
        public bool? RunCreditCheck { get; set; }

        /// <summary>Optional custom credit history records of existing loans.</summary>
        [JsonProperty("existing_loans")]
        public IList<CreditWorthinessExistingLoan>? ExistingLoans { get; set; }
    }
}
