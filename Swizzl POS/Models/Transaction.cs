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
    /// Represents a transaction (sale/topup) recorded in the system.
    /// </summary>
    public class Transaction : APIModel
    {
        /// <summary>Transaction identifier.</summary>
        [JsonProperty("transaction_id")]
        public int? Id { get; set; }

        /// <summary>Device that recorded the transaction.</summary>
        [JsonProperty("device_id")]
        public int? DeviceId { get; set; }

        /// <summary>Related customer id, if any.</summary>
        [JsonProperty("customer_id")]
        public int? CustomerId { get; set; }

        /// <summary>Credit change for this transaction.</summary>
        [JsonProperty("credit")]
        public int? Credit { get; set; }

        /// <summary>Request date as string.</summary>
        [JsonProperty("request_date")]
        public String RequestDate { get; set; }

        /// <summary>Request time as string.</summary>
        [JsonProperty("request_time")]
        public String RequestTime { get; set; }

        /// <summary>Current card credit after transaction.</summary>
        [JsonProperty("current_card_credit")]
        public int? CurrentCardCredit { get; set; }

        /// <summary>Previous card credit before transaction.</summary>
        [JsonProperty("previous_card_credit")]
        public int? PreviousCardCredit { get; set; }

        /// <summary>Money amount spent in this transaction.</summary>
        [JsonProperty("money_spent")]
        public float? MoneySpent { get; set; }

        /// <summary>Store id where transaction occurred.</summary>
        [JsonProperty("store_id")]
        public int? StoreId { get; set; }

        /// <summary>Manager id who authorized/handled the transaction.</summary>
        [JsonProperty("manager_id")]
        public int? ManagerId { get; set; }

        /// <summary>Positive credit applied (if any).</summary>
        [JsonProperty("positive_credit")]
        public int? PositiveCredit { get; set; }

        public Transaction() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "zazu_transaction";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "transaction_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>Deserialize JSON into a <see cref="Transaction"/>.</summary>
        public override dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<Transaction>(data);
        }
    }
}
