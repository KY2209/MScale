using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace SGS.Models
{
    class Function_Offline
    {
        #region declare objects
        //public static string SQL_CON = "Server = KHOATVS\\SQL2005; uid = sa; pwd = khoanv; DATABASE = TVS_SCALE_OFFLINE";
        public static string SQL_CON = "";
        public static string PATH_URL = "";
        #endregion

        #region method CryptographyMD5
        public static string CryptographyMD5(string source)
        {
            System.Security.Cryptography.MD5CryptoServiceProvider objMD5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(source);
            byte[] bytHash = objMD5.ComputeHash(buffer);
            string result = "";
            foreach (byte a in bytHash)
            {
                result += int.Parse(a.ToString(), System.Globalization.NumberStyles.HexNumber).ToString();
            }
            return result;
        }
        #endregion
    }
}
