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
    /// Represents an offer that grants credits per unit for a specific good.
    /// </summary>
    public class CreditOffer : APIModel
    {
        /// <summary>
        /// Primary key for the credit offer.
        /// </summary>
        [JsonProperty("credit_offer_id")]
        public int? Id { get; set; }

        /// <summary>
        /// Credits awarded per unit of the good.
        /// </summary>
        [JsonProperty("credits_per_unit")]
        public float CreditsPerUnit { get; set; }

        /// <summary>
        /// Whether the offer is currently enabled.
        /// </summary>
        [JsonProperty("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// Associated good identifier.
        /// </summary>
        [JsonProperty("good_id")]
        public int? GoodId { get; set; }

        /// <summary>
        /// Unit name (e.g., "piece", "kg").
        /// </summary>
        [JsonProperty("unit")]
        public String Unit { get; set; }

        public CreditOffer() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "zazu_credit_offer";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "credit_offer_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>
        /// Deserialize JSON into a <see cref="CreditOffer"/> instance.
        /// </summary>
        public override dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<CreditOffer>(data);
        }
    }
}
