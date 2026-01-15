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
    /// Represents a sellable good/item synchronized with the API.
    /// Includes related credit offers when present.
    /// </summary>
    public class Good : APIModel
    {
        /// <summary>Good primary identifier.</summary>
        [JsonProperty("good_id")]
        public int? Id { get; set; }

        /// <summary>Whether the good is enabled globally.</summary>
        [JsonProperty("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>Whether the good is enabled in the current store.</summary>
        [JsonProperty("store_is_enabled")]
        public bool? StoreIsEnabled { get; set; }

        /// <summary>Required card level id for purchase, if any.</summary>
        [JsonProperty("card_level_id")]
        public int? CardLevelId { get; set; }

        /// <summary>Whether the good is a gift-type item.</summary>
        [JsonProperty("is_gift")]
        public bool? IsGift { get; set; }

        /// <summary>Display title for the good.</summary>
        [JsonProperty("title")]
        public String Title { get; set; }

        /// <summary>Minimum credits required.</summary>
        [JsonProperty("min_credits")]
        public int? MinCredits { get; set; }

        /// <summary>Credits cost for this good.</summary>
        [JsonProperty("credits_cost")]
        public int? CreditsCost { get; set; }

        /// <summary>Related credit offers for this good.</summary>
        [JsonProperty("zazu_credit_offer_by_good_id")]
        public List<CreditOffer> CreditOffers { get; set; }

        public Good() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "zazu_good";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "good_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>
        /// Deserialize JSON into a <see cref="Good"/> instance.
        /// Note: API may return relatives as arrays which can require
        /// lightweight pre-processing before deserialization.
        /// </summary>
        public override dynamic Deserialize(String data)
        {
            // If API returned an array wrapper, strip the leading '['
            if ( data.Length>0 && data[0] == '[')
            {
                data.Remove(0, 1); // Remove First Character
            }
            return JsonConvert.DeserializeObject<Good>(data);
        }
    }
}
