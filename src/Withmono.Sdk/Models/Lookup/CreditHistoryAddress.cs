using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// One reported address of a Credit History profile (<see cref="CreditHistoryProfile.AddressHistory"/>).
    /// </summary>
    public sealed class CreditHistoryAddress : MonoModel
    {
        /// <summary>The address.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }

        /// <summary>The address type, e.g. <c>Residential</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary>The date the address was reported, as returned by Mono (the documented example uses <c>DD-MM-YYYY</c>).</summary>
        [JsonProperty("date_reported")]
        public string? DateReported { get; set; }
    }
}
