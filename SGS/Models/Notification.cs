using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using Method = RestSharp.Method;


namespace SGS.Models
{
    public class Notification
    {
        public int sendToUser(string userNameReceiver, string contentMessage, ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Notification/send-to-user", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new NotificationInfo
                {
                    userNameReceiver = userNameReceiver,
                    contentMessage = contentMessage
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                statusCode = jo["statusCode"].ToString();

            }
            catch
            {

            }

            return tmpValue;
        }

        public int sendToCompany(string contentMessage, ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Notification/send-to-company", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new NotificationInfo
                {
                    contentMessage = contentMessage
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                statusCode = jo["statusCode"].ToString();

            }
            catch
            {

            }

            return tmpValue;
        }
    }

    public class NotificationInfo
    {
        public string userNameReceiver { get; set; }
        public string contentMessage { get; set; }
    }
}
