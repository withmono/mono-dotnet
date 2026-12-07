using System;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.DirectDebit
{
    /// <summary>
    /// The <c>data</c> of an Initiate Mandate Authorisation response
    /// (<c>InitiateMandateAuthorisationAsync</c> on <see cref="Withmono.Sdk.DirectDebit.IDirectDebitResource"/>).
    /// </summary>
    public sealed class InitiateMandateAuthorisationData : MonoModel
    {
        /// <summary>The link your customer opens to authorise the mandate.</summary>
        [JsonProperty("mono_url")]
        public string? MonoUrl { get; set; }

        /// <summary>The mandate id, e.g. <c>mmc_...</c>.</summary>
        [JsonProperty("mandate_id")]
        public string? MandateId { get; set; }

        /// <summary><c>recurring-debit</c>.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }

        /// <summary><c>mandate</c>; not returned in every documented example.</summary>
        [JsonProperty("method")]
        public string? Method { get; set; }

        /// <summary><c>emandate</c> or <c>sweep</c>.</summary>
        [JsonProperty("mandate_type")]
        public string? MandateType { get; set; }

        /// <summary>The mandate amount in kobo, exactly as returned by Mono.</summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("reference")]
        public string? Reference { get; set; }

        /// <summary>The customer id.</summary>
        [JsonProperty("customer")]
        public string? Customer { get; set; }

        [JsonProperty("redirect_url")]
        public string? RedirectUrl { get; set; }

        [JsonProperty("created_at")]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public DateTimeOffset? UpdatedAt { get; set; }

        /// <summary>The start date, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("start_date")]
        public string? StartDate { get; set; }

        /// <summary>The end date, formatted <c>yyyy-MM-dd</c>.</summary>
        [JsonProperty("end_date")]
        public string? EndDate { get; set; }
    }
}
