using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>result</c> of a detailed screening result. <see cref="Subject"/>, <see cref="Positions"/> and
    /// <see cref="Education"/> are shown for individuals, <see cref="Entity"/> for entities.
    /// </summary>
    public sealed class GetScreeningResultDetails : MonoModel
    {
        [JsonProperty("subject")]
        public GetScreeningResultSubject? Subject { get; set; }

        [JsonProperty("entity")]
        public GetScreeningResultEntity? Entity { get; set; }

        [JsonProperty("positions")]
        public IReadOnlyList<GetScreeningResultPosition>? Positions { get; set; }

        [JsonProperty("education")]
        public IReadOnlyList<string>? Education { get; set; }

        [JsonProperty("source")]
        public GetScreeningResultSource? Source { get; set; }
    }
}
