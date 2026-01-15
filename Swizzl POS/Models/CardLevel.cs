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
    /// Represents a loyalty/discount card level returned by the API.
    /// </summary>
    public class CardLevel : APIModel
    {
        /// <summary>
        /// Primary key for the card level.
        /// </summary>
        [JsonProperty("card_level_id")]
        public int? Id { get; set; }

        /// <summary>
        /// Display title for the card level.
        /// </summary>
        [JsonProperty("title")]
        public String Title { get; set; }

        /// <summary>
        /// Whether this card level is active.
        /// </summary>
        [JsonProperty("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// Ordering position of the card level.
        /// </summary>
        [JsonProperty("position")]
        public int? Position { get; set; }

        public CardLevel() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "zazu_card_level";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "card_level_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>
        /// Deserialize JSON into a <see cref="CardLevel"/> instance.
        /// </summary>
        public override dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<CardLevel>(data);
        }
    }
}
