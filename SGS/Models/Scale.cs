using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using Method = RestSharp.Method;

namespace SGS.Models
{
    public class Scale
    {
        public int id { get; set; }
        public int customerId { get; set; }
        public string customerName { get; set; }
        public string customerAddress { get; set; }
        public string customerPhone { get; set; } 
        public int productId { get; set; }
        public string productName { get; set; }
        public float productNumber { get; set; }
        public float productPrice { get; set; }
        public float productMoney { get; set; }
        public string driverName { get; set; }
        public string vehicle { get; set; }
        public DateTime? timeIn { get; set; }
        public float weightIn { get; set; }
        public DateTime? timeOut { get; set; }
        public float weightOut { get; set; }
        public float proportion { get; set; }
        public float exchange { get; set; }
        public string note { get; set; }
        public int typeId { get; set; }
        public string topSeal { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool isActive { get; set; }
        public int companyId { get; set; }
        public float totalMoney { get; set; }
        public float moneyPayment { get; set; }
        public float moneyDiscount { get; set; }
        public float moneyDebt { get; set; }
        public string statusPayment { get; set; }
        public float weightImpurity { get; set; }

        public int Create(ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale/Create", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Scale
                {
                    customerId = this.customerId,
                    customerName = this.customerName,
                    customerAddress = this.customerAddress,
                    customerPhone = this.customerPhone,
                    productId = this.productId,
                    productName = this.productName,
                    productNumber = this.productNumber,
                    productPrice = this.productPrice,
                    productMoney = this.productMoney,
                    driverName = this.driverName,
                    vehicle = this.vehicle,
                    timeIn = this.timeIn,
                    weightIn = this.weightIn,
                    timeOut = this.timeOut,
                    weightOut = this.weightOut,
                    proportion = this.proportion,
                    exchange = this.exchange,
                    note = this.note,
                    typeId = this.typeId,
                    topSeal = this.topSeal
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = int.Parse(jo["id"].ToString());
                statusCode = jo["statusCode"].ToString();

            }
            catch
            {

            }

            return tmpValue;
        }

        public  void CloneScaleIn(int idScale)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest($"/api/Scale/CloneScaleIn?id={idScale}", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                 
                 
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);
                 

            }
            catch
            {

            }
             
        }
        public int CreateByBSXDetect(ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale/CreateByBSXDetect", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Scale
                {
                    customerId = this.customerId,
                    customerName = this.customerName,
                    customerAddress = this.customerAddress,
                    customerPhone = this.customerPhone,
                    productId = this.productId,
                    productName = this.productName,
                    productNumber = this.productNumber,
                    productPrice = this.productPrice,
                    productMoney = this.productMoney,
                    driverName = this.driverName,
                    vehicle = this.vehicle,
                    timeIn = this.timeIn,
                    weightIn = this.weightIn,
                    timeOut = this.timeOut,
                    weightOut = this.weightOut,
                    proportion = this.proportion,
                    exchange = this.exchange,
                    note = this.note,
                    typeId = this.typeId,
                    topSeal = this.topSeal
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = int.Parse(jo["id"].ToString());
                statusCode = jo["statusCode"].ToString();

            }
            catch
            {

            }

            return tmpValue;
        }
        public CustomerDetails getCustomerByBsx(string bsx)
        {
            CustomerDetails customerDetails = new CustomerDetails();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Customer/GetDetailByBSX?bsx=" + bsx, Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;

                customerDetails = JsonConvert.DeserializeObject<CustomerDetails>(data);
                 

               
            }
            catch (Exception Ex)
            {

            }
            return customerDetails;
        }

        public int Update(ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale/Update", Method.Put);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Scale
                {
                    id = this.id,
                    customerId = this.customerId,
                    customerName = this.customerName,
                    customerAddress = this.customerAddress,
                    customerPhone = this.customerPhone,
                    productId = this.productId,
                    productName = this.productName,
                    productNumber = this.productNumber,
                    productPrice = this.productPrice,
                    productMoney = this.productMoney,
                    driverName = this.driverName,
                    vehicle = this.vehicle,
                    timeIn = this.timeIn,
                    weightIn = this.weightIn,
                    timeOut = this.timeOut,
                    weightOut = this.weightOut,
                    proportion = this.proportion,
                    exchange = this.exchange,
                    note = this.note,
                    typeId = this.typeId,
                    topSeal = this.topSeal,
                    weightImpurity = this.weightImpurity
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
        public int UpdateScaleChange(Scale scale,ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                scale.exchange = float.IsInfinity(scale.exchange) || float.IsNaN(scale.exchange)  ? 0  : scale.exchange;
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale/Update-By-Admin", Method.Put);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");
 

                request.AddJsonBody(scale);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = this.id;
                statusCode = jo["statusCode"].ToString();

            }
            catch(Exception ex)
            {
                statusCode = ex.Message;
            }

            return tmpValue;
        }

        public int Delete(ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale/Delete?id="+ this.id, Method.Delete);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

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

        public DataTable getScale(int TypeScale, string Keyword, string FromDate, string ToDate, int CustomerId, string VehicleSearch, int StatusScale)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale?TypeScale="+ TypeScale + "&Keyword=" + Keyword + "&FromDate=" + FromDate + "&ToDate="+ ToDate + "&CustomerId=" + CustomerId.ToString() + "&VehicleSearch=" + VehicleSearch + "&StatusScale="+ StatusScale + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var scaleData = jo["data"].ToString();
                //var listCustomer = JsonConvert.DeserializeObject<List<Scale>>(scaleData);
                objTable = (DataTable)JsonConvert.DeserializeObject(scaleData, (typeof(DataTable)));
            }
            catch
            {

            }

            return objTable;
        }
        public DataTable getScaleFilterOut(int TypeScale, string Keyword, string FromDate, string ToDate, int CustomerId, string VehicleSearch, int StatusScale)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale/GetAllFilterOut?TypeScale=" + TypeScale + "&Keyword=" + Keyword + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&CustomerId=" + CustomerId.ToString() + "&VehicleSearch=" + VehicleSearch + "&StatusScale=" + StatusScale + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var scaleData = jo["data"].ToString();
                //var listCustomer = JsonConvert.DeserializeObject<List<Scale>>(scaleData);
                objTable = (DataTable)JsonConvert.DeserializeObject(scaleData, (typeof(DataTable)));
            }
            catch
            {

            }

            return objTable;
        }
        public DataTable GetAllBillDetailByScaleId(int scaleId, ref float totalMoney, ref float moneyPayment, ref float moneyDebt)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Bill/GetAllBillDetailByScaleId?scaleId=" + scaleId, Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var scaleData = jo["scale"].ToString();
                dynamic scaleData1 = JObject.Parse(scaleData);
                totalMoney = float.Parse(scaleData1.totalMoney.ToString());
                moneyPayment = float.Parse(scaleData1.moneyPayment.ToString());
                moneyDebt = float.Parse(scaleData1.moneyDebt.ToString());

                var scaleBillData = jo["listBills"].ToString();
                objTable = (DataTable)JsonConvert.DeserializeObject(scaleBillData, (typeof(DataTable)));
            }
            catch (Exception Ex)
            {

            }

            return objTable;
        }

        public DataTable getImages(int id)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Scale/GetImages?id=" + id.ToString(), Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);
                objTable = (DataTable)JsonConvert.DeserializeObject(response.Content, (typeof(DataTable)));
            }
            catch (Exception Ex)
            {

            }
            return objTable;
        }
        
        public int scaleImageCreate(int scaleId, string urlImage, string area, string direction)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/ScaleImage/Create", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new ScaleImage
                {
                    scaleId = scaleId,
                    urlImage = urlImage,
                    area = area,
                    direction = direction,
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                //tmpValue = int.Parse(jo["id"].ToString());

            }
            catch
            {

            }

            return tmpValue;
        }
    }

    public class ScaleImage
    {
        public int scaleId { get; set; }
        public string urlImage { get; set; }
        public string area { get; set; }
        public string direction { get; set; }
    }

    public class ImageOfScaleBill
    {
        public int id { get; set; }
        public string imageUrl { get; set; }
        public int scaleId { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string area { get; set; }
        public string direction { get; set; }
        public int companyId { get; set; }
    }
}
