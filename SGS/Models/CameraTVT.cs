using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGS.Models
{
    public class CameraTVT
    {
        public int id { get; set; }
        public string name { get; set; }
        public string sndevice { get; set; }
        public string description { get; set; }
        public string guidDevice { get; set; }
        public string tcpserver { get; set; }
        public int? tcpport { get; set; }
        public string cameraUserName { get; set; }
        public string cameraPassword { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? modifiedOn { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public bool? isActive { get; set; }
        public int companyId { get; set; }
        public string groupName { get; set; }
    }
}
