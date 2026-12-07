using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Banks Listing (NIP) response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.BanksListingNipAsync"/>).
    /// </summary>
    public sealed class BanksListingNipData : MonoModel
    {
        /// <summary>The banks supported under NIBSS Instant Payment (NIP).</summary>
        [JsonProperty("banks")]
        public IReadOnlyList<BanksListingNipBank>? Banks { get; set; }
    }
}
