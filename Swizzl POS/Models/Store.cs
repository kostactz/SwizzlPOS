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
    /// Represents a store entity (physical location).
    /// </summary>
    public class Store : APIModel
    {
        /// <summary>Store identifier.</summary>
        [JsonProperty("store_id")]
        public int Id { get; set; }

        /// <summary>Store short code.</summary>
        [JsonProperty("code")]
        public String Code { get; set; }

        /// <summary>Store display name.</summary>
        [JsonProperty("name")]
        public String Name { get; set; }

        public Store() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "store";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "store_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>
        /// Deserialize JSON into a <see cref="Store"/> instance. Handles
        /// array-wrapped payloads by stripping a leading '[' if present.
        /// </summary>
        public override dynamic Deserialize(String data)
        {
            if ( data[0] == '[')
            {
                Console.WriteLine("Found [");
                data.Remove(0, 1); // Remove First Character
            }
            Console.WriteLine("Deserializing: {0}", data);
            return JsonConvert.DeserializeObject<Store>(data);
        }
    }
}
