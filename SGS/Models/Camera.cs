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
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using Method = RestSharp.Method;

namespace SGS.Models
{
    public  class Camera
    {
        public Bitmap captureCamera(string cameraIp, string userName, string passWord, int CameraChannel, ref string imgSigBase64)
        {
            Bitmap imgData = null;
            try
            {
                string CameraUrl = "http://" + cameraIp + $":80/cgi-bin/snapshot.cgi?channel={CameraChannel + 1}";
                if(CameraChannel == 0)
                {
                    CameraUrl = "http://" + cameraIp + ":80/cgi-bin/snapshot.cgi";

                }
               // string CameraUrl = "http://192.168.1.64:80/axis-cgi/jpg/image.cgi";
                if (string.IsNullOrEmpty(CameraUrl) == false)
                {
                    byte[] buffer = new byte[3000000];
                    int read, total = 0;
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(CameraUrl);
                    req.Credentials = new NetworkCredential(userName, passWord);

                    WebResponse resp = req.GetResponse();
                    Stream stream = resp.GetResponseStream();
                    while ((read = stream.Read(buffer, total, 1000)) != 0)
                    {
                        total += read;
                    }

                    MemoryStream memstream = new MemoryStream(buffer, 0, total);
                    Bitmap imgBmp = (Bitmap)Bitmap.FromStream(memstream);
                    System.IO.MemoryStream ms2 = new MemoryStream();
                    imgBmp.Save(ms2, ImageFormat.Jpeg);
                    byte[] byteImage2 = ms2.ToArray();
                    imgSigBase64 = Convert.ToBase64String(byteImage2);
                    imgData = imgBmp;
                }
            }
            catch (Exception ex)
            {
               // MessageBox.Show(ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return imgData;
        }
    }
}
