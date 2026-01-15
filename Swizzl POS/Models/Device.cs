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
    /// Represents a point-of-sale device configuration.
    /// </summary>
    public class Device : APIModel
    {
        /// <summary>Device primary identifier.</summary>
        [JsonProperty("device_id")]
        public int? Id { get; set; }

        /// <summary>Device code (short identifier).</summary>
        [JsonProperty("code")]
        public String Code { get; set; }

        /// <summary>Human readable description.</summary>
        [JsonProperty("description")]
        public String Description { get; set; }

        public Device() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "zazu_device";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "device_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>Deserialize JSON into a <see cref="Device"/>.</summary>
        public override dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<Device>(data);
        }
    }
}
