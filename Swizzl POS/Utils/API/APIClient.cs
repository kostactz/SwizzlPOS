using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using Newtonsoft.Json;
using Swizzl_POS.Models;
using System.Text.RegularExpressions;
using System.Collections;
using System.Collections.Generic;
using MahApps.Metro.Controls.Dialogs;
using System.Web;
using System.Windows;
using System.Windows.Forms;
using System.Drawing;
using System.Security.Authentication;

namespace Swizzl_POS.Utils.API
{
    /// <summary>
    /// Lightweight HTTP client wrapper used to call the backend API.
    /// Handles request construction, headers, response wrapping and
    /// conversion of JSON payloads into API models.
    /// </summary>
    public class  APIClient
    {

        public String Data { get; private set; }
        public ArrayList Object { get; private set; }
        protected APIModel Model { get; set; }
        protected HttpWebRequest HttpWebRequest { get; set; }
        protected String Url { get; set; }
        protected String Filter { get; set; }
        protected String Order { get; set; }
        protected int Limit { get; set; }
        protected String Fields { get; set; }
        protected List<String[]> Headers { get; set; }
        public HttpStatusCode HttpStatusCode { get; private set; }
        protected String Method { get; set; }
        protected bool Errored { get; set; }
        public APIError Error { get; private set; }
        public bool DoNotReloadToken { get; set; }
        



        /// <summary>
        /// Create a new API client instance with default settings.
        /// </summary>
        public APIClient() {
            Object = new ArrayList();
            Limit = 0;
            Filter = "";
            Fields = "";
            Order = "";
            Headers = new List<String[]>();
            Error = new APIError();
            Errored = true;
            Method = "GET";
            Limit = 0;
            DoNotReloadToken = false;
        }


        /// <summary>
        /// Serialize an APIModel to a JSON string.
        /// </summary>
        public String ObjectToData(APIModel apiModel)
        {
            String data = JsonConvert.SerializeObject(apiModel, Formatting.Indented);
            return data;
        }


        /// <summary>
        /// Convert raw API response data into an ArrayList of model instances
        /// using the current <see cref="Model"/>'s Deserialize implementation.
        /// </summary>
        public ArrayList DataToObject(String data)
        {
            if (Errored)
            {
                return new ArrayList();
            }

            String[] objectArray = ArrayizeData(data);

            ArrayList obj = new ArrayList();
            
            for (int i = 0; i < objectArray.Length; i++)
            {
                obj.Add(this.Model.Deserialize(objectArray[i]));
            }

            return obj;
        }


        /// <summary>
        /// Remove API envelope wrapper from returned payloads depending
        /// on whether the client perceived the response as an error.
        /// </summary>
        public String RemoveWrapper( String data)
        {
            if (Errored)
            {
                return RemoveErrorWrapper(data);
            }
            else{
                return RemoveResourceWrapper(data);
            }
        }

        /// <summary>Strip the standard resource wrapper from a successful response.</summary>
        public String RemoveResourceWrapper( String data )
        {
            return data.Replace("]}{{end}}", "").Replace("}{{end}}", "").Replace("{\"resource\":[", "").Replace("{{start}}", "");
        }

        /// <summary>Strip the error wrapper from an error response payload.</summary>
        public String RemoveErrorWrapper( String data)
        {
            if(data!=null)
                return data.Replace("}{{end}}", "").Replace("{{start}}{"error":", "");

            return "";
        }

        /**
         * TODO: Caution! Credit offers contained in a Good object (as relatives)
         * form an array, thus the commas between credit offers are splitted
         * when "Arrayizing" (APiClient). As a result, this creates invalid json objects.
         **/
        /// <summary>
        /// Split a response stream into individual JSON objects.
        /// This performs a best-effort split on '},' boundaries and normalizes commas.
        /// </summary>
        public String[] ArrayizeData(String data)
        {
            // Split on ,} and keep delimiter on left side
            String[] arrayizedData = Regex.Split(data, @"(?<=},)");
            
            for(int i=0; i<arrayizedData.Length; i++)
            {
                arrayizedData[i] = arrayizedData[i].Replace("},", "}");
            }

            return arrayizedData;
        }


        /// <summary>Wrap serialized model JSON with a resource envelope expected by the API.</summary>
        public String AddResourceWrapper(String data)
        {
            data = ("{\"resource\":" + data + "}");
            return data;
        }

        /// <summary>Add a custom HTTP header to the request.</summary>
        public APIClient AddHeader(String name, String value)
        {
            Headers.Add(new String[2] { name, value });
            return this;
        }

        /// <summary>Associate an <see cref="APIModel"/> instance for (de)serialization and URI info.</summary>
        public APIClient SetModel( APIModel apiModel )
        {
            Model = apiModel;
            return this;

        }

        protected void MakeUrl()
        {
            RetrieveFields();

            Url = Settings.ApiUrl + "/" + Settings.ApiEndpoint + "/" + Model.URI + "?";

            if (Filter.Length > 0)
            {
                Url += "filter=(" + HttpUtility.UrlEncode(Filter) + ")&";
            }

            if (Order.Length > 0)
            {
                Url += "order=" + HttpUtility.UrlEncode(Order) + "&";
            }

            if (Limit > 0)
            {
                Url += "limit=" + Limit + "&";
            }

        }


        private void RetrieveFields()
        {
            Fields = Model.Fields;
        }

        private void MakeHeaders()
        {
            
            for(int i=0; i<Headers.Count; i++)
            {
                HttpWebRequest.Headers.Add(Headers[i][0], Headers[i][1]);
            }
            HttpWebRequest.ContentType = Properties.Resources.HTTP_HEADER_CONTENT_TYPE;
            HttpWebRequest.UserAgent = Properties.Resources.HTTP_HEADER_USER_AGENT;
        }

        /// <summary>Add configured API key header to the request.</summary>
        public APIClient AddHeaderAPIKey()
        {
            Headers.Add(new String[2] { Properties.Resources.HTTP_HEADER_NAME_APIKEY, Settings.ApiKey });
            return this;
        }

        /// <summary>Add the runtime session token header when available.</summary>
        public APIClient AddHeaderSessionToken()
        {
            if (RuntimeSettings.APISessionToken != null)
            {
                Headers.Add(new String[2] { Properties.Resources.HTTP_HEADER_NAME_TOKEN, RuntimeSettings.APISessionToken });
            }
                
            return this;
        }


        /// <summary>Set HTTP method to GET for this request.</summary>
        public APIClient SetMethodGET()
        {
            Method = "GET";
            return this;
        }

        /// <summary>Set HTTP method to POST for this request.</summary>
        public APIClient SetMethodPOST()
        {
            Method = "POST";
            return this;
        }


        /// <summary>Callback used to accept all server certificates (for dev environments).</summary>
        public bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }


        /// <summary>
        /// Build and execute the HTTP request. Handles POST body writing,
        /// response reading and basic error handling. Returns true on completion.
        /// </summary>
        protected async Task<bool> Make()
        {
            try
            {

                String r;

                MakeUrl();


                //ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                    | SecurityProtocolType.Tls11
                    | SecurityProtocolType.Tls12                    
                    | SecurityProtocolType.Ssl3;


                //ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);


                HttpWebRequest = (HttpWebRequest)WebRequest.Create(Url);
                HttpWebRequest.Timeout = 15*1000;
                //HttpWebRequest.ReadWriteTimeout = 15*1000;
                HttpWebRequest.Headers.Clear();
                HttpWebRequest.Method = Method;
                HttpWebRequest.AutomaticDecompression = DecompressionMethods.GZip;
                HttpWebRequest.Accept = "application/json";
                HttpWebRequest.ContentType = "application/json";
                HttpWebRequest.AllowAutoRedirect = false;
                


                MakeHeaders();

                try
                {
                    HttpWebRequest.Headers.Set(Properties.Resources.HTTP_HEADER_NAME_TOKEN, RuntimeSettings.APISessionToken);
                }catch(NullReferenceException e)
                {
                    Console.WriteLine(e.Message);
                }

                if(Method == "POST")
                {
                    string d = Model.Serialize(Model);
                    if (Model.NeedsResourceWrap)
                    {
                        d = AddResourceWrapper(d);
                    }
                    UTF8Encoding encoding = new UTF8Encoding();
                    byte[] b = encoding.GetBytes(d);
                    
                    HttpWebRequest.ContentType = "application/json";
                    HttpWebRequest.Accept = "application/json";
                    HttpWebRequest.ContentLength = b.Length;
                    Stream s = HttpWebRequest.GetRequestStream();
                    await s.WriteAsync(b, 0, b.Length);
                }

                HttpWebResponse response = null;

                try 
                {
                    response = (HttpWebResponse) await HttpWebRequest.GetResponseAsync();
                    Stream stream = response.GetResponseStream();
                    StreamReader reader = new StreamReader(stream);
                    
                    r = "{{start}}";
                    r +=  await reader.ReadToEndAsync();
                    r += "{{end}}";
                    Data = r;

                    //Console.WriteLine("Data: {0}", Data);

                    HttpStatusCode = response.StatusCode;
                }
                catch (WebException e)
                {
                    try {
                        //MessageBox.Show(String.Format("API Call Failed: ({0}) {1}", e.Status, e.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        MajorErrorWindow(e);
                        var sstream = e.Response.GetResponseStream();
                        var sreader = new StreamReader(sstream);
                        Data = "{{start}}" + (await sreader.ReadToEndAsync()) + "{{end}}";
                        HttpStatusCode = (e.Response as HttpWebResponse).StatusCode;
                    }
                    catch (NullReferenceException exn)
                    {
                        Console.WriteLine("Couldn't fetch API error stream: {0}", exn.Message);
                    }
                    catch(Exception exn)
                    {
                        Console.WriteLine("Couldn't fetch API error stream: {0}", exn.Message);
                    }
                }
                catch(Exception e)
                {
                    Console.WriteLine("Failed API Stream Read at APIClient.");
                }
                finally
                {
                    response.Close();
                }


                Errored = (bool)(this.HttpStatusCode != HttpStatusCode.OK);

                Data = RemoveWrapper(Data);


                if (Errored)
                    MakeError();

            }
            catch(WebException e)
            {
                Console.WriteLine(e.StackTrace);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }


            return true;
        }


        /// <summary>Create an APIError instance from the last response and show a message box.</summary>
        private async void MakeError()
        {
            try
            {
                Error = await new APIError().Deserialize(Data);
                System.Windows.MessageBox.Show(String.Format("API: {0}", Error.Message), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch(Exception e)
            {
                Console.WriteLine("Couldn't Create Error from API: {0}", e.Message);
            }
        }


        /// <summary>Set the filter expression used in the API query string.</summary>
        public APIClient SetFilter(String filter)
        {
            Filter = filter;
            return this;
        }

        /// <summary>Set the ordering expression used in the API query string.</summary>
        public APIClient SetOrder(String order)
        {
            Order = order;
            return this;
        }

        /// <summary>Limit the number of returned results.</summary>
        public APIClient SetLimit(int limit)
        {
            Limit = limit;
            return this;
        }


        public async Task<APIClient> Execute()
        {
            await Make();
            Console.WriteLine("Execute() Code: {0}", this.HttpStatusCode);
            if ( (this.HttpStatusCode == HttpStatusCode.Unauthorized || this.HttpStatusCode == HttpStatusCode.Forbidden )&& !DoNotReloadToken)
            {
                RuntimeSettings.ReloadToken();
                AddHeaderSessionToken();
                await Make();
            }

            return this;
        }


        public ArrayList GetArray()
        {
            return DataToObject(RemoveWrapper(Data));
        } 



        private void MajorErrorWindow(WebException e)
        {
            String details = "Status:" + e.Status + "\n\n Data:" + e.Data + "\n\n Response:" + e.Response + "\n\n Stacktrace:" + e.StackTrace;


            // Get reference to the dialog type.
            var dialogTypeName = "System.Windows.Forms.PropertyGridInternal.GridErrorDlg";
            var dialogType = typeof(Form).Assembly.GetType(dialogTypeName);

            // Create dialog instance.
            var dialog = (Form)Activator.CreateInstance(dialogType, new PropertyGrid());


            // Populate relevant properties on the dialog instance.
            dialog.Text = "API Call Failed";
            dialogType.GetProperty("Details").SetValue(dialog, details, null);
            dialogType.GetProperty("Message").SetValue(dialog, e.Message, null);
            /*dialog.Width = 400;
            dialog.Height = 300;*/
            dialog.AutoSize = true;


            // Display dialog.
            dialog.ShowInTaskbar = true;
            dialog.TopMost = true;

            var result = dialog.ShowDialog();
        }


        public void GCollect()
        {
            try
            {
                Data = null;
                Object.Clear();
                Object = null;
                Model = null;
                HttpWebRequest = null;
                Url = null;
                Filter = null;
                Order = null;
                Fields = null;
                Headers.Clear();
                Headers = null;
                Method = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed Collectting APIClient Data");
            }

            return;
        }

    }
}
