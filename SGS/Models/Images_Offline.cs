using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace SGS.Models
{
    public class Images_Offline
    {
        public string scaleId { get; set; }
        public string companyCode { get; set; }
        public string base64 { get; set; }

        public string uploadImage(int poss)
        {
            string pathUrl = Function_Offline.PATH_URL+"\\" + poss.ToString() + "_" + this.scaleId.ToString()+DateTime.Now.ToString("ddMMyyyyHHmmsstt")+ ".png";
            try
            {
                byte[] bytes = Convert.FromBase64String(this.base64);

                Image image;
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    image = Image.FromStream(ms);
                    image.Save(pathUrl, System.Drawing.Imaging.ImageFormat.Png);
                }

                //image.Save(pathUrl, System.Drawing.Imaging.ImageFormat.Jpeg);
            }
            catch (Exception Ex)
            {

            }

            return pathUrl;
        }
    }
}
