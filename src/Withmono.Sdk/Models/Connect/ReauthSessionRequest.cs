using Newtonsoft.Json;

namespace Withmono.Sdk.Models.Connect
{
    /// <summary>
    /// The body of Reauth Session (<see cref="Withmono.Sdk.Connect.IConnectPartnersResource.ReauthSessionAsync"/>).
    /// </summary>
    public sealed class ReauthSessionRequest : MonoModel
    {
        /// <summary>Required. The account id of the connected account to reauthorise.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }
    }
}
