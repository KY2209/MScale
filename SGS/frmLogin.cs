using Google.Protobuf.WellKnownTypes;
using Newtonsoft.Json.Linq;
using RestSharp;
using SGS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Reflection;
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

            // Giao dien hien dai: bo goc form, keo cua so, logo thuong hieu
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            this.Paint += new PaintEventHandler(this.frmLogin_Paint);
            this.Resize += new EventHandler(this.frmLogin_Resize);
            this.MouseDown += new MouseEventHandler(this.frmLogin_MouseDown);
            this.picLogo.Image = this.LoadBrandLogo();
        }
        #endregion

        #region giao dien hien dai

        /// <summary>
        /// Ve lai vien ngoai cua form cho khop voi vung bo goc.
        /// </summary>
        private void frmLogin_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(ModernTheme.Border))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.ClientSize.Width - 1, this.ClientSize.Height - 1);
            }
        }

        /// <summary>
        /// Bo goc 4 goc cua cua so khong vien.
        /// </summary>
        private void frmLogin_Resize(object sender, EventArgs e)
        {
            this.ApplyRoundedRegion(16);
        }

        /// <summary>
        /// Cat cua so theo hinh chu nhat bo goc.
        /// </summary>
        private void ApplyRoundedRegion(int radius)
        {
            if (!this.IsHandleCreated || this.Width <= 0 || this.Height <= 0)
            {
                return;
            }
            try
            {
                using (GraphicsPath path = ModernUi.RoundedRect(new Rectangle(0, 0, this.Width, this.Height), radius))
                {
                    Region region = new Region(path);
                    Region old = this.Region;
                    this.Region = region;
                    if (old != null)
                    {
                        old.Dispose();
                    }
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Cho phep giu chuot trai de di chuyen cua so khong vien.
        /// </summary>
        private void frmLogin_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ModernUi.DragMove(this);
            }
        }

        /// <summary>
        /// Cho phep giu chuot trai tren vung trang de di chuyen cua so.
        /// </summary>
        private void pnlContent_MouseDown(object sender, MouseEventArgs e)
        {
            this.frmLogin_MouseDown(sender, e);
        }

        /// <summary>
        /// Panel trai: nen gradient xanh dam va vet nhan mau do thuong hieu.
        /// </summary>
        private void pnlBrand_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = this.pnlBrand.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Brush brush = ModernUi.DiagonalGradient(rect, ModernTheme.BrandPanelFrom, ModernTheme.BrandPanelTo))
            {
                g.FillRectangle(brush, rect);
            }

            // Anh sang mem o goc tren ben trai
            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(-rect.Width / 2, -rect.Height / 4, rect.Width * 2, rect.Height);
                using (PathGradientBrush glow = new PathGradientBrush(glowPath))
                {
                    glow.CenterColor = Color.FromArgb(38, Color.White);
                    glow.SurroundColors = new Color[] { Color.FromArgb(0, Color.White) };
                    g.FillPath(glow, glowPath);
                }
            }

            // Vet nhan doc mau do SGS sat mep phai panel
            Rectangle accent = new Rectangle(rect.Width - 3, 0, 3, rect.Height);
            using (Brush accentBrush = ModernUi.DiagonalGradient(accent, ModernTheme.BrandRed, ModernTheme.BrandAccent))
            {
                g.FillRectangle(accentBrush, accent);
            }
        }

        /// <summary>
        /// Click vao nhan "Ghi nho thong tin" thi bat/tat checkbox.
        /// </summary>
        private void lblRemember_Click(object sender, EventArgs e)
        {
            this.ckbSysR.Checked = !this.ckbSysR.Checked;
        }

        /// <summary>
        /// Lay logo thuong hieu tu tai nguyen LogoSGS.png da nhung trong ung dung,
        /// neu khong co thi doc file LogoSGS.ico canh file chay.
        /// </summary>
        private Image LoadBrandLogo()
        {
            //Image fromResource = this.LoadBrandLogoFromResource();
            //if (fromResource != null)
            //{
            //    return fromResource;
            //}

            try
            {
                string path = Path.Combine(Application.StartupPath, "logombfsang.png");
                if (File.Exists(path))
                {
                    //using (Icon icon = new Icon(path))
                    //{
                    //    return icon.ToBitmap();
                    //}
                    using (var img = Image.FromFile(path))
                    {
                        return new Bitmap(img);
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        /// <summary>
        /// Doc anh PNG nam trong file .ico da nhung (ICO: 6 byte header + 16 byte thong tin anh).
        /// </summary>
        private Image LoadBrandLogoFromResource()
        {
            try
            {
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SGS.LogoSGS.png"))
                {
                    if (stream == null || stream.Length < 22)
                    {
                        return null;
                    }

                    byte[] ico = new byte[stream.Length];
                    int read = 0;
                    while (read < ico.Length)
                    {
                        int got = stream.Read(ico, read, ico.Length - read);
                        if (got <= 0)
                        {
                            break;
                        }
                        read += got;
                    }

                    int size = BitConverter.ToInt32(ico, 14);
                    int offset = BitConverter.ToInt32(ico, 18);
                    if (size <= 0 || offset <= 0 || offset + size > ico.Length)
                    {
                        return null;
                    }

                    byte[] png = new byte[size];
                    Array.Copy(ico, offset, png, 0, size);
                    using (MemoryStream ms = new MemoryStream(png))
                    {
                        using (Image decoded = Image.FromStream(ms))
                        {
                            return new Bitmap(decoded);
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region method frmLogin_Load
        private void frmLogin_Load(object sender, EventArgs e)
        {
            MACPC = GetSerialNumberAddress();
            this.lbMac.Text = MACPC;
            this.lblBrandVersion.Text = "TÀI KHOẢN NỘI BỘ - mScale · v" + Application.ProductVersion;
            if (!File.Exists(@"C:\TVS_OFFLINE\Config\Params.xml"))
            {
                System.IO.Directory.CreateDirectory(@"C:\TVS_OFFLINE\Config");
                File.Copy("Params.xml", @"C:\TVS_OFFLINE\Config\Params.xml", true);
            }
            if (!File.Exists(@"C:\TVS_OFFLINE\Config\ParamsSystem.xml"))
            {
                System.IO.Directory.CreateDirectory(@"C:\TVS_OFFLINE\Config");
                File.Copy("ParamsSystem.xml", @"C:\TVS_OFFLINE\Config\ParamsSystem.xml", true);
            }
            // Tạo thư mục Images nếu chưa có
            string imagesDirectory = @"C:\TVS_OFFLINE\Config\Images";
            if (!Directory.Exists(imagesDirectory))
            {
                Directory.CreateDirectory(imagesDirectory);
            }
            // --- BỔ SUNG: HIỂN THỊ NGÀY HẾT HẠN BẢN QUYỀN ---
            try
            {
                string keySoft = this.objConfigXMLSystem.GetKey("KeySoft");
                string decryptedText = this.DecryptString(keySoft);

                if (!string.IsNullOrEmpty(decryptedText) && decryptedText.Contains("|"))
                {
                    var parts = decryptedText.Split('|');
                    string expiryDateStr = parts[1]; // Định dạng: yyyyMMdd (Ví dụ: 20271023)

                    if (DateTime.TryParseExact(expiryDateStr, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime expiryDate))
                    {
                        // Hiển thị dạng Ngày/Tháng/Năm cho dễ đọc
                        this.lbMac.Text = "Hạn sử dụng: " + expiryDate.ToString("dd/MM/yyyy");

                        // (Tùy chọn) Nếu còn dưới 30 ngày thì đổi sang chữ màu đỏ để cảnh báo khách
                        if ((expiryDate - DateTime.Now.Date).TotalDays <= 30 && (expiryDate - DateTime.Now.Date).TotalDays >= 0)
                        {
                            this.lbMac.ForeColor = Color.Red;
                            this.lbMac.Text += " (Sắp hết hạn!)";
                        }
                        else if (DateTime.Now.Date > expiryDate.Date)
                        {
                            this.lbMac.ForeColor = Color.Red;
                            this.lbMac.Text = "Bản quyền đã hết hạn!";
                        }
                        else
                        {
                            this.lbMac.ForeColor = Color.Black;
                        }
                    }
                    else
                    {
                        this.lbMac.Text = "Hạn sử dụng: Không xác định";
                    }
                }
                else
                {
                    this.lbMac.Text = "Hạn sử dụng: Chưa kích hoạt";
                }
            }
            catch
            {
                this.lbMac.Text = "Hạn sử dụng: Lỗi đọc bản quyền";
            }




            Common.api = "https://gsks.nghean.gov.vn/api/api";    
            
            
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
                    serialNumber = wmi_HD["SerialNumber"].ToString()?.Replace(" ","").Replace(".","");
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



        #region method onLogin_Offline
        //private void onLogin_Offline()
        //{
        //    //lrVYthJzmbOagOhJSsJ4jw==
        //    var test = EncryptionDecryption.EncryptString(this.txtPass.Text.Trim());

        //    var test2 = this.DecryptString(this.objConfigXMLSystem.GetKey("KeySoft"));
        //    //0100_0000_0000_0000_8CE3_8E04_0052_1FD9
        //    //0100_0000_0000_0000_8CE3_8E04_0052_1FD9
        //    var checkKey = this.DecryptString(this.objConfigXMLSystem.GetKey("KeySoft")) == MACPC;
        //    if (!checkKey)
        //    {
        //        this.lblMsg.Text = "Phần mềm chưa được kích hoạt";
        //        this.lbMac.Text = MACPC;
        //        // Hiển thị Form popup nhập key bản quyền
        //        using (var frmActive = new FrmActive(MACPC))
        //        {
        //            if (frmActive.ShowDialog() == DialogResult.OK)
        //            {
        //                string newKey = frmActive.EnteredKey; // Lấy key người dùng vừa nhập

        //                // Lưu vào file XML cấu hình
        //                this.objConfigXMLSystem.UpdateKey("KeySoft", newKey);

        //                // Kiểm tra lại sau khi lưu
        //                if (this.DecryptString(newKey) == MACPC)
        //                {
        //                    MessageBox.Show("Kích hoạt phần mềm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //                    this.lblMsg.Text = "Đã kích hoạt";
        //                    // Tiếp tục cho ứng dụng chạy bình thường tại đây
        //                }
        //                else
        //                {
        //                    MessageBox.Show("Key kích hoạt không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    Application.Exit(); // Thoát ứng dụng nếu nhập sai
        //                    return;
        //                }
        //            }
        //            else
        //            {
        //                // Người dùng tắt form mà không nhập -> Thoát ứng dụng
        //                Application.Exit();
        //                return;
        //            }
        //        }
        //        return;
        //    }
        //    if (this.txtPass.Text == "" || this.txtPass.Text == "")
        //    {
        //        this.lblMsg.Text = "Thông tin đăng nhập không hợp lệ";
        //        return;
        //    }

        //    Account_Offline objAccount_Offline = new Account_Offline();
        //    string msg = "", fullName = "", Permisstion = "";
        //    this.lblMsg.Text = "";
        //    msg = objAccount_Offline.login(this.txtAcc.Text, this.txtPass.Text, ref fullName, ref Permisstion);
        //    if (msg == "OK")
        //    {
        //        objConfigXMLSystem.UpdateKey("SysR", this.ckbSysR.Checked.ToString());
        //        objConfigXMLSystem.UpdateKey("SysA", EncryptionDecryption.EncryptString(this.txtAcc.Text.Trim()));
        //        objConfigXMLSystem.UpdateKey("SysP", EncryptionDecryption.EncryptString(this.txtPass.Text.Trim()));

        //        Common.userName = this.txtAcc.Text.Trim();
        //        this.Hide();
        //        frmMain objFrmMain = new frmMain();
        //        objFrmMain.Show();
        //        objAccount_Offline.checkDatabaseField("SyncStatus");
        //        objAccount_Offline.checkDatabaseField("ServerScaleId");
        //        this.timerSync.Interval = 1000 * 60 * 3;
        //        this.timerSync.Enabled = true;
        //        this.timerSync.Start();
        //    }
        //    else
        //    {
        //        this.lblMsg.Text = msg;
        //    }
        //}
        private void onLogin_Offline()
        {
            //lrVYthJzmbOagOhJSsJ4jw==
            var test = EncryptionDecryption.EncryptString(this.txtPass.Text.Trim());

            var keySoft = this.objConfigXMLSystem.GetKey("KeySoft");
            var decryptedText = this.DecryptString(keySoft);

            // Kiểm tra định dạng chuỗi giải mã: MAC|YYYYMMDD
            bool checkKey = false;
            if (!string.IsNullOrEmpty(decryptedText) && decryptedText.Contains("|"))
            {
                var parts = decryptedText.Split('|');
                string macFromKey = parts[0];
                string expiryDateStr = parts[1]; // Định dạng: yyyyMMdd

                // 1. Kiểm tra MAC có khớp không
                bool isMacValid = (macFromKey == MACPC);

                // 2. Kiểm tra hạn sử dụng (trong vòng 1 năm)
                bool isNotExpired = false;
                if (DateTime.TryParseExact(expiryDateStr, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime expiryDate))
                {
                    if (DateTime.Now.Date <= expiryDate.Date)
                    {
                        isNotExpired = true;
                    }
                }

                checkKey = isMacValid && isNotExpired;
            }

            if (!checkKey)
            {
                this.lblMsg.Text = "Phần mềm chưa kích hoạt hoặc đã hết hạn (1 năm)";
                this.lbMac.Text = MACPC;

                // Hiển thị Form popup nhập key bản quyền
                using (var frmActive = new FrmActive(MACPC))
                {
                    if (frmActive.ShowDialog() == DialogResult.OK)
                    {
                        string newKey = frmActive.EnteredKey; // Lấy key người dùng vừa nhập

                        // Kiểm tra lại tính hợp lệ của key mới nhập trước khi lưu
                        string testDecrypt = this.DecryptString(newKey);
                        bool isValidNewKey = false;

                        if (!string.IsNullOrEmpty(testDecrypt) && testDecrypt.Contains("|"))
                        {
                            var testParts = testDecrypt.Split('|');
                            if (testParts[0] == MACPC && DateTime.TryParseExact(testParts[1], "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime exp) && DateTime.Now.Date <= exp.Date)
                            {
                                isValidNewKey = true;
                            }
                        }

                        if (isValidNewKey)
                        {
                            // Lưu vào file XML cấu hình
                            this.objConfigXMLSystem.UpdateKey("KeySoft", newKey);
                            MessageBox.Show("Kích hoạt phần mềm thành công (Hạn 1 năm)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.lblMsg.Text = "Đã kích hoạt";
                            // Cho phép tiếp tục luồng chạy hoặc đăng nhập
                        }
                        else
                        {
                            MessageBox.Show("Key kích hoạt không chính xác hoặc đã hết hạn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Application.Exit(); // Thoát ứng dụng nếu nhập sai
                            return;
                        }
                    }
                    else
                    {
                        // Người dùng tắt form mà không nhập -> Thoát ứng dụng
                        Application.Exit();
                        return;
                    }
                }
            }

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
                objAccount_Offline.checkDatabaseField("WeightImpurityPercent");
                objAccount_Offline.ALTERTABLE("WeightImpurity");
                objAccount_Offline.ALTERTABLE("ProductNumber");
                objAccount_Offline.EXEQUERY_ALTERTABLE("tblProduct", "MineralCode", "nvarchar(50)");
                objAccount_Offline.EXEQUERY_ALTERTABLE("tblCustomer", "OperatingEntity", "bit");
                objAccount_Offline.EXEQUERY_ALTERTABLE("tblScale", "OperatingEntityId", "int");
                objAccount_Offline.EXEQUERY_ALTERTABLE("tblScale", "OperatingEntityName", "nvarchar(500)");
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
           // this.refreshToken(Common.access_token, Common.refreshToken);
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
            // Bật form nhập key lên bất cứ lúc nào người dùng bấm vào lbMac
            using (var frmActive = new FrmActive(MACPC))
            {
                if (frmActive.ShowDialog() == DialogResult.OK)
                {
                    string newKey = frmActive.EnteredKey; // Lấy key mới người dùng nhập

                    // Kiểm tra tính hợp lệ của key mới (phải đúng MAC và chưa hết hạn)
                    string testDecrypt = this.DecryptString(newKey);
                    bool isValidNewKey = false;

                    if (!string.IsNullOrEmpty(testDecrypt) && testDecrypt.Contains("|"))
                    {
                        var testParts = testDecrypt.Split('|');
                        if (testParts[0] == MACPC && DateTime.TryParseExact(testParts[1], "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime exp) && DateTime.Now.Date <= exp.Date)
                        {
                            isValidNewKey = true;
                        }
                    }

                    if (isValidNewKey)
                    {
                        // Lưu vào file XML cấu hình
                        this.objConfigXMLSystem.UpdateKey("KeySoft", newKey);
                        MessageBox.Show("Cập nhật mã kích hoạt thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Load lại thông tin hạn sử dụng trên giao diện ngay lập tức (nếu bạn có dùng hàm hiển thị hạn dùng)
                        // ReloadExpiryDateUI(); 
                    }
                    else
                    {
                        MessageBox.Show("Mã kích hoạt không chính xác hoặc đã hết hạn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        #endregion

        #region method timerSync_Tick
        private void timerSync_Tick(object sender, EventArgs e)
        {
            var sync = false;
            bool.TryParse(this.objConfigXMLSystem.GetKey("autoSync"), out sync);
            if (sync)
            {
             //   this.SyncDataOffline();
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
