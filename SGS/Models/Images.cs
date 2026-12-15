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
    public class Images
    {
        public string companyCode { get; set; }
        public string base64 { get; set; }
        public string uploadImage()
        {
            string pathUrl = "";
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

                var bodyData = new ImageDTO
                {
                    companyCode = String.IsNullOrEmpty(Common.companyCode) ? "tvs" : Common.companyCode,
                    base64 = this.base64
                };



                 




                request.AddJsonBody(bodyData);
                var response =  client.ExecutePost(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);
                
                pathUrl = jo["pathUrl"].ToString();

            }
            catch (Exception Ex)
            {

            }

            return pathUrl;
        }
    }
    public class ImageDTO
    {
        public string companyCode { get; set; }
        public string base64 { get; set; }
    }
}
