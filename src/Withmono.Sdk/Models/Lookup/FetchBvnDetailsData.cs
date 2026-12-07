using System.Collections.Generic;
using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The <c>data</c> of a Fetch BVN Details response
    /// (<see cref="Withmono.Sdk.Lookup.ILookupBvnResource.FetchBvnDetailsAsync"/>).
    /// <para>The shape of <c>data</c> depends on the scope the lookup was initiated with. For the <c>identity</c>
    /// scope it is an object, mapped to the identity properties of this class. For the <c>bank_accounts</c> scope
    /// it is an array, exposed as <see cref="BankAccounts"/> (the identity properties are then null).</para>
    /// </summary>
    [JsonConverter(typeof(FetchBvnDetailsDataConverter))]
    public sealed class FetchBvnDetailsData : MonoModel
    {
        /// <summary>
        /// The bank accounts connected to the BVN: set when <c>data</c> is an array (the <c>bank_accounts</c>
        /// scope), null when it is an identity object.
        /// </summary>
        [JsonIgnore]
        public IReadOnlyList<FetchBvnDetailsBankAccount>? BankAccounts { get; set; }

        /// <summary>The BVN holder's first name.</summary>
        [JsonProperty("first_name")]
        public string? FirstName { get; set; }

        /// <summary>The BVN holder's last name.</summary>
        [JsonProperty("last_name")]
        public string? LastName { get; set; }

        /// <summary>The BVN holder's middle name.</summary>
        [JsonProperty("middle_name")]
        public string? MiddleName { get; set; }

        /// <summary>The BVN holder's date of birth, as returned by Mono (the documented example uses <c>YYYY-MM-DD</c>).</summary>
        [JsonProperty("dob")]
        public string? Dob { get; set; }

        /// <summary>The BVN holder's primary phone number.</summary>
        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }

        /// <summary>The BVN holder's secondary phone number; may be null.</summary>
        [JsonProperty("phone_number_2")]
        public string? PhoneNumber2 { get; set; }

        /// <summary>The BVN holder's email address.</summary>
        [JsonProperty("email")]
        public string? Email { get; set; }

        /// <summary>The BVN holder's gender, e.g. <c>Male</c>.</summary>
        [JsonProperty("gender")]
        public string? Gender { get; set; }

        /// <summary>The BVN holder's state of origin.</summary>
        [JsonProperty("state_of_origin")]
        public string? StateOfOrigin { get; set; }

        /// <summary>The bank verification number.</summary>
        [JsonProperty("bvn")]
        public string? Bvn { get; set; }

        /// <summary>The BVN holder's NIN.</summary>
        [JsonProperty("nin")]
        public string? Nin { get; set; }

        /// <summary>The date the BVN was registered, as returned by Mono (the documented example uses <c>YYYY-MM-DD</c>).</summary>
        [JsonProperty("registration_date")]
        public string? RegistrationDate { get; set; }

        /// <summary>The BVN holder's local government area of origin.</summary>
        [JsonProperty("lga_of_origin")]
        public string? LgaOfOrigin { get; set; }

        /// <summary>The BVN holder's local government area of residence (JSON name <c>lga_of_Residence</c>, as documented).</summary>
        [JsonProperty("lga_of_Residence")]
        public string? LgaOfResidence { get; set; }

        /// <summary>The BVN holder's marital status.</summary>
        [JsonProperty("marital_status")]
        public string? MaritalStatus { get; set; }

        /// <summary>Whether the BVN is watch-listed.</summary>
        [JsonProperty("watch_listed")]
        public bool? WatchListed { get; set; }

        /// <summary>The BVN holder's photo, base64-encoded.</summary>
        [JsonProperty("photoId")]
        public string? PhotoId { get; set; }
    }
}
