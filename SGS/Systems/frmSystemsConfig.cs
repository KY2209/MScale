using Newtonsoft.Json.Linq;
using RestSharp;
using SGS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Method = RestSharp.Method;

namespace SGS.Systems
{
    public partial class frmSystemsConfig : Form
    {
        #region declare objects
        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();
        private Account_Offline objAccount_Offline = new Account_Offline();
        #endregion

        #region method frmSystemsConfig
        public frmSystemsConfig()
        {
            InitializeComponent();
        }
        #endregion

        #region method btnSaveSystem_Click
        private void btnSaveSystem_Click(object sender, EventArgs e)
        {
            try
            {
                objConfigXMLSystem.UpdateKey("Gate", this.ckbGate.Checked.ToString());
                objConfigXMLSystem.UpdateKey("Scale", this.ckbScale.Checked.ToString());
                objConfigXMLSystem.UpdateKey("Monitor", this.ckbMonitor.Checked.ToString());

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region method frmSystemsConfig_Load
        private void frmSystemsConfig_Load(object sender, EventArgs e)
        {
            try
            {
                this.ckbGate.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("Gate"));
                this.ckbScale.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("Scale"));
                this.ckbMonitor.Checked = bool.Parse(this.objConfigXMLSystem.GetKey("Monitor"));

                this.txtServer.Text = this.objConfigXMLSystem.GetKey("Server");
                this.txtUid.Text = this.objConfigXMLSystem.GetKey("Uid");
                this.txtPwd.Text = this.objConfigXMLSystem.GetKey("Pwd");
                this.txtDatabase.Text = this.objConfigXMLSystem.GetKey("Database");

                this.txtPathUrl.Text = this.objConfigXMLSystem.GetKey("PathUrl");
                this.txtLinkFileExcel.Text = this.objConfigXMLSystem.GetKey("PathExcelOnline");
            }
            catch
            {

            }

            if (Function_Offline.SQL_CON.Trim() != "")
            {
                try
                {
                    DataTable objTableCompanyInfo = new DataTable();
                    objTableCompanyInfo = this.objAccount_Offline.getCompanyInfo();
                    if (objTableCompanyInfo.Rows.Count > 0)
                    {
                        this.txtAccOnline.Text = objTableCompanyInfo.Rows[0]["GsksUsername"].ToString().Trim();
                        this.txtPassOnline.Text = objTableCompanyInfo.Rows[0]["GsksPass"].ToString().Trim();
                    }
                }
                catch
                {

                }
            }
        }
        #endregion

        #region method frmSystemsConfig_KeyDown
        private void frmSystemsConfig_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method btnSaveDataInfo_Click
        private void btnSaveDataInfo_Click(object sender, EventArgs e)
        {
            try
            {
                string tmpSQL = "Server = " + this.txtServer.Text.Trim() + "; uid = " + this.txtUid.Text.Trim() + "; pwd = " + this.txtPwd.Text.Trim() + "; DATABASE = " + this.txtDatabase.Text.Trim();

                string msg = Account_Offline.testConnection(tmpSQL);
                if (msg == "OK")
                {
                    objConfigXMLSystem.UpdateKey("Server", this.txtServer.Text.Trim().ToString());
                    objConfigXMLSystem.UpdateKey("Uid", this.txtUid.Text.Trim().ToString());
                    objConfigXMLSystem.UpdateKey("Pwd", this.txtPwd.Text.Trim().ToString());
                    objConfigXMLSystem.UpdateKey("Database", this.txtDatabase.Text.Trim().ToString());
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region method txtFindPathUrl_Click
        private void txtFindPathUrl_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog objFolderBrowserDialog = new FolderBrowserDialog();
                objFolderBrowserDialog.ShowDialog();

                if (objFolderBrowserDialog.SelectedPath.ToString() != "")
                {
                    this.txtPathUrl.Text = objFolderBrowserDialog.SelectedPath;

                    objConfigXMLSystem.UpdateKey("PathUrl", this.txtPathUrl.Text.Trim().ToString());

                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region method btnSaveAccOnlineInfor_Click
        private void btnSaveAccOnlineInfor_Click(object sender, EventArgs e)
        {
            if (this.txtAccOnline.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin tài khoản online", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtAccOnline.Focus();
                return;
            }

            if (this.txtPassOnline.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin mật khẩu online", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPassOnline.Focus();
                return;
            }

            string tmpSQL = "Server = " + this.txtServer.Text.Trim() + "; uid = " + this.txtUid.Text.Trim() + "; pwd = " + this.txtPwd.Text.Trim() + "; DATABASE = " + this.txtDatabase.Text.Trim();

            string msg = Account_Offline.testConnection(tmpSQL);
            if (msg == "OK")
            {
                string msg1 = "";
                Common.access_token = this.login(ref msg1);
                if (Common.access_token != "")
                { 

                    int mineId = getFirstMineId(Common.enterpriseId, Common.access_token, ref msg);


                    string msg2 = Account_Offline.updateCompanyInfoGSKS(this.txtAccOnline.Text, this.txtPassOnline.Text, Common.enterpriseId, mineId);
                    if (msg2 == "OK")
                    {
                        MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(msg2, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi: "+msg1, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion
        private int getFirstMineId(int enterpriseId, string token, ref string msg)
        {
            int mineId = 0;
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest($"/Mine/enterprise/{enterpriseId}", Method.Get);

                request.AddHeader("accept", "*/*");
                request.AddHeader("Authorization", $"Bearer {token}");

                RestResponse response = client.Execute(request);

                if (response.IsSuccessful && !string.IsNullOrEmpty(response.Content))
                {
                    var jsonArray = JArray.Parse(response.Content);
                    if (jsonArray != null && jsonArray.Count > 0)
                    {
                        var firstItem = jsonArray[0];
                        if (firstItem["id"] != null)
                        {
                            mineId = firstItem["id"].Value<int>();
                        }
                    }
                    else
                    {
                        msg = "Danh sách mỏ trống.";
                    }
                }
                else
                {
                    msg = !string.IsNullOrEmpty(response.Content) ? response.Content : $"Lỗi gọi API: {response.StatusCode}";
                }
            }
            catch (Exception Ex)
            {
                msg = Ex.Message;
            }
            return mineId;
        }
        #region method login
        //private string login(ref string msg)
        //{
        //    string tmp_Token = "";
        //    try
        //    {
        //        var options = new RestClientOptions(Common.api)
        //        {
        //            MaxTimeout = -1,
        //        };
        //        var client = new RestClient(options);
        //        var request = new RestRequest("/api/Account/Login", Method.Post);
        //        request.AddHeader("Content-Type", "application/json");

        //        string body = "";

        //        body = "{";
        //        body += "\n";
        //        body += "\"username\": \"" + this.txtAccOnline.Text.Trim() + "\",";
        //        body += "\n";
        //        body += "\"password\": \"" + this.txtPassOnline.Text.Trim() + "\"";
        //        body += "\n";
        //        body += "}";

        //        request.AddStringBody(body, DataFormat.Json);
        //        RestResponse response = client.Execute(request);
        //        string data = response.Content;
        //        var jo = JObject.Parse(response.Content);

        //        if (jo["access_token"].ToString() != "")
        //        {
        //            tmp_Token = jo["access_token"].ToString();
        //            Common.refreshToken = jo["refreshToken"].ToString();
        //        }
        //        else
        //        {
        //            msg = jo["message"].ToString();
        //        }
        //    }
        //    catch (Exception Ex)
        //    {
        //        msg = Ex.Message;
        //    }
        //    return tmp_Token;
        //}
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
                var request = new RestRequest("/Auth/login", Method.Post);
                request.AddHeader("Content-Type", "application/json");

                string body = "";
                body = "{";
                body += "\n";
                body += "\"userName\": \"" + this.txtAccOnline.Text.Trim() + "\",";
                body += "\n";
                body += "\"password\": \"" + this.txtPassOnline.Text.Trim() + "\",";
                body += "\n";
                body += "\"rememberLogin\": true";
                body += "\n";
                body += "}";

                request.AddStringBody(body, DataFormat.Json);
                RestResponse response = client.Execute(request);
                string data = response.Content;
                var jo = JObject.Parse(response.Content);

                // Kiểm tra nếu trả về token
                if (jo["token"] != null && jo["token"].ToString() != "")
                {
                    tmp_Token = jo["token"].ToString();

                    // Lưu thêm enterpriseId vào Common (hoặc biến bạn muốn)
                    if (jo["user"] != null && jo["user"]["enterpriseId"] != null)
                    {
                        // Giả sử Common có khai báo biến enterpriseId (kiểu int hoặc string tùy bạn)
                        Common.enterpriseId = jo["user"]["enterpriseId"].Value<int>();
                    }
                }
                else
                {
                    // Lấy thông báo lỗi nếu có trả về từ server
                    msg = jo["message"] != null ? jo["message"].ToString() : "Đăng nhập thất bại.";
                }
            }
            catch (Exception Ex)
            {
                msg = Ex.Message;
            }
            return tmp_Token;
        }
        #endregion

        private void btnSaveExelOnline_Click(object sender, EventArgs e)
        {
            try
            {
                var linkFileExcel = this.txtLinkFileExcel.Text.Trim();
                string spreadsheetId = this.ExtractSpreadsheetIdByString(linkFileExcel);
                if (string.IsNullOrEmpty(spreadsheetId))
                {
                   spreadsheetId = linkFileExcel;
                }
                objConfigXMLSystem.UpdateKey("PathExcelOnline", spreadsheetId);

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public string ExtractSpreadsheetIdByString(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return string.Empty;

            string startMarker = "/d/";
            string endMarker = "/edit";

            int startIndex = url.IndexOf(startMarker);
            if (startIndex != -1)
            {
                startIndex += startMarker.Length;
                int endIndex = url.IndexOf(endMarker, startIndex);

                if (endIndex != -1)
                {
                    return url.Substring(startIndex, endIndex - startIndex);
                }
            }

            return string.Empty;
        }
    }
}
