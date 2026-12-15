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
    public class Customer
    {
        private ConfigXML objConfigXML = new ConfigXML();

        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string address { get; set; }
        public float? debtFirst { get; set; }
        public string bankAccount { get; set; }
        public string note { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }

        public DataTable getCustomer(string Keyword, ref List<Customer> objListCustomer)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(this.objConfigXML.GetKey("Api"))
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Customer?Keyword=" + Keyword + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Cookie", ".AspNetCore.Identity.Application=CfDJ8PQETA5BF5VMobZaeXaH4HM-XiaQAzqV6iS47ek0ejG8LldWAma0u2u9iB9cogE0qbQ6dduICPpdY5HsXbG_vmPaoUeYd2iqn2BPDi4c6WB_jpLbCRCQl5CKisElF14Ihf8MLMeqTtY7j2uL_vycR2mqPAgzY8VBM2CjC0KEh5gZ-NumtZGQqXvLdFuckSwpVCUVjsqIX5mvhcWSrEuc8WfCyzm5ZYTVDkdTTJOGCaSTEn1pOAXXJzXbn3dgkUg2QRMYzsAC_2AvP4RfiksUv3gI8AMj47OAG2pT41SvsHY5-TRXJTHyFvvDOrDvabg8qXg5VWAuF5dGvdjxToPPbjNBQT0BmpmMIYHk7xuR2eb61w_dW0E1BfXXgJT7-_YYMvNe_rmM0iLepqLKOUxyKQqqntRzaGn492Y2HTOowmMecNqNsK3J8sifqa5JBcDATi_r7Dw7oA5IjCkoXodLnmpJR3lZqpEGxZrkcM5qDI1ZIiDogGP3h-HscsuSta-LFuH_SuwjqeJrVdmOF18wOwRv6ybAl_lNtf6PAnolJOAUmIibcsKJhZ55GNMkKJt2jv2AUYDvKdvB4NK1E8xis1EhuR8cF6BfiPHt2qwHl1L9uNcQdolbTC1OBT2HXGMvr5vKqlg0LL6QrTJHZlE4ZFpG9uWIv5qpkJSQGjLBjq5kTDO_m6_4_wqsnOLBn1wh9-mSsdibiH7sb_rkM3oc81V2_Pp4nMobE5GH5fX5_BxoqFM5prW5DBM6G1yzovh3VxliIvLoBcHabKzju_IgymlDLlD5d-czQBmWF0sO4PvKSc_HsSx05z5FDndGtjlOdQ");
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var customerData = jo["data"].ToString();
                objListCustomer = JsonConvert.DeserializeObject<List<Customer>>(customerData);
                objTable = (DataTable)JsonConvert.DeserializeObject(customerData, (typeof(DataTable)));
            }
            catch
            {

            }

            return objTable;
        }

         

        
        public int updateStatus(ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest($"/api/Customer/UpdateStatus?id={this.id}&status=false", Method.Put);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

           
                 
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = this.id;
                statusCode = jo["statusCode"].ToString();

            }
            catch (Exception ex)
            {
                statusCode = ex.Message;
            }

            return tmpValue;
        }
        public DataTable GetCustomerDebt(string Keyword, string FromDate, string ToDate, int CustomerId)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Customer/GetCustomerDebt?Keyword=" + Keyword + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&CustomerId=" + CustomerId.ToString() + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var CustomerDebtData = jo["data"].ToString();
                objTable = (DataTable)JsonConvert.DeserializeObject(CustomerDebtData, (typeof(DataTable)));

            }
            catch
            {

            }

            return objTable;
        }

    }
    public class CustomerDetails
    {
        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string address { get; set; }
        public float? debtFirst { get; set; }
        public string bankAccount { get; set; }
        public string note { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }
    }
}
