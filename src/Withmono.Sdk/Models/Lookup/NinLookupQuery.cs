namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The query parameters of a NIN Lookup request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupResource.NinLookupAsync"/>).
    /// </summary>
    public sealed class NinLookupQuery
    {
        /// <summary>
        /// Optional. Set to <c>pdf</c> to request PDF generation: the response then contains
        /// <see cref="NinLookupData.Pdf"/> with a job id and status (and the PDF URL once completed).
        /// </summary>
        public string? Output { get; set; }
    }
}
