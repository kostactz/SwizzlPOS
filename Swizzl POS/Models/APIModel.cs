using Newtonsoft.Json;
using Swizzl_POS.Utils;
using Swizzl_POS.Utils.API;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swizzl_POS.Models
{
    
    /// <summary>
    /// Base class for models that map to remote API resources.
    /// Provides basic serialization, deserialization and common HTTP operations.
    /// </summary>
    public abstract class APIModel
    {
        /// <summary>
        /// API endpoint/URI for this model (set by concrete models).
        /// </summary>
        public abstract String URI { get; set; }

        /// <summary>
        /// Name of the identifier field for filtering by id.
        /// </summary>
        public abstract String IdField { get; set; }

        /// <summary>
        /// Comma-separated list of fields to request from the API.
        /// </summary>
        public abstract String Fields { get; set; }

        /// <summary>
        /// When true, responses may be wrapped in a resource envelope.
        /// </summary>
        public bool NeedsResourceWrap { get; set; } = true;

        /// <summary>
        /// Deserialize raw JSON payload into a concrete model instance.
        /// </summary>
        public abstract dynamic Deserialize(string data);

        public APIModel(){}

        /// <summary>
        /// Serialize the provided model to JSON, omitting nulls.
        /// </summary>
        public String Serialize(APIModel apiModel)
        {
            String s = JsonConvert.SerializeObject(apiModel, 
                Formatting.None,
                new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
            return s;
        }

        /// <summary>
        /// Convenience overload: Get list with filter and default limit.
        /// </summary>
        public async Task<ArrayList> Get(String filter)
        {
            return await Get(filter, 0);
        }

        /// <summary>
        /// Convenience overload: Get list with filter and limit.
        /// </summary>
        public async Task<ArrayList> Get(String filter, int limit)
        {
            return await Get(filter, "", limit);
        }

        /// <summary>
        /// Execute a GET against the API with optional filter, ordering and limit.
        /// Returns an ArrayList of deserialized model instances.
        /// </summary>
        public async Task<ArrayList> Get(String filter, String order, int limit)
        {
            APIClient c = await new APIClient()
                .SetModel(this)
                .AddHeaderAPIKey()
                .SetLimit(limit)
                .SetFilter(filter)
                .SetOrder(order)
                .AddHeaderSessionToken()
                .SetMethodGET()
                .Execute();

            var a = c.GetArray();

            c.GCollect();
            c = null;

            URI = null;
            Fields = null;
            IdField = null;

            if (a.Count == 0)
                return new ArrayList();

            return a;
        }

        /// <summary>
        /// Fetch a single model by numeric id. Returns null if not found.
        /// </summary>
        public async Task<APIModel> GetSingle(int id)
        {
            APIClient c = await new APIClient()
                .SetModel(this)
                .AddHeaderAPIKey()
                .AddHeaderSessionToken()
                .SetFilter( String.Format("({0}={1})", this.IdField, id))
                .SetLimit( 1 )
                .SetMethodGET()
                .Execute();

            var a = c.GetArray();

            URI = null;
            Fields = null;
            IdField = null;

            APIModel r;

            if (a.Count == 0)
            {
                r = null;
            }
            else
            {
                r = (APIModel)c.GetArray()[0];
            }

            c.GCollect();
            c = null;

            return r;
        }

        /// <summary>
        /// Fetch a single model using a filter expression. Returns null if not found.
        /// </summary>
        public async Task<APIModel> GetSingle(String filter)
        {
            var r = await this.Get(filter, 1);
            if (r.Count == 0)
                return null;

            return (APIModel)r[0];
        }

        /// <summary>
        /// Create this model via POST and return the created instance.
        /// </summary>
        public virtual async Task<APIModel> Post()
        {
            APIClient c = await new APIClient()
                .SetModel(this)
                .AddHeaderAPIKey()
                .AddHeaderSessionToken()
                .SetMethodPOST()
                .Execute();

            var a = c.GetArray();

            URI = null;
            Fields = null;
            IdField = null;

            APIModel r;

            if (a.Count == 0)
            {
                r = null;
            }
            else
            {
                r = (APIModel)c.GetArray()[0];
            }

            c.GCollect();
            c = null;

            return r;
        }

    }
}
