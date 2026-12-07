namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// Query parameters of a Statements request (<see cref="Withmono.Sdk.Connect.IConnectStatementsResource.StatementsAsync"/>).
    /// </summary>
    public sealed class StatementsQuery
    {
        /// <summary>Required. The period in months (1-12), e.g. <c>last12months</c>.</summary>
        public string? Period { get; set; }

        /// <summary>Set to <c>pdf</c> to receive a PDF job (<see cref="StatementsData.Pdf"/>) instead of JSON transactions.</summary>
        public string? Output { get; set; }

        /// <summary>The response format, e.g. <c>v2</c>.</summary>
        public string? Format { get; set; }
    }
}
