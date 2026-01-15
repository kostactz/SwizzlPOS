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
    /// Represents a system manager user returned by the API.
    /// </summary>
    public class Manager : APIModel
    {
        /// <summary>Manager primary identifier.</summary>
        [JsonProperty("manager_id")]
        public int? Id { get; set; }

        /// <summary>Manager full name.</summary>
        [JsonProperty("name")]
        public String Name { get; set; }

        /// <summary>Dashboard login username.</summary>
        [JsonProperty("dashboard_login")]
        public String Username { get; set; }

        public Manager() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "zazu_manager";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "manager_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>Deserialize JSON into a <see cref="Manager"/>.</summary>
        public override dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<Manager>(data);
        }
    }
}
