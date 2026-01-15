using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Deserializers;

namespace Swizzl_POS.Models
{
    /// <summary>
    /// Minimal model representing a manager login entry used for authentication.
    /// </summary>
    public class LoginManager : APIModel
    {
        /// <summary>Manager dashboard username.</summary>
        [JsonProperty("dashboard_login")]
        public String Username { get; set; }

        public LoginManager() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "login_manager";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "manager_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>Deserialize JSON into a <see cref="LoginManager"/>.</summary>
        public override dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<LoginManager>(data);
        }
    }
}
