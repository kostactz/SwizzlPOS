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
    /// Represents a single good/item purchased as part of a transaction.
    /// </summary>
    public class TransactionGood : APIModel
    {
        /// <summary>Identifier for the purchased good record.</summary>
        [JsonProperty("good_bought_id")]
        public int? Id { get; set; }

        /// <summary>Parent transaction identifier.</summary>
        [JsonProperty("transaction_id")]
        public int? TransactionId { get; set; }

        /// <summary>Customer identifier for this purchase.</summary>
        [JsonProperty("customer_id")]
        public int? CustomerId { get; set; }

        /// <summary>Good identifier that was purchased.</summary>
        [JsonProperty("good_id")]
        public int? GoodId { get; set; }

        /// <summary>Cost charged for this good.</summary>
        [JsonProperty("cost")]
        public float? Cost { get; set; }

        /// <summary>Unit of measure for the good.</summary>
        [JsonProperty("unit")]
        public String Unit { get; set; }

        public TransactionGood() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "zazu_transaction_good";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "good_bought_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>Deserialize JSON into a <see cref="TransactionGood"/>.</summary>
        public override dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<TransactionGood>(data);
        }
    }
}
