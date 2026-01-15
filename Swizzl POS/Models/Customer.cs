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
    /// Represents a customer record synchronized with the backend API.
    /// </summary>
    public class Customer : APIModel
    {
        /// <summary>Customer primary identifier.</summary>
        [JsonProperty("customer_id")]
        public int? Id { get; set; }

        /// <summary>Customer first name.</summary>
        [JsonProperty("first_name")]
        public String FirstName { get; set; }

        /// <summary>Customer last name.</summary>
        [JsonProperty("last_name")]
        public String LastName { get; set; }

        /// <summary>Birthday (string formatted date).</summary>
        [JsonProperty("birthday")]
        public String Birthday { get; set; }

        /// <summary>Primary email address.</summary>
        [JsonProperty("email1")]
        public String Email1 { get; set; }

        /// <summary>Secondary email address.</summary>
        [JsonProperty("email2")]
        public String Email2 { get; set; }

        /// <summary>Home phone number.</summary>
        [JsonProperty("phone_home")]
        public String PhoneHome { get; set; }

        /// <summary>Mobile phone number.</summary>
        [JsonProperty("phone_mobile")]
        public String PhoneMobile { get; set; }

        /// <summary>Whether the customer record is enabled.</summary>
        [JsonProperty("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>Whether the record is deleted/archived.</summary>
        [JsonProperty("is_deleted")]
        public bool? IsDeleted { get; set; }

        /// <summary>Street address.</summary>
        [JsonProperty("address")]
        public String Address { get; set; }

        /// <summary>City name.</summary>
        [JsonProperty("city")]
        public String City { get; set; }

        /// <summary>Total money spent by the customer.</summary>
        [JsonProperty("money_spent")]
        public float? MoneySpent { get; set; }

        /// <summary>Associated card number/id.</summary>
        [JsonProperty("card")]
        public int? Card { get; set; }

        /// <summary>Registration date as string.</summary>
        [JsonProperty("registration_date")]
        public String RegistrationDate { get; set; }

        /// <summary>Registration time as string.</summary>
        [JsonProperty("registration_time")]
        public String RegistrationTime { get; set; }

        /// <summary>Whether the customer is an individual (vs corporate).</summary>
        [JsonProperty("is_individual")]
        public bool? IsIndividual { get; set; }

        /// <summary>Last visit date as string.</summary>
        [JsonProperty("last_visit_date")]
        public String LastVisitDate { get; set; }

        /// <summary>Last visit time as string.</summary>
        [JsonProperty("last_visit_time")]
        public String LastVisitTime { get; set; }

        /// <summary>Whether the customer opts in for SMS.</summary>
        [JsonProperty("send_sms")]
        public bool? SendSms { get; set; }

        /// <summary>Whether the customer opts in for email.</summary>
        [JsonProperty("send_email")]
        public bool? SendEmail { get; set; }

        /// <summary>Country name.</summary>
        [JsonProperty("country")]
        public String Country { get; set; }

        /// <summary>Postal / ZIP code.</summary>
        [JsonProperty("postal_code")]
        public int? PostalCode { get; set; }

        /// <summary>Customer credit balance.</summary>
        [JsonProperty("credit")]
        public int? Credit { get; set; }

        /// <summary>Card level identifier.</summary>
        [JsonProperty("card_level_id")]
        public int? CardLevelId { get; set; }

        /// <summary>Whether top-up credit was granted.</summary>
        [JsonProperty("is_granted_topup")]
        public bool? IsGrantedtopup { get; set; }

        /// <summary>Whether a physical card has been printed.</summary>
        [JsonProperty("is_card_printed")]
        public bool? IsCardPrinted { get; set; }

        /// <summary>Store id where customer registered.</summary>
        [JsonProperty("registration_store_id")]
        public int? RegistrationStoreId { get; set; }

        /// <summary>Referral customer id, if any.</summary>
        [JsonProperty("referral_customer_id")]
        public int? ReferralCustomerId { get; set; }

        /// <summary>Vehicle sign field 1 (custom field).</summary>
        [JsonProperty("vehicle_sign_1")]
        public String VehicleSign1 { get; set; }

        /// <summary>Vehicle sign field 2 (custom field).</summary>
        [JsonProperty("vehicle_sign_2")]
        public String VehicleSign2 { get; set; }

        /// <summary>Vehicle sign field 3 (custom field).</summary>
        [JsonProperty("vehicle_sign_3")]
        public String VehicleSign3 { get; set; }

        public Customer() { }

        /// <inheritdoc/>
        public override String URI { get; set; } = "zazu_customer";
        /// <inheritdoc/>
        public override String IdField { get; set; } = "customer_id";
        /// <inheritdoc/>
        public override String Fields { get; set; } = "*";

        /// <summary>
        /// Deserialize JSON into a <see cref="Customer"/> instance while
        /// ignoring missing members and null values.
        /// </summary>
        public override dynamic Deserialize(String data)
        {
            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore
            };
            return JsonConvert.DeserializeObject<Customer>(data, settings);
        }

    }
    
    }
}
