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
    public class Account
    {
        public string id { get; set; }
        public string userName { get; set; }
        public string fullName { get; set; }
        public DateTime? dob { get; set; }
        public string companyCode { get; set; }
        public string normalizedUserName { get; set; }
        public string email { get; set; }
        public string normalizedEmail { get; set; }
        public string emailConfirmed { get; set; }
        public string passwordHash { get; set; }
        public string securityStamp { get; set; }
        public string concurrencyStamp { get; set; }
        public string phoneNumber { get; set; }
        public bool phoneNumberConfirmed { get; set; }
        public bool twoFactorEnabled { get; set; }
        public string lockoutEnd { get; set; }
        public bool lockoutEnabled { get; set; }
        public int companyId { get; set; }
        public int accessFailedCount { get; set; }

        public void getUserInfo()
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("api/Account/GetUserInfo", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);
                var jo = JObject.Parse(response.Content);

                this.id = jo["id"].ToString();
                this.userName = jo["userName"].ToString();
                this.fullName = jo["fullName"].ToString();
                this.dob = DateTime.Parse(jo["dob"].ToString());
                this.companyCode = jo["companyCode"].ToString();
                this.normalizedUserName = jo["normalizedUserName"].ToString();
                this.email = jo["email"].ToString();
                this.normalizedEmail = jo["normalizedEmail"].ToString();
                this.emailConfirmed = jo["emailConfirmed"].ToString();
                this.passwordHash = jo["passwordHash"].ToString();
                this.securityStamp = jo["securityStamp"].ToString();
                this.concurrencyStamp = jo["concurrencyStamp"].ToString();
                this.phoneNumber = jo["phoneNumber"].ToString();
                this.phoneNumberConfirmed = bool.Parse(jo["phoneNumberConfirmed"].ToString());
                this.twoFactorEnabled = bool.Parse(jo["twoFactorEnabled"].ToString());
                this.lockoutEnd = jo["lockoutEnd"].ToString();
                this.lockoutEnabled = bool.Parse(jo["lockoutEnabled"].ToString());
                this.companyId = int.Parse(jo["companyId"].ToString());
                this.accessFailedCount = int.Parse(jo["accessFailedCount"].ToString());
            }
            catch (Exception Ex)
            {

            }
        }

        public int updateLogo(string companyCode, string base64, string folderName, ref string statusCode)
        {
            int tmpValue = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/UploadImage/upload", Method.Post);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                request.AddHeader("Content-Type", "application/json");

                var bodyData = new Logo
                {
                    companyCode = companyCode,
                    base64 = base64,
                    folderName = folderName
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

    class Logo
    {
        public string companyCode { get; set; }
        public string base64 { get; set; }
        public string folderName { get; set; }
    }
}
