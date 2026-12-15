using System;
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
    public class Bill
    {
        public int id { get; set; }
        public int customerId { get; set; }
        public string customerName { get; set; }
        public float totalMoney { get; set; }
        public float moneyPayment { get; set; }
        public float moneyDiscount { get; set; }
        public int[] scaleIds { get; set; }

        public int create(ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Bill/Create", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");
                
                var bodyData = new Bill
                {
                    id = this.id,
                    customerId = this.customerId,
                    customerName = this.customerName,
                    totalMoney = this.totalMoney,
                    moneyPayment = this.moneyPayment,
                    moneyDiscount = this.moneyDiscount,
                    scaleIds = this.scaleIds
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = this.id;
                statusCode = jo["statusCode"].ToString();

            }
            catch (Exception Ex)
            {

            }

            return tmpValue;
        }
    }
}
