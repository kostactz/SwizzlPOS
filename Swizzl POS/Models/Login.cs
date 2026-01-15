using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Deserializers;
using Swizzl_POS.Utils.API;

namespace Swizzl_POS.Models
{
    /// <summary>
    /// Model used for authentication requests to the API.
    /// </summary>
    public class Login : APIModel
    {
        /// <summary>Username for login.</summary>
        [JsonProperty("username")]
        public String Username { get; set; }

        /// <summary>Password for login.</summary>
        [JsonProperty("password")]
        public String Password { get; set; }

        /// <summary>Session token returned by the API after successful login.</summary>
        [JsonProperty("session_token")]
        public String SessionToken { get; set; }

        public Login() {
            NeedsResourceWrap = false;
        }

        /// <inheritdoc/>
        public override String URI { get; set; } = "login";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "username";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "";

        /// <summary>
        /// Deserialize login response. There is historical handling to
        /// normalize the API payload before deserialization.
        /// </summary>
        public override dynamic Deserialize(String data)
        {
            Console.WriteLine("Deserializing: {0}", data);
            return JsonConvert.DeserializeObject<Login>(data+"}");
        }

        /// <summary>
        /// Post login without triggering a client token reload.
        /// </summary>
        public async Task<APIModel> PostNoReload()
        {
            APIClient c = await new APIClient() 
                { DoNotReloadToken = true }
                .SetModel(this)
                .AddHeaderAPIKey()
                .AddHeaderSessionToken()
                .SetMethodPOST()
                .Execute();

            var a = c.GetArray();

            if (a.Count == 0)
                return null;

            return (APIModel)c.GetArray()[0];
        }

        /// <summary>
        /// Standard POST to perform login and return the response model.
        /// </summary>
        public override async Task<APIModel> Post()
        {
            APIClient c = await new APIClient()
                .SetModel(this)
                .AddHeaderAPIKey()
                .AddHeaderSessionToken()
                .SetMethodPOST()
                .Execute();

            var a = c.GetArray();

            if (a.Count == 0)
                return null;

            return (APIModel)c.GetArray()[0];
        }

    }
}
