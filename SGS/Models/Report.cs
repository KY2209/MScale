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
    public class Report
    {
        public int id { get; set; }
        public string rfidCode { get; set; }
        public string vehicleCode { get; set; }
        public float productWeight { get; set; }
        public string transportationCompany { get; set; }
        public string timeIn { get; set; }
        public string timeOut { get; set; }
        public int companyId { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string note { get; set; }
        public string rootImg = "https://trungvietsoftware-cdn.cdn.vccloud.vn";

        public DataTable getall(string keyword, string fromDate, string toDate)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Report/getall?Keyword="+ keyword + "&FromDate="+ fromDate + "&ToDate="+toDate+"&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var ReportData = jo["data"].ToString();
                //var listProduct = JsonConvert.DeserializeObject<List<Report>>(ReportData);
                objTable = (DataTable)JsonConvert.DeserializeObject(ReportData, (typeof(DataTable)));
            }
            catch
            {

            }

            return objTable;
        }

        public DataTable getdetail(int id)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Report/getdetail?id="+id, Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var ReportData = jo["images"].ToString();
                objTable = (DataTable)JsonConvert.DeserializeObject(ReportData, (typeof(DataTable)));
            }
            catch
            {

            }

            return objTable;
        }
    }

    public class ReportFillter
    {
        public string keyword { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string page { get; set; }
        public string pageSize { get; set; }
    }
}
