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
    public class Vehicle
    {
        public int id { get; set; }
        public string vehiceCode { get; set; }
        public string rfidCode { get; set; }
        public string rfidCode2 { get; set; }
        public string rfidCode3 { get; set; }
        public string driverName { get; set; }
        public string driverPhone { get; set; }
        public string transportationCompany { get; set; }
        public float? tonnageDefault { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool? isActive { get; set; }
        public int? companyId { get; set; }
        public int? vehicleTypeId { get; set; }
        public int? ticketTypeId { get; set; }

        public string keyCode { get; set; }
        public string imageBase64 { get; set; }

        public DataTable getVehicle(string Keyword, int CompanyCode)
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Vehicle?Keyword=" + Keyword + "&CompanyCode=" + CompanyCode + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Cookie", ".AspNetCore.Identity.Application=CfDJ8PQETA5BF5VMobZaeXaH4HM-XiaQAzqV6iS47ek0ejG8LldWAma0u2u9iB9cogE0qbQ6dduICPpdY5HsXbG_vmPaoUeYd2iqn2BPDi4c6WB_jpLbCRCQl5CKisElF14Ihf8MLMeqTtY7j2uL_vycR2mqPAgzY8VBM2CjC0KEh5gZ-NumtZGQqXvLdFuckSwpVCUVjsqIX5mvhcWSrEuc8WfCyzm5ZYTVDkdTTJOGCaSTEn1pOAXXJzXbn3dgkUg2QRMYzsAC_2AvP4RfiksUv3gI8AMj47OAG2pT41SvsHY5-TRXJTHyFvvDOrDvabg8qXg5VWAuF5dGvdjxToPPbjNBQT0BmpmMIYHk7xuR2eb61w_dW0E1BfXXgJT7-_YYMvNe_rmM0iLepqLKOUxyKQqqntRzaGn492Y2HTOowmMecNqNsK3J8sifqa5JBcDATi_r7Dw7oA5IjCkoXodLnmpJR3lZqpEGxZrkcM5qDI1ZIiDogGP3h-HscsuSta-LFuH_SuwjqeJrVdmOF18wOwRv6ybAl_lNtf6PAnolJOAUmIibcsKJhZ55GNMkKJt2jv2AUYDvKdvB4NK1E8xis1EhuR8cF6BfiPHt2qwHl1L9uNcQdolbTC1OBT2HXGMvr5vKqlg0LL6QrTJHZlE4ZFpG9uWIv5qpkJSQGjLBjq5kTDO_m6_4_wqsnOLBn1wh9-mSsdibiH7sb_rkM3oc81V2_Pp4nMobE5GH5fX5_BxoqFM5prW5DBM6G1yzovh3VxliIvLoBcHabKzju_IgymlDLlD5d-czQBmWF0sO4PvKSc_HsSx05z5FDndGtjlOdQ");
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var vehicleData = jo["data"].ToString();
                objTable = (DataTable)JsonConvert.DeserializeObject(vehicleData, (typeof(DataTable)));
            }
            catch
            {

            }

            return objTable;
        }

        public string getDetailByCardNo(string cardNo)
        {
            string tmpValue = "";
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Vehicle/GetDetailByCardNo?cardNo=" + cardNo.Trim(), Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                if (data.Trim() != "")
                {
                    var jo = JObject.Parse(response.Content);
                    tmpValue = jo["vehiceCode"].ToString();
                }
            }
            catch (Exception Ex)
            {

            }

            return tmpValue;
        }
        

        public List<Vehicle> getVehicleAsList(string Keyword, int CompanyCode)
        {
            List<Vehicle> objListVehicle = new List<Vehicle>();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Vehicle?Keyword=" + Keyword + "&CompanyCode=" + CompanyCode + "&Page=1&PageSize=100000", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Cookie", ".AspNetCore.Identity.Application=CfDJ8PQETA5BF5VMobZaeXaH4HM-XiaQAzqV6iS47ek0ejG8LldWAma0u2u9iB9cogE0qbQ6dduICPpdY5HsXbG_vmPaoUeYd2iqn2BPDi4c6WB_jpLbCRCQl5CKisElF14Ihf8MLMeqTtY7j2uL_vycR2mqPAgzY8VBM2CjC0KEh5gZ-NumtZGQqXvLdFuckSwpVCUVjsqIX5mvhcWSrEuc8WfCyzm5ZYTVDkdTTJOGCaSTEn1pOAXXJzXbn3dgkUg2QRMYzsAC_2AvP4RfiksUv3gI8AMj47OAG2pT41SvsHY5-TRXJTHyFvvDOrDvabg8qXg5VWAuF5dGvdjxToPPbjNBQT0BmpmMIYHk7xuR2eb61w_dW0E1BfXXgJT7-_YYMvNe_rmM0iLepqLKOUxyKQqqntRzaGn492Y2HTOowmMecNqNsK3J8sifqa5JBcDATi_r7Dw7oA5IjCkoXodLnmpJR3lZqpEGxZrkcM5qDI1ZIiDogGP3h-HscsuSta-LFuH_SuwjqeJrVdmOF18wOwRv6ybAl_lNtf6PAnolJOAUmIibcsKJhZ55GNMkKJt2jv2AUYDvKdvB4NK1E8xis1EhuR8cF6BfiPHt2qwHl1L9uNcQdolbTC1OBT2HXGMvr5vKqlg0LL6QrTJHZlE4ZFpG9uWIv5qpkJSQGjLBjq5kTDO_m6_4_wqsnOLBn1wh9-mSsdibiH7sb_rkM3oc81V2_Pp4nMobE5GH5fX5_BxoqFM5prW5DBM6G1yzovh3VxliIvLoBcHabKzju_IgymlDLlD5d-czQBmWF0sO4PvKSc_HsSx05z5FDndGtjlOdQ");
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var vehicleData = jo["data"].ToString();
                objListVehicle = JsonConvert.DeserializeObject<List<Vehicle>>(vehicleData);
            }
            catch (Exception Ex)
            {

            }

            return objListVehicle;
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
                var request = new RestRequest("/api/Vehicle/Create", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Vehicle
                {
                    vehiceCode = this.vehiceCode,
                    rfidCode = this.rfidCode,
                    driverName = this.driverName,
                    driverPhone = this.driverPhone,
                    transportationCompany = this.transportationCompany,
                    tonnageDefault = this.tonnageDefault,
                    ticketTypeId = this.ticketTypeId
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = int.Parse(jo["id"].ToString());
                statusCode = jo["statusCode"].ToString();

            }
            catch (Exception ex)
            {
                statusCode = ex.Message;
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
                var request = new RestRequest("/api/Vehicle/Update", Method.Put);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Vehicle
                {
                    id = this.id,
                    vehiceCode = this.vehiceCode,
                    rfidCode = this.rfidCode,
                    driverName = this.driverName,
                    driverPhone = this.driverPhone,
                    transportationCompany = this.transportationCompany,
                    tonnageDefault = this.tonnageDefault,
                    isActive = true,
                    ticketTypeId = this.ticketTypeId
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

        public string getLicensePlate(ref string statusCode)
        {
            string tmpValue = "";
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                //var request = new RestRequest("https://46e2-14-163-112-226.ngrok-free.app/api/LicensePlate/getLicensePlate", Method.Post);
                var request = new RestRequest("http://192.168.1.200:8082/api/LicensePlate/getLicensePlate", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Vehicle
                {
                    keyCode = this.keyCode,
                    imageBase64 = this.imageBase64
                };

                request.AddJsonBody(bodyData);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                tmpValue = jo["licensePlate"].ToString();
                statusCode = jo["statusCode"].ToString();

            }
            catch
            {

            }

            return tmpValue;
        }

        public DataTable getTicketType()
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/TicketType?Page=1&PageSize=100", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);

                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                var ticketTypeData = jo["data"].ToString();
                objTable = (DataTable)JsonConvert.DeserializeObject(ticketTypeData, (typeof(DataTable)));

            }
            catch (Exception Ex)
            {

            }

            return objTable;
        }
    }
}