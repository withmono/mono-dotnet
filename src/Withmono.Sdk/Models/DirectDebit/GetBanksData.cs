using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The <c>data</c> of a Get Banks response (<see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource.GetBanksAsync"/>).
    /// </summary>
    public sealed class GetBanksData : MonoModel
    {
        [JsonProperty("banks")]
        public IReadOnlyList<GetBanksBank>? Banks { get; set; }
    }
}
