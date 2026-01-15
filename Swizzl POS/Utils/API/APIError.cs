using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swizzl_POS.Utils.API
{
    /// <summary>
    /// Represents an error returned by the API and provides simple deserialization.
    /// </summary>
    public class APIError
    {

        /// <summary>Error message returned by the API.</summary>
        [JsonProperty("message")]
        public String Message { get; set; }

        public APIError() { }

        /// <summary>Deserialize JSON into an <see cref="APIError"/> instance.</summary>
        public dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<APIError>(data);
        }

    }
}
