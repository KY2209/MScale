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
    public class Payment
    {
        private Account objAccount = new Account();
        private ConfigXML objConfigXML = new ConfigXML();

        public int id { get; set; }
        public int customerId { get; set; }
        public int scaleId { get; set; }
        public double? money { get; set; }
        public string note { get; set; }
        public int typeId { get; set; }
        public int typeCate { get; set; }

        public Payment()
        {
            //this.objAccount.getUserInfo();
            //this.customerId = this.objAccount.companyId;
        }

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
                var request = new RestRequest("/api/Payment/Create", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Payment
                {
                    customerId = this.customerId,
                    scaleId = this.scaleId,
                    money = this.money,
                    note = this.note,
                    typeId = this.typeId,
                    typeCate = this.typeCate,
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

        public int update(ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Payment/Update", Method.Put);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Payment
                {
                    id = this.id,
                    customerId = this.customerId,
                    money = this.money,
                    note = this.note,
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = this.id;
                statusCode = jo["statusCode"].ToString();

            }
            catch
            {

            }

            return tmpValue;
        }

        public DataTable getPayment(string Keyword, string FromDate, string ToDate, int CustomerId, int CateId)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Payment?Keyword=" + Keyword + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&CustomerId=" + CustomerId.ToString() + "&CateId=" + CateId + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var PaymentData = jo["data"].ToString();
                objTable = (DataTable)JsonConvert.DeserializeObject(PaymentData, (typeof(DataTable)));

            }
            catch
            {

            }

            return objTable;
        }

    }
}
