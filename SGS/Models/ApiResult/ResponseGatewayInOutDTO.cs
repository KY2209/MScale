using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGS.Models.ApiResult
{
    public class ResponseGatewayInOutDTO : BaseModelResponse
    {
        public int Id { get; set; }
        public bool IsInGateway { get; set; }
    }
    public class BaseModelResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
    }
    public class UploadImageResponseModel
    {
        public int status { get; set; }
        public string message { get; set; }
        public int id { get; set; }
        public string data { get; set; }
        public string pathUrl { get; set; }
        public string statusCode { get; set; }
    }
    public class UploadImageRequestModel
    {
        public string companyCode { get; set; }
        public string base64 { get; set; }
    }
    public class CreateVehicleImageDTO
    {
        public int GatewayInOutId { get; set; }
        public string UrlImage { get; set; }
        public string Area { get; set; }
        public string Direction { get; set; }
        public int? CompanyId { get; set; }
        public int? VehicleId { get; set; }
    }
    public class CreateScaleImageDTO
    {
        public int ScaleId { get; set; }
        public int CompanyId { get; set; }
        public string UrlImage { get; set; }
        public string Area { get; set; }
        public string Direction { get; set; }
    }
}
