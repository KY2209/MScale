using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using Method = RestSharp.Method;

namespace SGS.Models
{
    public class Product
    {
        public int id { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public int? unitId { get; set; }
        public string unitName { get; set; }
        public float? priceInput { get; set; }
        public float? priceOutput { get; set; }
        public float? proportion { get; set; }
        public string typeProduct { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool? isActive { get; set; }
        public int companyId { get; set; }

        public DataTable getProduct(string Keyword)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Product?Keyword=" + Keyword + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var productData = jo["data"].ToString();
                //var listProduct = JsonConvert.DeserializeObject<List<Product>>(productData);
                objTable = (DataTable)JsonConvert.DeserializeObject(productData, (typeof(DataTable)));
            }
            catch
            {

            }

            return objTable;
        }

        public List<Product> getProductASList(string Keyword)
        {
            List<Product> objListProduct = new List<Product>();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Product?Keyword=" + Keyword + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var productData = jo["data"].ToString();
                objListProduct = JsonConvert.DeserializeObject<List<Product>>(productData);
            }
            catch(Exception ex)
            {

            }

            return objListProduct;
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
                var request = new RestRequest("/api/Product/Create", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Product
                {
                    code = this.code,
                    name = this.name,
                    unitId = this.unitId,
                    unitName = this.unitName,
                    priceInput = this.priceInput,
                    priceOutput = this.priceOutput,
                    proportion = this.proportion,
                    typeProduct = this.typeProduct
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
                var request = new RestRequest("/api/Product/Update", Method.Put);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Product
                {
                    id = this.id,
                    code = this.code,
                    name = this.name,
                    unitId = this.unitId,
                    unitName = this.unitName,
                    priceInput = this.priceInput,
                    priceOutput = this.priceOutput,
                    proportion = this.proportion,
                    typeProduct = this.typeProduct
                };

                request.AddJsonBody(bodyData);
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
                var request = new RestRequest($"/api/Product/UpdateStatus?id={this.id}&status=false", Method.Put);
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

    }
}
