using Google.Protobuf.WellKnownTypes;
using Newtonsoft.Json.Linq;
using RestSharp;
using SGS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Method = RestSharp.Method;

namespace SGS
{
    public partial class frmLogin : Form
    {
        #region declare objects
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        private Thread threadToken;
        private int tmpCount = 0;
        public static string MACPC = "";
        private SGS.Models.Scale_Offline objScale_Offile = new Models.Scale_Offline();
        #endregion

        #region method frmLogin
        public frmLogin()
        {
            InitializeComponent();
        }
        #endregion

        #region method frmLogin_Load
        private void frmLogin_Load(object sender, EventArgs e)
        {
            MACPC = GetSerialNumberAddress();
            if (!File.Exists(@"C:\TVS\Config\Params.xml"))
            {
                System.IO.Directory.CreateDirectory(@"C:\TVS\Config");
                File.Copy("Params.xml", @"C:\TVS\Config\Params.xml", true);
            }
            if (!File.Exists(@"C:\TVS\Config\ParamsSystem.xml"))
            {
                System.IO.Directory.CreateDirectory(@"C:\TVS\Config");
                File.Copy("ParamsSystem.xml", @"C:\TVS\Config\ParamsSystem.xml", true);
            }
            Common.api = this.objConfigXMLSystem.GetKey("Api");    
            
            
            Common.cloudMode = false;
           

            string strServer = "", strUid = "", strPwd = "", strDatabase = "";
            try
            {
                strServer = this.objConfigXMLSystem.GetKey("Server");
            }
            catch
            {
                strServer = "";
            }

            try
            {
                strUid = this.objConfigXMLSystem.GetKey("Uid");
            }
            catch
            {
                strUid = "";
            }

            try
            {
                strPwd = this.objConfigXMLSystem.GetKey("Pwd");
            }
            catch
            {
                strPwd = "";
            }

            try
            {
                strDatabase = this.objConfigXMLSystem.GetKey("Database");
            }
            catch
            {
                strDatabase = "";
            }

            if (strServer.Trim() != "" && strUid.Trim() != "" && strPwd.Trim() != "" && strDatabase.Trim() != "")
            { 
                Function_Offline.SQL_CON =
                    "Server=" + strServer.Trim() +
                    ";Database=" + strDatabase.Trim() +
                    ";User Id=" + strUid.Trim() +
                    ";Password=" + strPwd +
                    ";TrustServerCertificate=True;";

                try
                {
                    Function_Offline.PATH_URL = this.objConfigXMLSystem.GetKey("PathUrl");
                }
                catch
                {
                    Function_Offline.PATH_URL = "";
                }

                this.lblModel.Visible = true;
                this.lblModel.Text = "Đăng nhập vào hệ thống " + Common.cloudMode.ToString().Replace("True", "Online").Replace("False", "Offline");
            }
            else
            { 
                Function_Offline.SQL_CON = "";
                this.lblModel.Visible = false;
            }
        }
        #endregion

        #region method btnLogin_Click
        private void btnLogin_Click(object sender, EventArgs e)
        { 
            {
                this.onLogin_Offline();
            }
        }
        #endregion

        #region method GetSerialNumberAddress
        public string GetSerialNumberAddress()
        {
            String serialNumber = string.Empty;
            try
            {
                ManagementObjectSearcher moSearcher = new
                    ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");

                foreach (ManagementObject wmi_HD in moSearcher.Get())
                {
                    serialNumber = wmi_HD["SerialNumber"].ToString()?.Replace(" ","");
                    if(!String.IsNullOrEmpty(serialNumber)) break;
                }
            }
            catch (Exception ex)
            {
                 
            }
            return serialNumber;
            //NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            //String sMacAddress = string.Empty;
            //foreach (NetworkInterface adapter in nics)
            //{
            //    if (sMacAddress == String.Empty)// only return MAC Address from first card
            //    {
            //        IPInterfaceProperties properties = adapter.GetIPProperties();
            //        sMacAddress = adapter.GetPhysicalAddress().ToString();
            //    }
            //}
            //return sMacAddress;
        }
        #endregion

        #region method onLogin
        private void onLogin()
        {
            if (this.txtPass.Text == "" || this.txtPass.Text == "")
            {
                this.lblMsg.Text = "Thông tin đăng nhập không hợp lệ";
                return;
            }

            string msg = "";
            this.lblMsg.Text = "";
            Common.access_token = this.login(ref msg);
            if (Common.access_token != "")
            {
                objConfigXMLSystem.UpdateKey("SysR", this.ckbSysR.Checked.ToString());
                objConfigXMLSystem.UpdateKey("SysA", EncryptionDecryption.EncryptString(this.txtAcc.Text.Trim()));
                objConfigXMLSystem.UpdateKey("SysP", EncryptionDecryption.EncryptString(this.txtPass.Text.Trim()));

                Common.userName = this.txtAcc.Text.Trim();
                this.Hide();
                frmMain objFrmMain = new frmMain();
                objFrmMain.Show();

                this.timer1.Interval = 1000 * 60 * 30;
                this.timer1.Enabled = true;
                this.timer1.Start();
            }
            else
            {
                this.lblMsg.Text = msg;
            }
        }
        #endregion

        #region method onLogin_Offline
        private void onLogin_Offline()
        {
            //lrVYthJzmbOagOhJSsJ4jw==
            var test = EncryptionDecryption.EncryptString(this.txtPass.Text.Trim());
            //var checkKey = this.DecryptString(this.objConfigXMLSystem.GetKey("KeySoft")) == MACPC;
            //if (!checkKey)
            //{
            //    this.lblMsg.Text = "Phần mềm chưa được kích hoạt";
            //    this.lbMac.Text = MACPC;
            //    return;
            //}
            if (this.txtPass.Text == "" || this.txtPass.Text == "")
            {
                this.lblMsg.Text = "Thông tin đăng nhập không hợp lệ";
                return;
            }

            Account_Offline objAccount_Offline = new Account_Offline();
            string msg = "", fullName = "", Permisstion = "";
            this.lblMsg.Text = "";
            msg = objAccount_Offline.login(this.txtAcc.Text, this.txtPass.Text, ref fullName, ref Permisstion);
            if (msg == "OK")
            {
                objConfigXMLSystem.UpdateKey("SysR", this.ckbSysR.Checked.ToString());
                objConfigXMLSystem.UpdateKey("SysA", EncryptionDecryption.EncryptString(this.txtAcc.Text.Trim()));
                objConfigXMLSystem.UpdateKey("SysP", EncryptionDecryption.EncryptString(this.txtPass.Text.Trim()));

                Common.userName = this.txtAcc.Text.Trim();
                this.Hide();
                frmMain objFrmMain = new frmMain();
                objFrmMain.Show();
                objAccount_Offline.checkDatabaseField("SyncStatus");
                objAccount_Offline.checkDatabaseField("ServerScaleId");
                this.timerSync.Interval = 1000 * 60 * 3;
                this.timerSync.Enabled = true;
                this.timerSync.Start();
            }
            else
            {
                this.lblMsg.Text = msg;
            }
        }
        public string DecryptString(string text)
        {
            try
            {
                byte[] iv = new byte[16];
                byte[] buffer = Convert.FromBase64String(text);
                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes("phongkarate2022@0987678768887788");
                    aes.IV = iv;
                    ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                    using (MemoryStream ms = new MemoryStream(buffer))
                    {
                        using (CryptoStream cryptoStream = new CryptoStream((Stream)ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader((Stream)cryptoStream))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        #endregion

        #region method login
        private string login(ref string msg)
        {
            string tmp_Token = "";
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/api/Account/Login", Method.Post);
                request.AddHeader("Content-Type", "application/json");

                string body = "";

                body = "{";
                body += "\n";
                body += "\"username\": \"" + this.txtAcc.Text.Trim() + "\",";
                body += "\n";
                body += "\"password\": \"" + this.txtPass.Text.Trim() + "\"";
                body += "\n";
                body += "}";

                request.AddStringBody(body, DataFormat.Json);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                if (jo["access_token"].ToString() != "")
                {
                    tmp_Token = jo["access_token"].ToString();
                    Common.refreshToken = jo["refreshToken"].ToString();
                }
                else
                {
                    msg = jo["message"].ToString();
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return tmp_Token;
        }
        #endregion

        #region method refreshToken
        private void refreshToken(string accessToken, string refreshToken)
        {            
            var options = new RestClientOptions(Common.api)
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            var request = new RestRequest("/api/Account/RefreshToken", Method.Post);
            request.AddHeader("Content-Type", "application/json");

            string body = "";

            body = "{";
            body += "\n";
            body += "\"accessToken\": \"" + accessToken.Trim() + "\",";
            body += "\n";
            body += "\"refreshToken\": \"" + refreshToken.Trim() + "\"";
            body += "\n";
            body += "}";

            request.AddStringBody(body, DataFormat.Json);
            RestResponse response = client.Execute(request);
            string data = response.Content;
            var jo = JObject.Parse(response.Content);

            if (jo["access_token"].ToString() != "")
            {
                Common.access_token = jo["access_token"].ToString();
                Common.refreshToken = jo["refreshToken"].ToString();
            }
        }
        #endregion  

        #region method txtAcc_TextChanged
        private void txtAcc_TextChanged(object sender, EventArgs e)
        {
            this.lblMsg.Text = "";
        }
        #endregion

        #region method txtPass_TextChanged
        private void txtPass_TextChanged(object sender, EventArgs e)
        {
            this.lblMsg.Text = "";
        }
        #endregion

        #region method txtAcc_KeyDown
        private void txtAcc_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtAcc.Text != "" && e.KeyCode == Keys.Enter)
            {
                if (this.txtPass.Text.Trim()  == "")
                {
                    this.txtPass.Focus();
                }
                else
                {
                    this.btnLogin.PerformClick();
                }
            }
        }
        #endregion

        #region method txtPass_KeyDown
        private void txtPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtPass.Text != "" && e.KeyCode == Keys.Enter)
            {
                this.btnLogin.PerformClick();
            }
        }
        #endregion

        #region method timer1_Tick
        private void timer1_Tick(object sender, EventArgs e)
        {
            this.refreshToken(Common.access_token, Common.refreshToken);
        }
        #endregion

        #region method frmLogin_Shown
        private void frmLogin_Shown(object sender, EventArgs e)
        {
            try
            {
                this.ckbSysR.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("SysR"));
                if (this.ckbSysR.Checked)
                {
                    this.txtAcc.Text = EncryptionDecryption.DecryptString(this.objConfigXMLSystem.GetKey("SysA"));
                    this.txtPass.Text = EncryptionDecryption.DecryptString(this.objConfigXMLSystem.GetKey("SysP"));
                    //this.onLogin();
                }
            }
            catch
            {

            }
        }
        #endregion

        #region method lblModel_Click
        private void lblModel_Click(object sender, EventArgs e)
        {
            if (this.tmpCount < 10)
            {
                this.tmpCount = this.tmpCount + 1;
            }
            else
            {
                string tmlMsg = "Bạn có muốn chuyển hệ thống "+Common.cloudMode.ToString().Replace("True","Online").Replace("False", "Offline") + " sang "+(!Common.cloudMode).ToString().Replace("True", "Online").Replace("False", "Offline");
                if (MessageBox.Show(tmlMsg, "Xác nhận", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.objConfigXMLSystem.UpdateKey("cloudMode",(!Common.cloudMode).ToString());
                    Common.cloudMode = !Common.cloudMode;
                    this.tmpCount = 0;
                }
                else
                {
                    this.tmpCount = 0;
                }
                this.lblModel.Text = "Đăng nhập vào hệ thống "+ Common.cloudMode.ToString().Replace("True", "Online").Replace("False", "Offline");
            }
        }
        #endregion

        #region method lbMac_Click
        private void lbMac_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(this.lbMac.Text);
        }
        #endregion

        #region method timerSync_Tick
        private void timerSync_Tick(object sender, EventArgs e)
        {
            var sync = false;
            bool.TryParse(this.objConfigXMLSystem.GetKey("autoSync"), out sync);
            if (sync)
            {
                this.SyncDataOffline();
            }
            
        }
        #endregion

        #region method SyncDataOffline
        public void SyncDataOffline()
        {

            try
            {
                DataTable objTableScale = this.objScale_Offile.getScaleSync(-1, "", DateTime.Now.AddDays(-3), DateTime.Now.AddDays(1), -1, "", -1);
                for (int i = 0; i < objTableScale.Rows.Count; i++)
                {
                    try
                    {
                        var scaleId = Int32.Parse(objTableScale.Rows[i]["id"]?.ToString());
                        this.objScale_Offile.SyncToServer(scaleId);
                    }
                    catch (Exception ex)
                    {

                    }

                }
            }
            catch (Exception ex)
            {

            }
        }
        #endregion
    }
}
