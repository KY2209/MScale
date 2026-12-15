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
    public class Company
    {
        public int id { get; set; }
        public string companyCode { get; set; }
        public string companyName { get; set; }
        public string note { get; set; }
        public string address { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }

        public Company getDetailByUser()
        {
            Company objCompany = new Company();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Company/GetDetailByUser", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                objCompany = JsonConvert.DeserializeObject<Company>(data);
            }
            catch (Exception Ex)
            {

            }

            return objCompany;
        }
    }
}
