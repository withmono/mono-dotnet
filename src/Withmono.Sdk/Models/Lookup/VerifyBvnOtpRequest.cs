using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Lookup
{
    /// <summary>
    /// The JSON body of a Verify BVN OTP request
    /// (<see cref="Withmono.Sdk.Lookup.ILookupBvnResource.VerifyBvnOtpAsync"/>).
    /// </summary>
    public sealed class VerifyBvnOtpRequest : MonoModel
    {
        /// <summary>Required. Where the OTP goes. Use one of the methods Initiate BVN Lookup returned for this BVN (the method of an entry in data.methods). Examples: <c>phone</c> (primary phone number), <c>phone_1</c> (secondary phone number), <c>alternate_phone</c> (a number not on file) and <c>email</c>.</summary>
        [JsonProperty("method")]
        public string? Method { get; set; }

        /// <summary>The phone number for the chosen method. Required when <see cref="Method"/> is <c>phone</c>, <c>phone_1</c> or <c>alternate_phone</c>; the SDK throws ArgumentException before sending when it is missing. For <c>phone</c> and <c>phone_1</c>, give the full number on file for the customer, which the methods list shows partly hidden; Mono refuses any other number.</summary>
        [JsonProperty("phone_number")]
        public string? PhoneNumber { get; set; }
    }
}
