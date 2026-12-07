using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The <c>data</c> of a Statements response
    /// (<see cref="Withmono.Sdk.Connect.IConnectStatementsResource.StatementsAsync"/>), which has two documented
    /// shapes: an array of transactions for the JSON output (<see cref="Transactions"/>) and a PDF job object when
    /// <c>output=pdf</c> was requested (<see cref="Pdf"/>). Exactly one of the two is set.
    /// </summary>
    /// <remarks>
    /// The <c>meta.count</c> of the JSON output is available through <see cref="MonoResponse.Json"/>.
    /// If Mono returns <c>data</c> as an object wrapping a <c>statement</c> array (the shape described by the
    /// statements guide), that array is mapped to <see cref="Transactions"/> and the object's other fields are
    /// kept in <see cref="MonoModel.AdditionalProperties"/>.
    /// </remarks>
    [JsonConverter(typeof(StatementsDataConverter))]
    public sealed class StatementsData : MonoModel
    {
        /// <summary>The statement's transactions (JSON output); null for the PDF output.</summary>
        [JsonIgnore]
        public IReadOnlyList<StatementsItem>? Transactions { get; set; }

        /// <summary>The PDF job (PDF output); null for the JSON output.</summary>
        [JsonIgnore]
        public StatementsPdf? Pdf { get; set; }
    }
}
