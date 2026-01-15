using Newtonsoft.Json;
using RestSharp;
using Swizzl_POS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Swizzl_POS.Utils
{
    public static class OnlineConfiguration
    {

     
        public static bool Fetch()
        {

            if (!Settings.OnlineConfigEnabled || Settings.OnlineConfigUrl == null || Settings.OnlineConfigUrl.Length<5)
                return false;

            String r = "";

            try
            {

                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(Settings.OnlineConfigUrl);
                httpWebRequest.Method = "GET";
                httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip;

                HttpWebResponse response = null;

                response = (HttpWebResponse)httpWebRequest.GetResponse();
                Stream stream = response.GetResponseStream();
                StreamReader reader = new StreamReader(stream);

                r += reader.ReadToEnd();
            }
            catch (WebException e)
            {
                try
                {
                    using (var stream = e.Response.GetResponseStream())
                    using (var reader = new StreamReader(stream))
                    {
                        Console.WriteLine(reader.ReadToEnd());
                    }
                }catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                return false;
            }
            catch (Exception e)
            {
                Console.WriteLine("Failed Stream Read at Online Configuration.");
                return false;
            }



            int iStart = r.IndexOf(Properties.Settings.Default.SWIZZL_ONLINE_CONFIG_BLOCK_START)
                +Properties.Settings.Default.SWIZZL_ONLINE_CONFIG_BLOCK_START.Length;
            int iStop = r.IndexOf(Properties.Settings.Default.SWIZZL_ONLINE_CONFIG_BLOCK_STOP);
            if(iStart>0 && iStop>0 && iStop > iStart)
            {
                r = r.Substring(iStart, iStop - iStart);
            }

            //Console.WriteLine("Online Configuration Data: {0}", r);

            OnlineConfigurationModel o = OnlineConfigurationModel.Deserialize(r);

            if (o.ApiEndpoint != null)
                Settings.ApiEndpoint = o.ApiEndpoint;

            if (o.ApiKey != null)
                Settings.ApiKey = o.ApiKey;

            if (o.ApiUrl != null)
                Settings.ApiUrl = o.ApiUrl;

            if (o.AutoUpdate != null)
                Settings.AutoUpdate = (bool)o.AutoUpdate;

            if (o.Locale != null)
                Settings.Locale = o.Locale;

            if (o.Theme != null)
                Settings.Theme = o.Theme;

            Settings.LastOnlineConfig = DateTime.Now;

            Settings.Save();

            return true;

        }


    }


    public class OnlineConfigurationModel
    {
        [JsonProperty("api_key")]
        public String ApiKey { get; set; }

        [JsonProperty("api_url")]
        public String ApiUrl { get; set; }

        [JsonProperty("api_endpoint")]
        public String ApiEndpoint { get; set; }

        [JsonProperty("theme")]
        public String Theme { get; set; }

        [JsonProperty("locale")]
        public String Locale { get; set; }

        [JsonProperty("auto_update")]
        public bool? AutoUpdate { get; set; }


        public OnlineConfigurationModel() { }

        public static dynamic Deserialize(String data)
        {
            return JsonConvert.DeserializeObject<OnlineConfigurationModel>(data);
        }

    }
}
