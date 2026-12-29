using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Reporting.WinForms;
using NetSDKCS;
using Newtonsoft.Json;
using SGS.CameraSDK;
using SGS.Components;
using SGS.Dir;
using SGS.Models;
using SGS.Reports;
using SGS.Scale;
using Soyal_Lib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace SGS
{
    public partial class frmScaleOffline : Form
    {
       

        #region declare camera DAHUA
        public string TypeCamera = "DAHUA";
        public string DauGhiPort = "8000";
        public string PortCam1 = "8000";
        public string PortCam2 = "8000";
        public string PortCam3 = "8000";
        #endregion

        #region declare camera hik
        // Cac truong duoi day duoc dung that (xem LoadCameraHikvision + cac ham Hik...Of).
        // Da bo cac truong khong dung: iLastErr1-3, m_bRecord1-3, m_bTalk1-3,
        // lVoiceComHandle1-3, str1-3, RealData1-3, m_struPtzCfg1-3.
        private Int32 m_lUserID1 = -1;
        private bool m_bInitSDK1 = false;
        private Int32 m_lRealHandle1 = -1;

        private Int32 m_lUserID2 = -1;
        private bool m_bInitSDK2 = false;
        private Int32 m_lRealHandle2 = -1;

        private Int32 m_lUserID3 = -1;
        private bool m_bInitSDK3 = false;
        private Int32 m_lRealHandle3 = -1;

        #endregion

        #region declare objects

        private ConfigXMLSystem objConfigXMLSystem = new ConfigXMLSystem();

        private IntPtr _LoginID = IntPtr.Zero;
        private IntPtr _PlayID = IntPtr.Zero;
        private fSnapRevCallBack _SnapRevCallBack;
        private NET_DEVICEINFO_Ex _DeviceInfo = new NET_DEVICEINFO_Ex();
        private bool _IsSpanCapture = false;
        private bool UsingCamera1 = true;

        private IntPtr _LoginID2 = IntPtr.Zero;
        private IntPtr _PlayID2 = IntPtr.Zero;
        private fSnapRevCallBack _SnapRevCallBack2;
        private NET_DEVICEINFO_Ex _DeviceInfo2 = new NET_DEVICEINFO_Ex();
        private bool _IsSpanCapture2 = false;
        private bool UsingCamera2 = true;

        private IntPtr _LoginID3 = IntPtr.Zero;
        private IntPtr _PlayID3 = IntPtr.Zero;
        private fSnapRevCallBack _SnapRevCallBack3;
        private NET_DEVICEINFO_Ex _DeviceInfo3 = new NET_DEVICEINFO_Ex();
        private bool _IsSpanCapture3 = false;
        private bool UsingCamera3 = true;

        public string dataPlus = "";
        public string dataIN = "0";
        public static SerialPort objSerialPort;
        private ConfigXML objConfigXML = new ConfigXML();
        private delegate void SetTextDeleg(string text);
        private delegate void SetTextDelegateWeight(string text);

        private int scaleId = 0, currIndex = 0;

        private DateTime? timeIn;
        private int customerId = 0, customerId_IsDVKT = 0;
        private string CustomerName = "", customerAddress = "", customerPhone = "";

        private int vehicleid = 0;
        private string vehicleCode = "";

        private int productId = 0;
        private string productName = "";
        private float productPrice = 0;
        private float proportion = 0;
        private float productMoney = 0;

        private SGS.Models.Customer_Offline objCustomer = new Models.Customer_Offline();
        private SGS.Models.Vehicle_Offline objVehicle = new Models.Vehicle_Offline();
        private SGS.Models.Product_Offline objProduct = new Models.Product_Offline();

        private DataTable objTableCustomer = new DataTable();
        private DataTable objTableVehicle = new DataTable();
        private DataTable objTableProduct = new DataTable();

        private SGS.Models.Scale_Offline objScale = new Models.Scale_Offline();
        private SGS.Models.Lamp objLamp = new Models.Lamp();

        private SGS.Models.Notification objNotification = new Models.Notification();
        private Images_Offline objImages = new Images_Offline();

        private string CameraUrl1 = "", CameraUser1 = "", CameraPassword1 = "", CameraUrl2 = "", CameraUser2 = "", CameraPassword2 = "", CameraUrl3 = "", CameraUser3 = "", CameraPassword3 = "";
        private int CameraChannel1 = 0, CameraChannel2 = 0, CameraChannel3 = 0;
        private string CameraLicensePlateUrl1 = "", CameraLicensePlateUser1 = "", CameraLicensePlatePassword1 = "", CameraLicensePlateUrl2 = "", CameraLicensePlateUser2 = "", CameraLicensePlatePassword2 = "", LampIp01 = "";
        private bool SendNotifiWhenScaleComplete = false;

        bool AutoConnectScale = true;
        #endregion
       // private readonly WeighingSyncClient _syncClient = new WeighingSyncClient("https://localhost:7080", this.objConfigXMLSystem.GetKey("PathExcelOnline"));
        private WeighingSyncClient _syncClient;
        #region method frmScaleOffline
        public frmScaleOffline()
        {
            InitializeComponent();

            // Dinh dang cum hien thi so can o goc trai
            ScaleDisplayStyle.Apply(this.lblUnit, this.lblScaleInfo);

            // Dinh dang luoi phieu can
            ScaleGridStyle.Apply(this.dgvScale);

            // Phan cap mau cho cac nut
            ScaleButtonStyle.Apply(this);
        }
        #endregion

        #region method frmScaleOffline_Load
        private void frmScaleOffline_Load(object sender, EventArgs e)
        { 
            SetAutoSyncState(true);
            Common.S_UseBarrrier = bool.Parse(this.objConfigXML.GetKey("UseBarrrier"));
            Common.S_UseCamera= bool.Parse(this.objConfigXML.GetKey("UseCamera"));
            Common.S_UseCard = bool.Parse(this.objConfigXML.GetKey("UseCard"));
            Common.S_UseSensor = bool.Parse(this.objConfigXML.GetKey("UseSensor"));
            Common.S_UseLamp = bool.Parse(this.objConfigXML.GetKey("UseLamp"));
            Common.S_UseSpeak = bool.Parse(this.objConfigXML.GetKey("UseSpeak"));

            this.ckbBarrier.Checked = Common.S_UseBarrrier;
            this.ckbCamera.Checked = Common.S_UseCamera;
            this.ckbCard.Checked = Common.S_UseCard;
            this.ckbSensor.Checked = Common.S_UseSensor;
            this.ckbLamp.Checked = Common.S_UseLamp;
            this.ckbSpeak.Checked = Common.S_UseSpeak;

            string excelPath = this.objConfigXMLSystem.GetKey("PathExcelOnline");
            string apiSyncExcelPath = this.objConfigXMLSystem.GetKey("apiSyncExcelPath");
            _syncClient = new WeighingSyncClient(apiSyncExcelPath, excelPath);

            int tmpTypeScale = 0;
            try
            {
                tmpTypeScale = int.Parse(this.objConfigXML.GetKey("TypeScale"));
            }
            catch
            {
                tmpTypeScale = 0;
            }

            this.cbbType.SelectedIndex = tmpTypeScale;

            if (Common.Scale_Type == "")
            {
                Common.Scale_Type = "Nhập hàng";
            }

            this.cbbType.Text = Common.Scale_Type;

            this.setControlState(false);
            this.btnPayment.Visible = bool.Parse(this.objConfigXML.GetKey("UserDebtAndPayment"));
            this.SendNotifiWhenScaleComplete = bool.Parse(this.objConfigXML.GetKey("SendNotifiWhenScaleComplete"));

            frmScaleOffline.objSerialPort = this.serialPort1;
            this.getScaleConfig(this.serialPort1);

            if (this.ckbCamera.Checked)
            {
                this.spcMain.SplitterDistance = this.Width - 360;
                this.setWidth();

                this.TypeCamera = this.objConfigXML.GetKey("TypeCamera");
                
                if (String.IsNullOrEmpty(this.TypeCamera))
                {
                    this.TypeCamera = "DAHUA";
                }
               
                this.DauGhiPort = this.objConfigXML.GetKey("DauGhiPort");
                this.PortCam1 = this.objConfigXML.GetKey("PortCam1");
                this.PortCam2 = this.objConfigXML.GetKey("PortCam2");
                this.PortCam3 = this.objConfigXML.GetKey("PortCam3");
                //this.PortCam1 = this.DauGhiPort;
                //this.PortCam2 = this.DauGhiPort;
                if (String.IsNullOrEmpty(this.PortCam1)) { this.PortCam1 = DauGhiPort; }
                if (String.IsNullOrEmpty(this.PortCam2)) { this.PortCam2 = DauGhiPort; }
                if (String.IsNullOrEmpty(this.PortCam3)) { this.PortCam3 = DauGhiPort; }

                this.CameraUrl1 = this.objConfigXML.GetKey("CameraUrl1");
                this.CameraUser1 = this.objConfigXML.GetKey("CameraUser1");
                this.CameraPassword1 = this.objConfigXML.GetKey("CameraPassword1");
                var channel1 = this.objConfigXML.GetKey("CameraChannel1");  int.TryParse(channel1, out CameraChannel1);

                this.CameraUrl2 = this.objConfigXML.GetKey("CameraUrl2");
                this.CameraUser2 = this.objConfigXML.GetKey("CameraUser2");
                this.CameraPassword2 = this.objConfigXML.GetKey("CameraPassword2");
                var channel2 = this.objConfigXML.GetKey("CameraChannel2"); int.TryParse(channel2, out CameraChannel2);

                this.CameraUrl3 = this.objConfigXML.GetKey("CameraLicensePlateUrl1");
                this.CameraUser3 = this.objConfigXML.GetKey("CameraLicensePlateUser1");
                this.CameraPassword3 = this.objConfigXML.GetKey("CameraLicensePlatePassword1");
                var channel3 = this.objConfigXML.GetKey("CameraLicenseChannel1"); int.TryParse(channel3, out CameraChannel3);

            

                this.CameraLicensePlateUrl2 = this.objConfigXML.GetKey("CameraLicensePlateUrl2");
                this.CameraLicensePlateUser2 = this.objConfigXML.GetKey("CameraLicensePlateUser2");
                this.CameraLicensePlatePassword2 = this.objConfigXML.GetKey("CameraLicensePlatePassword2");

               

                this.startCameras();
            }
            else
            {
                this.spcMain.Panel2Collapsed = true;
                this.setWidth();
            }

            if (this.ckbLamp.Checked)
            {
               this.LampIp01 = this.objConfigXML.GetKey("LampIp01");
            }

            this.cbbStatusScale.SelectedIndex = 2;

            this.getScaleData();

            this.setDataToCustomerCollection();
            this.setDataToVehicleCollection();
            this.setDataToProductCollection();

            if (this.ckbCard.Checked)
            {
                var soyalLib = new SoyalDataReceived(8031);
                soyalLib.DoRequestAsync(sy_Callback);
               
            }
            string MachineName = Environment.MachineName;
            if (MachineName == "DESKTOP-S0V3L9J" || MachineName == "PHONGKRT" || MachineName == "DESKTOP-CJPRKR4")
            {
                lblScaleInfo.Visible = true;
                lblScaleInfo.ReadOnly = false;
            }
            if (Common.userName == "Namgiao")
            {
                lblScaleInfo.Visible = true;
                lblScaleInfo.ReadOnly = false;
            }

            this.cbbTypeIdSearch.SelectedIndex = 5;

            #region Cấu hình lưới
            try
            {
                Common.ScaleTimeIn = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTimeIn"));
                Common.ScaleWeightIn = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightIn"));
                Common.ScaleTimeOut = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTimeOut"));
                Common.ScaleWeightOut = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightOut"));
                Common.ScaleWeightImpurity = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleWeightImpurity"));
                Common.ScaleTotalMoney = bool.Parse(this.objConfigXMLSystem.GetKey("ScaleTotalMoney"));

                this.dgvScale.Columns["dgvScaleTimeIn"].Visible = Common.ScaleTimeIn;
                this.dgvScale.Columns["dgvScaleWeightIn"].Visible = Common.ScaleWeightIn;
                this.dgvScale.Columns["dgvScaleTimeOut"].Visible = Common.ScaleTimeOut;
                this.dgvScale.Columns["dgvScaleWeightOut"].Visible = Common.ScaleWeightOut;
                this.dgvScale.Columns["dgvScaleWeightImpurity"].Visible = Common.ScaleWeightImpurity;
                this.dgvScale.Columns["dgvScaleTotalMoney"].Visible = Common.ScaleTotalMoney;


                //if (Common.UseImpurity)
                //{
                //    this.dgvScale.Columns["dgvScaleProductNumber"].DefaultCellStyle.Format = "N" + Common.configVal;
                //}
                //else
                //{
                //    this.dgvScale.Columns["dgvScaleProductNumber"].DefaultCellStyle.Format = "N0";
                //}

                if (!Common.RecommendAuto) chkAutoProduct.Visible = false;
            }
            catch (Exception ex)
            {
                // Truoc day cho nay nuot loi im lang, khong biet vi sao luoi sai
                LogCommon.LogFileUtil.Write("Lỗi nạp cấu hình hiển thị lưới: " + ex.Message);
            }
            #endregion

        }
        private void SetAutoSyncState(bool isRunning)
        {
            // Lưu trạng thái vào thuộc tính Tag của button để dễ kiểm tra
            btnAutoSyncGSKS.Tag = isRunning;

            if (isRunning)
            {
                // Giao diện khi ĐANG BẬT (Màu xanh lá hoặc xanh dương)
                btnAutoSyncGSKS.Text = "Đang bật đồng bộ Sở";
                btnAutoSyncGSKS.BackColor = System.Drawing.Color.FromArgb(46, 204, 113); // Màu xanh lá tươi
                btnAutoSyncGSKS.ForeColor = System.Drawing.Color.White;

                // Nếu bạn có một Label riêng để hiển thị trạng thái:
                // lblSyncStatus.Text = "Trạng thái: Đang bật đồng bộ sở";
                // lblSyncStatus.ForeColor = System.Drawing.Color.Green;

                // Bật Timer đồng bộ của bạn lên ở đây (nếu có)
                // this.timerSync.Start();
            }
            else
            {
                // Giao diện khi ĐANG TẮT (Màu xám hoặc đỏ)
                btnAutoSyncGSKS.Text = "Đang tắt đồng bộ Sở";
                btnAutoSyncGSKS.BackColor = System.Drawing.Color.FromArgb(231, 76, 60); // Màu đỏ nhạt / cam cảnh báo
                btnAutoSyncGSKS.ForeColor = System.Drawing.Color.White;

                // Nếu bạn có một Label riêng:
                // lblSyncStatus.Text = "Trạng thái: Đang tắt đồng bộ sở";
                // lblSyncStatus.ForeColor = Color.Red;

                // Tắt Timer đồng bộ của bạn đi ở đây (nếu có)
                // this.timerSync.Stop();
            }
        }
        #endregion

        #region method getScaleData
        private void getScaleData()
        {
            try
            {
                int StatusScale = -1;
                if (this.cbbStatusScale.SelectedIndex == 2)
                {
                    StatusScale = -1;
                }
                else if (this.cbbStatusScale.SelectedIndex == 0)
                {
                    StatusScale = 1;
                }
                else if (this.cbbStatusScale.SelectedIndex == 1)
                {
                    StatusScale = 2;
                }

                int TypeScale = -1;

                if (this.cbbTypeIdSearch.SelectedIndex == 5)
                {
                    TypeScale = -1;
                }
                else
                {
                    TypeScale = this.cbbTypeIdSearch.SelectedIndex;
                }

                DataTable objTableScale = this.objScale.getScale(TypeScale, this.txtSearchKey.Text, DateTime.Now.AddDays(-2), DateTime.Now.AddHours(1), -1, "", StatusScale);
                this.dgvScale.AutoGenerateColumns = false;
                this.dgvScale.AllowUserToAddRows = false;
                if (objTableScale != null)
                {
                    this.dgvScale.DataSource = objTableScale;
                }

                if (this.dgvScale.RowCount > 0)
                {
                    this.grpScale.Text = "Phiếu cân [" + this.dgvScale.RowCount.ToString() + "]";
                }
                else
                {
                    this.grpScale.Text = "Phiếu cân";
                }
            }
            catch (Exception ex)
            {
                // Truoc day cho nay nuot loi im lang: loi truy van hoac loi du lieu khong hien ra o dau ca
                LogCommon.LogFileUtil.Write("Lỗi nạp danh sách phiếu cân: " + ex.Message);
            }
        }
        #endregion

        #region method getScaleConfig
        private void getScaleConfig(SerialPort sPort)
        {
            try
            {
                sPort.PortName = objConfigXML.GetKey("PortName");
                sPort.BaudRate = int.Parse(objConfigXML.GetKey("BaudRate"));
                sPort.DataBits = int.Parse(objConfigXML.GetKey("DataBits"));
                switch (objConfigXML.GetKey("Parity"))
                {
                    case "N": { sPort.Parity = System.IO.Ports.Parity.None; break; }
                    case "O": { sPort.Parity = System.IO.Ports.Parity.Odd; break; }
                    case "E": { sPort.Parity = System.IO.Ports.Parity.Even; break; }
                }
                switch (objConfigXML.GetKey("StopBits"))
                {
                    case "1": { sPort.StopBits = System.IO.Ports.StopBits.One; break; }
                    case "1.5": { sPort.StopBits = System.IO.Ports.StopBits.OnePointFive; break; }
                    case "2": { sPort.StopBits = System.IO.Ports.StopBits.Two; break; }
                }
                if (!sPort.IsOpen)
                {
                    sPort.Open();
                    LogCommon.LogFileUtil.Write($"Mở kết nối cân thành công");
                }
                this.btnConnectCom.Text = "Đóng kết nối cân";
            }
            catch (Exception Ex)
            {
                this.btnConnectCom.Text = "Mở kết nối cân";
                LogCommon.LogFileUtil.Write($"Lỗi cân {Ex.Message}");
            }
            finally
            {

            }
        }
        #endregion

        #region method startCameras
        private void startCameras()
        {
            if (TypeCamera == "DAHUA")
            {
                LoadCamera1();
                LoadCamera2();
                LoadCamera3();
            }
            else if(TypeCamera == "HIKVISION")
            {
                LoadCameraHikvision1();
                LoadCameraHikvision2();
                LoadCameraHikvision3();
            }
            AddRecognitionButtonsToCameras();
        }
        private void AddRecognitionButtonsToCameras()
        {
            // --- 1. Xử lý cho Camera 1 (đè lên cameraPreview1) ---
            if (cameraPreview1 != null && cameraPreview1.Controls["btnOverlayCam1"] == null)
            {
                //Button btnCam1 = new Button();
                //btnCam1.Name = "btnOverlayCam1";
                //btnCam1.Text = "Nhận diện BSX";
                //btnCam1.Size = new Size(110, 28);
                //btnCam1.Location = new Point(5, 5); // Góc trái trên cùng

                //btnCam1.BackColor = System.Drawing.Color.Indigo; // Màu Indigo chuẩn hiện đại (hoặc dùng Color.Indigo)
                //btnCam1.ForeColor = System.Drawing.Color.White;
                //btnCam1.FlatStyle = FlatStyle.Flat;
                //btnCam1.FlatAppearance.BorderSize = 0;
                //btnCam1.Cursor = Cursors.Hand;

                //// Tạo đường viền bo góc cho Button
                //int radius = 8; // Bán kính bo góc (có thể tăng giảm tùy ý)
                //System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                //path.AddArc(0, 0, radius, radius, 180, 90);
                //path.AddArc(btnCam1.Width - radius, 0, radius, radius, 270, 90);
                //path.AddArc(btnCam1.Width - radius, btnCam1.Height - radius, radius, radius, 0, 90);
                //path.AddArc(0, btnCam1.Height - radius, radius, radius, 90, 90);
                //path.CloseAllFigures();
                //btnCam1.Region = new Region(path);
                GradientButton btnCam1 = new GradientButton();
                btnCam1.Name = "btnOverlayCam1";
                btnCam1.Text = "Nhận diện biển số";
                btnCam1.Size = new Size(125, 28);
                btnCam1.Location = new Point(5, 5);

                // Thiết lập cặp màu trộn cho Cam 1
                btnCam1.ColorStart = System.Drawing.Color.Indigo; // Tím Indigo
                btnCam1.ColorEnd = System.Drawing.Color.FromArgb(59, 130, 246);   // Xanh dương hiện đại

                // Sự kiện click nhận diện Cam 1
                btnCam1.Click += (sender, e) =>
                {
                    // TODO: Viết logic gọi hàm nhận diện biển số cho Cam 1
                  //  MessageBox.Show("Đang nhận diện biển số từ Camera 1...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AppendLogSafe("Nhận diện biển số cam1..");
                    this.getLicensePlate1();

                };

                cameraPreview1.Controls.Add(btnCam1);
                btnCam1.BringToFront();
            }

            // --- 2. Xử lý cho Camera 2 (đè lên cameraPreview2) ---
            // (Giả sử tên control khung hình camera thứ 2 của bạn là cameraPreview2. Nếu khác, bạn hãy đổi tên lại cho đúng)
            //Control[] foundPreviews = this.Controls.Find("cameraPreview2", true);
            //Control camPreview2 = foundPreviews.Length > 0 ? foundPreviews[0] : null;

            if (cameraPreview2 != null && cameraPreview2.Controls["btnOverlayCam2"] == null)
            {
                //Button btnCam2 = new Button();
                //btnCam2.Name = "btnOverlayCam2";
                //btnCam2.Text = "Nhận diện BSX";
                //btnCam2.Size = new Size(110, 28);
                //btnCam2.Location = new Point(5, 5); // Góc trái trên cùng

                //btnCam2.BackColor = System.Drawing.Color.Indigo; // Màu Indigo chuẩn hiện đại (hoặc dùng Color.Indigo)
                //btnCam2.ForeColor = System.Drawing.Color.White;
                //btnCam2.FlatStyle = FlatStyle.Flat;
                //btnCam2.FlatAppearance.BorderSize = 0;
                //btnCam2.Cursor = Cursors.Hand;

                //int radius = 8; // Bán kính bo góc (có thể tăng giảm tùy ý)
                //System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                //path.AddArc(0, 0, radius, radius, 180, 90);
                //path.AddArc(btnCam2.Width - radius, 0, radius, radius, 270, 90);
                //path.AddArc(btnCam2.Width - radius, btnCam2.Height - radius, radius, radius, 0, 90);
                //path.AddArc(0, btnCam2.Height - radius, radius, radius, 90, 90);
                //path.CloseAllFigures();
                //btnCam2.Region = new Region(path);

                GradientButton btnCam2 = new GradientButton();
                btnCam2.Name = "btnOverlayCam2";
                btnCam2.Text = "Nhận diện biển số";
                btnCam2.Size = new Size(125, 28);
                btnCam2.Location = new Point(5, 5);

                // Thiết lập cặp màu trộn cho Cam 2
                btnCam2.ColorStart = System.Drawing.Color.Indigo; // Tím Indigo
                btnCam2.ColorEnd = System.Drawing.Color.FromArgb(59, 130, 246);   // Xanh dương hiện đại

                // Sự kiện click nhận diện Cam 2
                btnCam2.Click += (sender, e) =>
                {
                    AppendLogSafe("Nhận diện biển số cam2..");
                    this.getLicensePlate2();
                };

                cameraPreview2.Controls.Add(btnCam2);
                btnCam2.BringToFront();
            }
        }
        /// <summary>
        /// Mo ket noi va bat xem truoc cho 1 camera Dahua. camera = 1, 2 hoac 3.
        /// </summary>
        private void LoadCameraDahua(int camera)
        {
            string url = CameraUrlOf(camera);
            if (string.IsNullOrEmpty(url))
            {
                SetUsingCamera(camera, false);
                SetCameraState(camera, false);
                return;
            }

            PictureBox preview = CameraPreviewOf(camera);
            try
            {
                SetSnapRevCallback(camera, new fSnapRevCallBack(SnapRevCallBack));
                NETClient.Init(null, IntPtr.Zero, null);
                NETClient.SetSnapRevCallBack(SnapRevCallbackOf(camera), IntPtr.Zero);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            IntPtr loginId = LoginIdOf(camera);
            if (IntPtr.Zero == loginId)
            {
                // Login() nhan tham so ref, phai truyen bien chu khong truyen gia tri tra ve cua ham
                NET_DEVICEINFO_Ex deviceInfo = DeviceInfoOf(camera);
                ushort portCame = (ushort)int.Parse(PortCamOf(camera));
                loginId = NETClient.Login(url, portCame, CameraUserOf(camera), CameraPasswordOf(camera), EM_LOGIN_SPAC_CAP_TYPE.TCP, IntPtr.Zero, ref deviceInfo);
                SetDeviceInfo(camera, deviceInfo);
                SetLoginId(camera, loginId);
                if (IntPtr.Zero == loginId)
                {
                    MessageBox.Show(NETClient.GetLastError(), "Thông báo - Camera " + camera, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetUsingCamera(camera, false);
                    SetCameraState(camera, false);
                    return;
                }
                // CameraWaringOf(camera).Visible = false;
            }
            else
            {
                NETClient.Logout(loginId);
                SetLoginId(camera, IntPtr.Zero);
                preview.Refresh();
                preview.Image = null;
                preview.Refresh();
                SetSpanCapture(camera, false);
                SetCameraState(camera, false);
            }

            if (IntPtr.Zero == PlayIdOf(camera))
            {
                IntPtr playId = NETClient.RealPlay(LoginIdOf(camera), CameraChannelOf(camera), preview.Handle);
                SetPlayId(camera, playId);
                if (IntPtr.Zero == playId)
                {
                    MessageBox.Show(NETClient.GetLastError());
                    SetCameraState(camera, false);
                    return;
                }
                // Dang nhap va bat xem truoc thanh cong -> noi bat khung hinh
                SetCameraState(camera, true);
            }
            else
            {
                NETClient.StopRealPlay(PlayIdOf(camera));
                SetPlayId(camera, IntPtr.Zero);
                preview.Refresh();
                SetCameraState(camera, false);
            }
        }

        private void LoadCamera1()
        {
            LoadCameraDahua(1);
        }

        private void LoadCamera2()
        {
            LoadCameraDahua(2);
        }

        private void LoadCamera3()
        {
            LoadCameraDahua(3);
        }

        private string CameraUrlOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.CameraUrl1;
                case 2: return this.CameraUrl2;
                default: return this.CameraUrl3;
            }
        }

        private string CameraUserOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.CameraUser1;
                case 2: return this.CameraUser2;
                default: return this.CameraUser3;
            }
        }

        private string CameraPasswordOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.CameraPassword1;
                case 2: return this.CameraPassword2;
                default: return this.CameraPassword3;
            }
        }

        private int CameraChannelOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.CameraChannel1;
                case 2: return this.CameraChannel2;
                default: return this.CameraChannel3;
            }
        }

        private PictureBox CameraPreviewOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.cameraPreview1;
                case 2: return this.cameraPreview2;
                default: return this.cameraPreview3;
            }
        }

        /// <summary>
        /// Bat/tat trang thai noi bat cho 1 khung camera:
        ///   connected = true  -> dang co hinh, ve vien xanh cho noi bat
        ///   connected = false -> khong co hinh, hien anh "khong co tin hieu"
        /// </summary>
        private void SetCameraState(int camera, bool connected)
        {
            ScaleCameraHighlight.SetConnected(CameraPreviewOf(camera), connected);
        }
 

        private IntPtr LoginIdOf(int camera)
        {
            switch (camera)
            {
                case 1: return this._LoginID;
                case 2: return this._LoginID2;
                default: return this._LoginID3;
            }
        }

        private void SetLoginId(int camera, IntPtr value)
        {
            switch (camera)
            {
                case 1: this._LoginID = value; break;
                case 2: this._LoginID2 = value; break;
                default: this._LoginID3 = value; break;
            }
        }

        private IntPtr PlayIdOf(int camera)
        {
            switch (camera)
            {
                case 1: return this._PlayID;
                case 2: return this._PlayID2;
                default: return this._PlayID3;
            }
        }

        private void SetPlayId(int camera, IntPtr value)
        {
            switch (camera)
            {
                case 1: this._PlayID = value; break;
                case 2: this._PlayID2 = value; break;
                default: this._PlayID3 = value; break;
            }
        }

        private fSnapRevCallBack SnapRevCallbackOf(int camera)
        {
            switch (camera)
            {
                case 1: return this._SnapRevCallBack;
                case 2: return this._SnapRevCallBack2;
                default: return this._SnapRevCallBack3;
            }
        }

        private void SetSnapRevCallback(int camera, fSnapRevCallBack value)
        {
            switch (camera)
            {
                case 1: this._SnapRevCallBack = value; break;
                case 2: this._SnapRevCallBack2 = value; break;
                default: this._SnapRevCallBack3 = value; break;
            }
        }

        private NET_DEVICEINFO_Ex DeviceInfoOf(int camera)
        {
            switch (camera)
            {
                case 1: return this._DeviceInfo;
                case 2: return this._DeviceInfo2;
                default: return this._DeviceInfo3;
            }
        }

        private void SetDeviceInfo(int camera, NET_DEVICEINFO_Ex value)
        {
            switch (camera)
            {
                case 1: this._DeviceInfo = value; break;
                case 2: this._DeviceInfo2 = value; break;
                default: this._DeviceInfo3 = value; break;
            }
        }

        private void SetSpanCapture(int camera, bool value)
        {
            switch (camera)
            {
                case 1: this._IsSpanCapture = value; break;
                case 2: this._IsSpanCapture2 = value; break;
                default: this._IsSpanCapture3 = value; break;
            }
        }

        private void SetUsingCamera(int camera, bool value)
        {
            switch (camera)
            {
                case 1: UsingCamera1 = value; break;
                case 2: UsingCamera2 = value; break;
                default: UsingCamera3 = value; break;
            }
        }

        /// <summary>
        /// Callback cua SDK Dahua khi nhan anh chup tu camera. Hien tai khong lam gi.
        /// </summary>
        private void SnapRevCallBack(IntPtr lLoginID, IntPtr pBuf, uint RevLen, uint EncodeType, uint CmdSerial, IntPtr dwUser)
        {
            if (EncodeType == 10) //.jpg
            {
                var s1 = _LoginID;
                var s2 = _LoginID2;
                byte[] data = new byte[RevLen];
                Marshal.Copy(pBuf, data, 0, (int)RevLen);
                this.BeginInvoke(new Action(() =>
                {

                }));
            }
        }
        #endregion

        #region methods camera hikvision

        /// <summary>
        /// Mo ket noi va bat xem truoc cho 1 camera Hikvision. camera = 1, 2 hoac 3.
        /// </summary>
        private void LoadCameraHikvision(int camera)
        {
            if (string.IsNullOrEmpty(CameraUrlOf(camera)))
            {
                SetUsingCamera(camera, false);
                SetCameraState(camera, false);
                return;
            }

            if (!CHCNetSDK.NET_DVR_Init())
            {
                MessageBox.Show("NET_DVR_Init error!");
                SetCameraState(camera, false);
                return;
            }
            CHCNetSDK.NET_DVR_SetLogToFile(3, "C:\\SdkLog\\", true);

            if (HikUserIdOf(camera) < 0)
            {
                CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V30();
                Int32 userId = CHCNetSDK.NET_DVR_Login_V30(CameraUrlOf(camera), int.Parse(PortCamOf(camera)), CameraUserOf(camera), CameraPasswordOf(camera), ref DeviceInfo);
                SetHikUserId(camera, userId);
                if (userId < 0)
                {
                    MessageBox.Show("NET_DVR_Login_V30 failed, error code= " + CHCNetSDK.NET_DVR_GetLastError());
                    SetCameraState(camera, false);
                    return;
                }
            }

            if (HikRealHandleOf(camera) < 0)
            {
                CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
                lpPreviewInfo.hPlayWnd = CameraPreviewOf(camera).Handle;
                lpPreviewInfo.lChannel = CameraChannelOf(camera);
                lpPreviewInfo.dwStreamType = 1; // 0;
                lpPreviewInfo.dwLinkMode = 0;
                lpPreviewInfo.bBlocked = true;
                lpPreviewInfo.dwDisplayBufNum = 1;
                lpPreviewInfo.byProtoType = 0;
                lpPreviewInfo.byPreviewMode = 0;

                IntPtr pUser = new IntPtr();

                // bat dau livestream
                Int32 realHandle = CHCNetSDK.NET_DVR_RealPlay_V40(HikUserIdOf(camera), ref lpPreviewInfo, null, pUser);
                SetHikRealHandle(camera, realHandle);
                if (realHandle < 0)
                {
                    MessageBox.Show("NET_DVR_RealPlay_V40 failed, error code= " + CHCNetSDK.NET_DVR_GetLastError());
                    SetCameraState(camera, false);
                    return;
                }
                // Dang nhap va bat xem truoc thanh cong -> noi bat khung hinh
                SetCameraState(camera, true);
            }
            else
            {
                // tat live
                if (!CHCNetSDK.NET_DVR_StopRealPlay(HikRealHandleOf(camera)))
                {
                    MessageBox.Show("NET_DVR_StopRealPlay failed, error code= " + CHCNetSDK.NET_DVR_GetLastError());
                    SetCameraState(camera, false);
                    return;
                }
                SetHikRealHandle(camera, -1);
                SetCameraState(camera, false);
            }
        }

        private void LoadCameraHikvision1()
        {
            LoadCameraHikvision(1);
        }

        private void LoadCameraHikvision2()
        {
            LoadCameraHikvision(2);
        }

        private void LoadCameraHikvision3()
        {
            LoadCameraHikvision(3);
        }

        private string PortCamOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.PortCam1;
                case 2: return this.PortCam2;
                default: return this.PortCam3;
            }
        }

        private Int32 HikUserIdOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.m_lUserID1;
                case 2: return this.m_lUserID2;
                default: return this.m_lUserID3;
            }
        }

        private void SetHikUserId(int camera, Int32 value)
        {
            switch (camera)
            {
                case 1: this.m_lUserID1 = value; break;
                case 2: this.m_lUserID2 = value; break;
                default: this.m_lUserID3 = value; break;
            }
        }

        private bool HikInitOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.m_bInitSDK1;
                case 2: return this.m_bInitSDK2;
                default: return this.m_bInitSDK3;
            }
        }

        private void SetHikInit(int camera, bool value)
        {
            switch (camera)
            {
                case 1: this.m_bInitSDK1 = value; break;
                case 2: this.m_bInitSDK2 = value; break;
                default: this.m_bInitSDK3 = value; break;
            }
        }

        private Int32 HikRealHandleOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.m_lRealHandle1;
                case 2: return this.m_lRealHandle2;
                default: return this.m_lRealHandle3;
            }
        }

        private void SetHikRealHandle(int camera, Int32 value)
        {
            switch (camera)
            {
                case 1: this.m_lRealHandle1 = value; break;
                case 2: this.m_lRealHandle2 = value; break;
                default: this.m_lRealHandle3 = value; break;
            }
        }

        private Bitmap CaptureCameraHikvision(int channel, int m_lUserID, ref string imgSigBase64)
        {
            Bitmap bitmapResult = null;
            try
            {
                int lChannel = channel;

                CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
                lpJpegPara.wPicQuality = 0;
                lpJpegPara.wPicSize = 0xff;
                byte[] sJpegPicBuffer = new byte[65530];
                uint lbSizereturn = 0;
                uint Len = 65530;
                uint BuffSize = 65530;

                CHCNetSDK.NET_DVR_JPEGPARA strJpeg = new CHCNetSDK.NET_DVR_JPEGPARA();
                strJpeg.wPicQuality = 1;
                strJpeg.wPicSize = 2;
                uint iBufferSize = 1024 * 1024;
                byte[] sbuffer = new byte[iBufferSize];
                IntPtr bytesRerned = new IntPtr();
                if (!CHCNetSDK.NET_DVR_CaptureJPEGPicture_NEW(m_lUserID, lChannel, ref strJpeg, sbuffer, iBufferSize, ref BuffSize))
                {
                   // MessageBox.Show("NET_DVR_CaptureJPEGPicture_NEW!" + " err: " + CHCNetSDK.NET_DVR_GetLastError());
                }
                else
                {
                    var bitmap = (Bitmap)((new ImageConverter()).ConvertFrom(sbuffer));
                    System.IO.MemoryStream ms2 = new MemoryStream();
                    bitmap.Save(ms2, ImageFormat.Jpeg);
                    byte[] byteImage2 = ms2.ToArray();
                    imgSigBase64 = Convert.ToBase64String(byteImage2);
                    bitmapResult = bitmap;
                }
            }
            catch (Exception Ex)
            {
                LogCommon.LogFileUtil.Write("Lỗi chụp ảnh camera Hikvision: " + Ex.Message);
            }
            return bitmapResult;
        }
        #endregion

        #region method serialPort1_DataReceived
        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                var readMethod = this.objConfigXML.GetKey("serial_read_method");
                var lenghtSubString = 0; int.TryParse(this.objConfigXML.GetKey("serial_length_substring"), out lenghtSubString);
                var methodProcess = this.objConfigXML.GetKey("serial_process_type");
                var serialShowtextMethod = this.objConfigXML.GetKey("serial_showtext_method");
                var serial_received_line = this.objConfigXML.GetKey("serial_received_line");

                dataIN = readMethod == "readline" ? serialPort1.ReadLine() : serialPort1.ReadExisting();
                LogCommon.LogFileUtil.Write($"DataIn: {dataIN}");
                var weight = "";
                ShowWeightTX(dataIN);
                if (!this.AutoConnectScale) return;

                if (serial_received_line == "7")
                {
                    if (dataIN.Contains("=") && dataIN.Contains("kg"))
                    {
                        dataPlus = dataIN;
                        LogCommon.LogFileUtil.Write($"DataInProcess line4: {dataIN}");
                        weight = ProcessDataByType(dataIN, methodProcess, lenghtSubString);
                        dataIN = "";
                    }
                    else if (dataIN.Contains("="))
                    {
                        dataPlus = dataIN;
                    }
                    else if (dataIN.Contains("kg"))
                    {
                        dataPlus += dataIN;
                        dataIN = dataPlus;
                        LogCommon.LogFileUtil.Write($"DataInProcess line4: {dataIN}");
                        weight = ProcessDataByType(dataIN, methodProcess, lenghtSubString);
                    }
                    else
                    {
                        dataPlus += dataIN;
                        dataIN = dataPlus;
                    }
                }
                else
                    if (serial_received_line == "4")
                {
                    if (dataIN.Contains("ST") && dataIN.Contains("kg"))
                    {
                        dataPlus = dataIN;
                        LogCommon.LogFileUtil.Write($"DataInProcess line4: {dataIN}");
                        weight = ProcessDataByType(dataIN, methodProcess, lenghtSubString);
                        dataIN = "";
                    }
                    else if (dataIN.Contains("ST"))
                    {
                        dataPlus = dataIN;
                    }
                    else if (dataIN.Contains("kg"))
                    {
                        dataPlus += dataIN;
                        dataIN = dataPlus;
                        LogCommon.LogFileUtil.Write($"DataInProcess line4: {dataIN}");
                        weight = ProcessDataByType(dataIN, methodProcess, lenghtSubString);
                    }
                    else
                    {
                        dataPlus += dataIN;
                        dataIN = dataPlus;
                    }
                }
                else
                {
                    if (serial_received_line == "5") // has STX and not ETX
                    {
                        if (dataIN.Contains(""))
                        {
                            dataPlus = dataIN;
                        }
                        else if (dataIN.Contains(":"))
                        {
                            dataPlus += dataIN;
                            dataIN = dataPlus;
                            weight = ProcessDataByType(dataIN, methodProcess, lenghtSubString);
                        }
                        else
                        {
                            dataPlus += dataIN;
                            dataIN = dataPlus;
                        }
                    }
                    else
                        if (serial_received_line == "6") // Has STX () and no ETX
                        {
                            // 1. Dồn dữ liệu mới nhận vào bộ đệm
                            dataPlus += dataIN;

                            // 2. Tìm vị trí ký tự STX ()
                            int stxIndex = dataPlus.IndexOf('\x02'); // Hoặc dataPlus.IndexOf("")

                            if (stxIndex >= 0)
                            {
                                // Loại bỏ hoàn toàn rác đứng trước STX
                                if (stxIndex > 0)
                                {
                                    dataPlus = dataPlus.Substring(stxIndex);
                                }

                                // 3. Khung chuẩn )0  18300   00 có độ dài chính xác là 15 ký tự
                                int frameLength = 15;

                                if (dataPlus.Length >= frameLength)
                                {
                                    // Cắt đúng 1 gói 15 ký tự chuẩn từ STX
                                    string completeFrame = dataPlus.Substring(0, frameLength);

                                    LogCommon.LogFileUtil.Write($"DataInProcess line 622 Clean: {completeFrame}");

                                    // Trích xuất số cân
                                    weight = ProcessDataByType(completeFrame, methodProcess, lenghtSubString);

                                    // Xóa gói đã xử lý khỏi bộ đệm, giữ lại phần dữ liệu dư (nếu có)
                                    dataPlus = dataPlus.Substring(frameLength);
                                    dataIN = "";
                                }
                                else
                                {
                                    // Chưa đủ 15 ký tự -> Chờ đợt nhận tiếp theo
                                    dataIN = "";
                                }
                            }
                            else
                            {
                                // Chưa có STX trong bộ đệm -> Giữ lại tối đa 30 ký tự rác để tránh tràn bộ đệm
                                if (dataPlus.Length > 30)
                                {
                                    dataPlus = dataPlus.Substring(dataPlus.Length - 15);
                                }
                                dataIN = "";
                            }
                        }
                        else
                            if (serial_received_line == "3") // has STX and ETX
                            {
                                if (dataIN.Contains(""))
                                {
                                    dataPlus = dataIN;
                                }
                                else if (dataIN.Contains(""))
                                {
                                    dataPlus += dataIN;
                                    dataIN = dataPlus;
                                    weight = ProcessDataByType(dataIN, methodProcess, lenghtSubString);
                                }
                                else
                                {
                                    dataPlus += dataIN;
                                    dataIN = dataPlus;
                                }
                            }
                    if (dataIN.Length > 5)
                    {
                        if (serial_received_line == "2")
                        {
                            if (dataIN.Contains(""))
                            {
                                dataPlus = dataIN;
                            }
                            else
                            {
                                dataPlus += dataIN;
                                dataIN = dataPlus;
                            }
                        }
                        else if (serial_received_line == "3") // has STX and ETX
                        {
                            if (dataIN.Contains(""))
                            {
                                dataPlus = dataIN;
                            }
                            else
                            {
                                dataPlus += dataIN;
                                dataIN = dataPlus;
                            }
                        } 
                        LogCommon.LogFileUtil.Write($"DataInProcess: {dataIN}");
                        weight = ProcessDataByType(dataIN, methodProcess, lenghtSubString);
                    }
                }



                if (weight != "-1")
                {
                    LoadWeightToTextbox(weight.ToString());

                }




            }
            catch (Exception ex)
            {
                
            }
        }
        private void ShowWeightTX(string weight)
        {
            if (!string.IsNullOrEmpty(weight))
            {
                try
                {
                    this.txtWeightTX.Text = weight;
                }
                catch (Exception ex)
                {
                    this.BeginInvoke(new SetTextDelegateWeight(loadWeightTX), new object[] { weight.ToString() });
                }
            }
        }
        private void loadWeightTX(string data)
        {
            this.txtWeightTX.Text = data;
        }
        private void LoadWeightToTextbox(string weight)
        {
            var serialShowtextMethod = this.objConfigXML.GetKey("serial_showtext_method");
            if (!string.IsNullOrEmpty(weight))
            {
                try
                {
                    this.lblScaleInfo.Text = weight;
                }
                catch (Exception ex)
                {
                    this.BeginInvoke(new SetTextDeleg(si_DataReceived111), new object[] { weight.ToString() });
                }
            }
        }
        #endregion

        #region method ProcessDataOther
        private string ProcessDataByType(string indata, string type, int lengthSub)
        {
            long x = -1;

            if (indata.Length >= 7)
            {
                var serial_received_line = this.objConfigXML.GetKey("serial_received_line");
                if (serial_received_line == "2")
                {
                    indata = indata.Replace(" ", "").Replace("", "").Replace(")", "");
                    try
                    {
                        var indata1 = indata.Substring(1, lengthSub);
                        long.TryParse(indata1, out x);
                    }
                    catch (Exception)
                    {
                        return "-1";
                    }
                }
                else
                    if (type == "regex")
                    {
                        try
                        {
                            string cleanData = indata.Replace("?", "").Replace("", "").Replace("", "").Replace(")", "");
                            var matches = Regex.Matches(cleanData, @"\d+(\.\d+)?");
                            string weightStr = "";

                            // 3. Số cân luôn là chuỗi số dài nhất trong gói tin truyền về
                            foreach (Match match in matches)
                            {
                                if (match.Value.Length > weightStr.Length)
                                {
                                    weightStr = match.Value;
                                }
                            }

                            LogCommon.LogFileUtil.Write($"Regex Matched Weight: {weightStr}");

                            // 4. Chuyển thành số long
                            if (long.TryParse(weightStr, out x))
                            {
                                // Trả về số cân thành công (Ví dụ: "35870")
                                return x.ToString();
                            }
                        }
                        catch (Exception)
                        {
                            return "-1";
                        }
                    }
                    else if (type == "substring")
                    {
                        try
                        {
                            indata = indata.Replace(" ", "").Replace("", "").Replace(")", "");
                            var startIndex = 0; int.TryParse(this.objConfigXML.GetKey("serial_length_start"), out startIndex);
                            var lengthIndex = 0; int.TryParse(this.objConfigXML.GetKey("serial_length_number"), out lengthIndex);
                            var indata1 = indata.Substring(startIndex, lengthIndex);
                            long.TryParse(indata1, out x);
                        }
                        catch (Exception)
                        {
                            return "-1";
                        }
                    }
                    else if (type == "substring2")
                    {
                        try
                        {
                            var temp = indata;
                            LogCommon.LogFileUtil.Write($"temp: {temp}");
                            indata = indata.Replace("", "").Replace(")", "").Replace("?", " ");
                            LogCommon.LogFileUtil.Write($"indata rep: {indata}");
                            var startIndex = 0; int.TryParse(this.objConfigXML.GetKey("serial_length_start"), out startIndex);
                            var lengthIndex = 0; int.TryParse(this.objConfigXML.GetKey("serial_length_number"), out lengthIndex);
                            var indata1 = indata.Substring(startIndex, lengthIndex);
                            long.TryParse(indata1, out x);
                        }
                        catch (Exception)
                        {
                            return "-1";
                        }
                    }
                    else
                    {
                        try
                        {

                            var indata1 = indata.Substring(1, 7);
                            long.TryParse(indata1, out x);
                        }
                        catch (Exception)
                        {
                            return "-1";
                        }
                    }
                if (x > 0)
                {
                    return x.ToString();
                }
                else
                {
                    return "0";
                    // return "-1";
                }

            }
            return "-1";
        }
        #endregion

        #region method si_DataReceived111
        private void si_DataReceived111(string data)
        {
            this.lblScaleInfo.Text = data;
        }
        #endregion

      

        #region method btnAdd_Click
        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.setControlState(true);

            this.btnScale2.Enabled = false;
            this.txtWeight1.ReadOnly = false;

            this.btnDel.Enabled = false;
            this.btnPrint.Enabled = false;
            this.btnPayment.Enabled = false;

            this.cbbTypeIdSearch.Enabled = false;
            this.txtSearchKey.ReadOnly = true;
            this.btnSearch.Enabled = false;

            this.cbbType.Text = Common.Scale_Type;

            this.txtCustomerName.Focus();
        }
        #endregion

        #region method btnScale1_Click
        private void btnScale1_Click(object sender, EventArgs e)
        {

            this.ptbImg1.Image = null;
            this.ptbImg2.Image = null;
            this.ptbImg3.Image = null;

            if (this.cbbType.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn hình thức cân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.cbbType.Focus();
                return;
            }

            //if (this.cbbType.SelectedIndex != 2)
            //{
            //    if (this.customerId == 0)
            //    {
            //        MessageBox.Show("Bạn chưa nhập thông tin khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        this.txtCustomerName.Focus();
            //        return;
            //    }

            //    if (this.vehicleid == 0 || this.txtVehicle.Text.Trim() == "")
            //    {
            //        MessageBox.Show("Bạn chưa nhập thông tin phương tiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        this.txtVehicle.Focus();
            //        return;
            //    }

            //    if (this.productId == 0 || this.txtProductName.Text.Trim() == "")
            //    {
            //        MessageBox.Show("Bạn chưa chọn hàng hóa cần cân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        this.txtProductName.Focus();
            //        return;
            //    }
            //}
            //else
            //{
            //    if (this.txtCustomerName.Text.Trim() == "")
            //    {
            //        this.txtCustomerName.Text = "-/-";
            //    }

            //    if (this.txtVehicle.Text.Trim() == "")
            //    {
            //        MessageBox.Show("Bạn chưa nhập thông tin phương tiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        this.txtVehicle.Focus();
            //        return;
            //    }

            //    if (this.txtProductName.Text.Trim() == "")
            //    {
            //        this.txtProductName.Text = "-/-";
            //    }
            //}

            if (this.cbbType.SelectedIndex != 2)
            {
                if (this.customerId == 0)
                {
                    this.AddCustomerAuto();
                    if (this.customerId == 0)
                    {
                        MessageBox.Show("Bạn chưa nhập thông tin khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.txtCustomerName.Focus();
                        return;
                    }
                }

                if (this.vehicleid == 0 || this.txtVehicle.Text.Trim() == "")
                {
                    this.AddVehicleAuto();
                    if (this.vehicleid == 0 || this.txtVehicle.Text.Trim() == "")
                    {
                        MessageBox.Show("Bạn chưa nhập thông tin phương tiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.txtVehicle.Focus();
                        return;
                    }
                }

                if (this.productId == 0 || this.txtProductName.Text.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa chọn hàng hóa cần cân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.txtProductName.Focus();
                    return;
                }
            }
            else
            {
                if (this.txtCustomerName.Text.Trim() == "")
                {
                    this.txtCustomerName.Text = "-/-";
                }

                if (this.txtVehicle.Text.Trim() == "")
                {
                    this.AddVehicleAuto();
                    if (this.vehicleid == 0 || this.txtVehicle.Text.Trim() == "")
                    {
                        MessageBox.Show("Bạn chưa nhập thông tin phương tiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.txtVehicle.Focus();
                        return;
                    }
                }

                if (this.txtProductName.Text.Trim() == "")
                {
                    this.txtProductName.Text = "-/-";
                }
            }

            if (Common.ScaleOneTimes)
            {
                var objvehicleT = this.objVehicle.getVehicleById(this.vehicleid);
                var tonnage = 0;
                if (objvehicleT != null && objvehicleT.Rows.Count > 0)
                {
                    tonnage = objvehicleT.Rows[0]["TonnageDefault"] != DBNull.Value ? Convert.ToInt32(objvehicleT.Rows[0]["TonnageDefault"]) : 0;
                }
                else
                {
                    MessageBox.Show($"Thông tin phương tiện chưa được khai báo", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (tonnage < 10)
                {
                    MessageBox.Show($"Khối lượng bì của xe chưa được khai báo, khối lượng bì {tonnage} kg", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if(tonnage >= float.Parse(this.lblScaleInfo.Text))
                {
                    MessageBox.Show($"Khối lượng tổng nhỏ hơn khối lượng bì khai báo, khối lượng bì {tonnage} kg", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }

            if (this.cbbType.SelectedIndex != 3)
            {
                this.txtWeight1.Text = this.lblScaleInfo.Text;
            }

            if (this.txtWeight1.Text == "")
            {
                MessageBox.Show("Bạn chưa xác định khối lượng cân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtWeight1.Focus();
                return;
            }

            this.lblMsg.Text = "Đang cân, vui lòng đợi ...";
            this.lblMsg.Refresh();
            this.btnScale1.Enabled = false;

            this.scaleId = 0;

            objScale.customerId = this.customerId;
            objScale.customerName = this.CustomerName;
            objScale.customerAddress = this.customerAddress;
            objScale.customerPhone = this.customerPhone;

            if (this.cbbType.SelectedIndex == 2 && objScale.customerName == "")
            {
                this.customerId = 0;
                this.CustomerName = this.txtCustomerName.Text.Trim();
                this.customerAddress = this.txtCustomerAddress.Text.Trim();
                this.customerPhone = this.txtPhone.Text.Trim();

                objScale.customerId = this.customerId;
                objScale.customerName = this.CustomerName;
                objScale.customerAddress = this.customerAddress;
                objScale.customerPhone = this.customerPhone;
            }

            objScale.driverName = this.txtDriverName.Text;
            objScale.vehicle = this.txtVehicle.Text;

            objScale.timeIn = DateTime.Now;
            objScale.weightIn = float.Parse(this.txtWeight1.Text);
            objScale.timeOut = DateTime.Now;
            objScale.weightOut = 0;
            objScale.proportion = getProportion();//1; 
            objScale.exchange = 0;
            objScale.note = this.txtNote.Text;
            objScale.typeId = this.cbbType.SelectedIndex;
            objScale.topSeal = this.txtTopSeal.Text;

            objScale.productId = this.productId;
            objScale.productName = this.txtProductName.Text;
            objScale.productNumber = float.Parse(this.txtWeight.Text);
            objScale.productPrice = float.Parse(this.txtPrice.Text);
            // Sua loi: truoc day nhan voi chinh objScale.productMoney (luon = 0 khi tao moi)
            // nen thanh tien luon ra 0. Dung cong thuc: khoi luong x don gia.
            //objScale.productMoney = objScale.productNumber * objScale.productPrice;
            objScale.productMoney = objScale.exchange * objScale.productPrice;
            objScale.totalMoney = objScale.exchange * objScale.productPrice;
            objScale.createdBy = Common.userName;
            string statusCode = "";
            this.scaleId = objScale.Create(ref statusCode);

            if (this.scaleId > 0)
            {
                string pathUrl = "", imgSigBase64 = "";

                    //Chup va upload anh tu 3 camera
                    this.CaptureScaleImages(11, 1);

                // Cập nhật thêm đơn vị khai thác

                try
                {
                    objScale.UpdateOperatingEntity(this.scaleId,this.customerId_IsDVKT, txtDVKT.Text);
                }
                catch
                {

                }

                this.getScaleData();

                this.setControlState(false);

                this.cbbTypeIdSearch.Enabled = true;
                this.txtSearchKey.ReadOnly = false;
                this.btnSearch.Enabled = true;

                if (Common.ScaleOneTimes)
                {
                    Thread.Sleep(1);
                    this.getInfoAuto(this.scaleId);
                    //Thread.Sleep(1);
                    this.btnScale2_Click_Auto(objScale.proportion);
                }

                this.lblMsg.Text = "";
                this.lblMsg.Refresh();
            }
            else
            {
                MessageBox.Show("Quá trình cân thất bại, vui lòng kiểm tra các điều kiện cân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.btnScaleCancel.Enabled = true;
            }
        }
        #endregion
        private int getProportion()
        {
            // Doi ten bien cuc bo cho khong trung voi truong 'proportion' cua form
            int tiLe = 1;
            try
            {
                if (this.txtProportion.Text != "")
                {
                    int.TryParse(this.txtProportion.Text?.Replace(",", "").Replace(".", ""), out tiLe);
                }
            }
            catch (Exception ex)
            {
                LogCommon.LogFileUtil.Write("Lỗi đọc tỷ lệ quy đổi: " + ex.Message);
            }
            return tiLe;
        }
        #region method CaptureCameraDahuaBMP
        private Bitmap CaptureCameraDahuaBMP(int camera, int channel, IntPtr _LoginID, ref string imgSigBase64)
        {
            Bitmap bitmapResult = null;
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "images";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                DateTime now = DateTime.Now;
                string filePath = path + "\\" + string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second) + ".jpg";
                bool ret = false;
                switch (camera)
                {
                    case 1: ret = NETClient.CapturePicture(_PlayID, filePath, EM_NET_CAPTURE_FORMATS.JPEG); ; break;
                    case 2: ret = NETClient.CapturePicture(_PlayID2, filePath, EM_NET_CAPTURE_FORMATS.JPEG); ; break;
                    case 3: ret = NETClient.CapturePicture(_PlayID3, filePath, EM_NET_CAPTURE_FORMATS.JPEG); ; break;
                    default:
                        break;
                }
                if (!ret)
                {
                    MessageBox.Show(NETClient.GetLastError());
                }
                Byte[] bytes = File.ReadAllBytes(filePath);
                var bitmap = (Bitmap)((new ImageConverter()).ConvertFrom(bytes));
                System.IO.MemoryStream ms2 = new MemoryStream();
                bitmap.Save(ms2, ImageFormat.Jpeg);
                byte[] byteImage2 = ms2.ToArray();
                imgSigBase64 = Convert.ToBase64String(byteImage2);
                bitmapResult = bitmap;
                File.Delete(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Camera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return bitmapResult;
        }
        #endregion

        #region method CaptureCameraHikvisionBMP
        private Bitmap CaptureCameraHikvisionBMP(int channel, int m_lUserID, ref string imgSigBase64, int lRealHandle)
        {
            Bitmap bitmapResult = null;
            try
            {
                string sBmpPicFileName;
                sBmpPicFileName = $"BMP_test{DateTime.Now.ToString("ddMMyyyyHHmmss")}.bmp";

                //BMP×¥Í¼ Capture a BMP picture
                if (!CHCNetSDK.NET_DVR_CapturePicture(lRealHandle, sBmpPicFileName))
                {
                    var iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    var str = "NET_DVR_CapturePicture failed, error code= " + iLastErr;
                    //  MessageBox.Show(str);
                }
                else
                {
                    Thread.Sleep(2000);
                    Byte[] bytes = File.ReadAllBytes(sBmpPicFileName);
                    var bitmap = (Bitmap)((new ImageConverter()).ConvertFrom(bytes));
                    System.IO.MemoryStream ms2 = new MemoryStream();
                    bitmap.Save(ms2, ImageFormat.Jpeg);
                    byte[] byteImage2 = ms2.ToArray();
                    imgSigBase64 = Convert.ToBase64String(byteImage2);
                    bitmapResult = bitmap;
                    File.Delete(sBmpPicFileName);
                }


            }
            catch (Exception Ex)
            {
                //MessageBox.Show(Ex.StackTrace);
            }
            return bitmapResult;
        }
        #endregion

        #region method getInfoAuto
        private void getInfoAuto(int _scaleId)
        {
            for (int i = 0; i < this.dgvScale.Rows.Count; i++)
            {
                if (_scaleId.ToString() == this.dgvScale.Rows[i].Cells["dgvScaleId"].Value.ToString())
                {
                    this.currIndex = i;
                    this.dgvScale.Rows[i].Selected = true;
                    this.viewInfoToPrint();
                    break;
                }
            }
        }
        #endregion
        #region method btnScale2_Click_auto
        private async void btnScale2_Click_Auto(float proportion)
        {
            this.ptbImg1.Image = null;
            this.ptbImg2.Image = null;
            this.ptbImg3.Image = null;

            if (this.cbbType.SelectedIndex != 3 && this.txtWeight2.Text == "0")
            {
                this.txtWeight2.Text = this.lblScaleInfo.Text;
            }

            if (this.txtWeight2.Text == "" || this.txtWeight2.Text == "0")
            {
                MessageBox.Show("Bạn chưa xác định khối lượng cân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtWeight2.Focus();
                return;
            }

            this.lblMsg.Text = "Đang cân, vui lòng đợi ...";
            this.lblMsg.Refresh();

            float weight1 = 0; float.TryParse(this.txtWeight1.Text, out weight1);
            float weight2 = 0; float.TryParse(this.txtWeight2.Text, out weight2);

            objScale.id = int.Parse(this.txtId.Text);
            objScale.customerId = this.customerId;
            objScale.customerName = this.CustomerName;
            objScale.customerAddress = this.customerAddress;
            objScale.customerPhone = this.customerPhone;

            objScale.productId = this.productId;
            objScale.productName = this.txtProductName.Text;
            objScale.productNumber = Math.Abs(weight1 - weight2);
            objScale.productPrice = float.Parse(this.txtPrice.Text);
            //objScale.productMoney = objScale.productNumber * objScale.productPrice;
            objScale.driverName = this.txtDriverName.Text;
            objScale.vehicle = this.txtVehicle.Text;
            objScale.timeIn = this.timeIn;
            objScale.weightIn = weight1;
            objScale.timeOut = DateTime.Now;
            objScale.weightOut = weight2;
            objScale.proportion = proportion;
            objScale.modifiedBy = Common.userName;

            float weightImpurity = 0;
            try
            {
                weightImpurity = objScale.productNumber * float.Parse(this.txtPercentageOfImpurities.Text) / 100;
            }
            catch
            {
                weightImpurity = 0;
                MessageBox.Show("Khối lượng tạp chất không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPercentageOfImpurities.Focus();
                return;
            }

            objScale.productNumber = objScale.productNumber - weightImpurity;

            if (objScale.proportion == 0)
            {
                objScale.proportion = 1;
            }
            objScale.exchange = TinhKhoiLuongQuyDoi(weight1, weight2, objScale.proportion, weightImpurity);
            objScale.productMoney = objScale.exchange * objScale.productPrice;
            objScale.totalMoney = objScale.exchange * objScale.productPrice;
            objScale.note = this.txtNote.Text;
            objScale.typeId = this.cbbType.SelectedIndex;
            objScale.topSeal = this.txtTopSeal.Text;
            objScale.weightImpurity = weightImpurity;
            objScale.createdBy = Common.userName;

            string statusCode = "";
            int id = objScale.Update(ref statusCode);

            if (statusCode == "OK")
            {
                string pathUrl = "", imgSigBase64 = "";

                //Chup va upload anh tu 3 camera
                this.CaptureScaleImages(21, 1);

                if (this.ckbLamp.Checked)
                {
                    this.objLamp.openLamp(this.LampIp01);
                }

                if (this.SendNotifiWhenScaleComplete)
                {
                    string tmlStateCode = "";
                    this.objNotification.sendToCompany("Xe " + this.txtVehicle.Text + " đã hoàn thành cân vào lúc:" + DateTime.Now.ToString("HH:mm dd/MM/yyyy") + ", khối lượng hàng " + this.txtWeight.Text + ". Xin cảm ơn!", ref tmlStateCode);
                }

                int _scaleId = this.scaleId;
                this.getScaleData();
                this.setControlState(false);

                this.cbbTypeIdSearch.Enabled = true;
                this.txtSearchKey.ReadOnly = false;
                this.btnSearch.Enabled = true;

                Thread.Sleep(1);
                this.getInfoAuto(_scaleId);

                this.lblMsg.Text = "";
                this.lblMsg.Refresh();
                if(btnAutoSyncGSKS.Tag != null && (bool)btnAutoSyncGSKS.Tag)
                {
                    this.objScale.SyncToServer(_scaleId);
                }
                bool synced = await _syncClient.SyncScaleAsync(_scaleId);

                if (synced)
                {
                    // Cập nhật trạng thái đã đồng bộ trong DB local
                }
                else
                {
                    // Giữ trạng thái chờ đồng bộ để thử lại
                }
            }
        }
        #endregion
        #region method btnScale2_Click
        private async void  btnScale2_Click(object sender, EventArgs e)
        { 
            this.ptbImg1.Image = null;
            this.ptbImg2.Image = null;
            this.ptbImg3.Image = null;

            if (this.cbbType.SelectedIndex != 3 && this.txtWeight2.Text == "0")
            {
                this.txtWeight2.Text = this.lblScaleInfo.Text;
            }

            if (this.txtWeight2.Text == "" || this.txtWeight2.Text == "0")
            {
                MessageBox.Show("Bạn chưa xác định khối lượng cân!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtWeight2.Focus();
                return;
            }

            this.lblMsg.Text = "Đang cân, vui lòng đợi ...";
            this.lblMsg.Refresh();
            this.btnScale2.Enabled = false;

            float weight1 = 0; float.TryParse(this.txtWeight1.Text, out weight1);
            float weight2 = 0; float.TryParse(this.txtWeight2.Text, out weight2);

            objScale.id = int.Parse(this.txtId.Text);
            objScale.customerId = this.customerId;
            objScale.customerName = this.CustomerName;
            objScale.customerAddress = this.customerAddress;
            objScale.customerPhone = this.customerPhone;

            objScale.productId = this.productId;
            objScale.productName = this.txtProductName.Text;
            objScale.productNumber = Math.Abs(weight1 - weight2);
            objScale.productPrice = float.Parse(this.txtPrice.Text);
            //objScale.productMoney = objScale.productNumber * objScale.productPrice;
            objScale.driverName = this.txtDriverName.Text;
            objScale.vehicle = this.txtVehicle.Text;
            objScale.timeIn = this.timeIn;
            objScale.weightIn = weight1;
            objScale.timeOut = DateTime.Now;
            objScale.weightOut = weight2 ;
            objScale.proportion = getProportion();

            float weightImpurity = 0;
            try
            {
                objScale.WeightImpurityPercent = int.Parse(this.txtPercentageOfImpurities.Text);
                weightImpurity = objScale.productNumber * float.Parse(this.txtPercentageOfImpurities.Text) / 100;
                weightImpurity = (float)Math.Round((decimal)weightImpurity, 0, MidpointRounding.AwayFromZero);
            }
            catch
            {
                weightImpurity = 0;
                MessageBox.Show("Khối lượng tạp chất không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPercentageOfImpurities.Focus();
                return;
            }

            objScale.productNumber = objScale.productNumber - weightImpurity;

            if (objScale.proportion == 0)
            {
                objScale.proportion = 1;
            }
            objScale.exchange = TinhKhoiLuongQuyDoi(weight1, weight2, objScale.proportion, weightImpurity);
            objScale.productMoney = objScale.exchange * objScale.productPrice;
            objScale.totalMoney = objScale.exchange * objScale.productPrice;
            objScale.note = this.txtNote.Text;
            objScale.typeId = this.cbbType.SelectedIndex;
            objScale.topSeal = this.txtTopSeal.Text;
            objScale.weightImpurity = weightImpurity;
            objScale.createdBy = Common.userName;

            string statusCode = "";
            int id = objScale.Update(ref statusCode);

            if (statusCode == "OK")
            {
                string pathUrl = "", imgSigBase64 = "";

                //Chup va upload anh tu 3 camera
                this.CaptureScaleImages(21, 2);

                try
                {
                    objScale.UpdateOperatingEntity(objScale.id, this.customerId_IsDVKT, txtDVKT.Text);
                }
                catch
                {

                }

                if (this.ckbLamp.Checked)
                {
                    this.objLamp.openLamp(this.LampIp01);
                }

                if (this.SendNotifiWhenScaleComplete)
                {
                    string tmlStateCode = "";
                    this.objNotification.sendToCompany("Xe " + this.txtVehicle.Text + " đã hoàn thành cân vào lúc:" + DateTime.Now.ToString("HH:mm dd/MM/yyyy") + ", khối lượng hàng " + this.txtWeight.Text+". Xin cảm ơn!", ref tmlStateCode);
                }

                int _scaleId = this.scaleId;
                this.getScaleData();
                this.setControlState(false);

                this.cbbTypeIdSearch.Enabled = true;
                this.txtSearchKey.ReadOnly = false;
                this.btnSearch.Enabled = true;

                Thread.Sleep(1);
                this.getInfoAuto(_scaleId);

                this.lblMsg.Text = "";
                this.lblMsg.Refresh();
                if(btnAutoSyncGSKS.Tag != null && (bool)btnAutoSyncGSKS.Tag && objScale.typeId == 1)
                {
                    this.objScale.SyncToServer(_scaleId);
                }
                bool synced = await _syncClient.SyncScaleAsync(_scaleId);
            }
            else { this.btnScaleCancel.Enabled = true; }
        }
        #endregion

        #region method btnDel_Click
        private void btnDel_Click(object sender, EventArgs e)
        {
            frmScaleUpdateConfirm objfrmScaleUpdateConfirm = new frmScaleUpdateConfirm();
            objfrmScaleUpdateConfirm.ShowDialog();
            if (!objfrmScaleUpdateConfirm.statusOK)
            {
                return;
            }
            this.objScale.id = this.scaleId;

            if (this.objScale.id > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu này không?","Xác nhận",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.objScale.createdBy = Common.userName;
                    string statusCode = "";
                    int id = objScale.Delete(ref statusCode);

                    if (statusCode == "OK")
                    {
                        this.getScaleData();
                        this.setControlState(false);
                    }
                }    
            }
        }
        #endregion

        #region method btnPrint_Click
        private void btnPrint_Click(object sender, EventArgs e)
        {
            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.PrintNotView = Common.PrintNotView;
            objfrmReportsView.ReportName = Common.getScaleBillType(Common.ScaleBillType);// Common.ScaleBillType.ToString().Replace("0", "ScaleBillA5").Replace("1", "ScaleBillA5_P").Replace("2", "ScaleBillA4").Replace("3", "ScaleBillA4NoImg").Replace("3", "ScaleBillA4NoImg").Replace("5", "ScaleBillA5_PService").Replace("4", "ScaleBillA5Service");


            //objfrmReportsView.ReportName = "ScaleBillA5_2Lien"; //test

            objfrmReportsView.SoPhieu = this.scaleId.ToString();
            if (this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString() != "")
            {
                var tiento = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTypeId"].Value.ToString().Replace("0", "NH").Replace("1", "XH").Replace("2", "DV").Replace("3", "TC").Replace("4", "Loai4");
                objfrmReportsView.SoPhieuTheoNgay = $"{tiento}-" + this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString();
            }
            if (Common.companyCode == "haidang")
            {
                objfrmReportsView.SoPhieuTheoNgay = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleIndexInDay"].Value.ToString();
            }
            var proportion = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProportion"].Value.ToString();
            objfrmReportsView.ThoiGianCanLan1 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeIn"].Value.ToString()).ToString("HH: mm dd/MM/yyyy");
            objfrmReportsView.ThoiGianCanLan2 = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeOut"].Value.ToString()).ToString("HH:mm dd/MM/yyyy");
            objfrmReportsView.TenKhachHang = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            objfrmReportsView.DVKT = this.dgvScale.Rows[this.currIndex].Cells["clmOperatingEntityName"].Value.ToString();
            objfrmReportsView.DiaChi = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            objfrmReportsView.SoDienThoai = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerPhone"].Value.ToString();
            objfrmReportsView.BienSoXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            objfrmReportsView.LaiXe = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleDriverName"].Value.ToString();
            objfrmReportsView.HangHoa = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductName"].Value.ToString();
            objfrmReportsView.DonViTinh = proportion != "1" ? "M3" : "Kg";
            objfrmReportsView.GhiChu = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleNote"].Value.ToString();
            objfrmReportsView.KieuCan = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTypeId"].Value.ToString().Replace("0", "Nhập").Replace("1", "Xuất").Replace("2", "Dich vụ").Replace("3", "Trung chuyển").Replace("4", "Khác");
            objfrmReportsView.TrongLuongCanLan1 = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString()));
            objfrmReportsView.TrongLuongCanLan2 = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString()));
            var test = double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleExchange"].Value.ToString());
            //    objfrmReportsView.KhoiLuongHang = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleExchange"].Value.ToString()));
            
            objfrmReportsView.Exchange = string.Format("{0:#,##0.00}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleExchange"].Value?.ToString()));
            objfrmReportsView.Proportion = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProportion"].Value.ToString();
            // objfrmReportsView.KhoiLuongHang = string.Format("{0:#.###}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleExchange"].Value.ToString()));

            //try
            //{
            //    if (Common.UseImpurity)
            //    {
            //        objfrmReportsView.KhoiLuongHang = string.Format("{0:#,##0.00}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value?.ToString()));
            //        objfrmReportsView.TapChat = string.Format("{0:#,##0.00}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));
            //    }
            //    else
            //    {
            //        objfrmReportsView.KhoiLuongHang = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value?.ToString()));
            //        objfrmReportsView.TapChat = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));
            //    }
            //}
            //catch
            //{
            //    objfrmReportsView.KhoiLuongHang = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value?.ToString()));
            //    objfrmReportsView.TapChat = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));
            //}

            objfrmReportsView.KhoiLuongHang = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value?.ToString()));
            objfrmReportsView.TapChat = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));

            objfrmReportsView.DonGia = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString()));
            objfrmReportsView.ThanhTien = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductMoney"].Value.ToString()));  //dgvScaleProductMoney
            objfrmReportsView.NgayCan = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCreatedOn"].Value.ToString()).ToString("dd/MM/yyyy");
            string topSeal = string.IsNullOrWhiteSpace(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTopSeal"]?.Value?.ToString())
                             ? "+/+"
                             : this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTopSeal"]?.Value?.ToString();
            objfrmReportsView.TopSeal = topSeal;
            objfrmReportsView.ShowDialog();
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.serialPort1.IsOpen)
                {
                    this.serialPort1.Close();
                }
            }
            catch (Exception ex)
            {
                LogCommon.LogFileUtil.Write("Lỗi đóng cổng COM khi đóng form: " + ex.Message);
            }
            this.Close();
        }
        #endregion

        #region method groupBox3_Enter
        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
        #endregion

        #region method frmScaleOffline_KeyDown
        private void frmScaleOffline_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (this.btnAdd.Enabled)
                {
                    try
                    {
                        if (this.serialPort1.IsOpen)
                        {
                            this.serialPort1.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogCommon.LogFileUtil.Write("Lỗi đóng cổng COM khi bấm ESC: " + ex.Message);
                    }
                    this.Close();
                }
                else
                {
                    this.btnScaleCancel.PerformClick();
                }
            }
            else if (e.KeyCode == Keys.F4)
            {
                this.btnAdd.PerformClick();
            }
            else if (e.KeyCode == Keys.F5)
            {
                this.btnScale1.PerformClick();
            }
            else if (e.KeyCode == Keys.F6)
            {
                this.btnScale2.PerformClick();
            }
        }
        #endregion

        #region method frmScaleOffline_FormClosing
        private void frmScaleOffline_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (this.serialPort1.IsOpen)
                {
                    this.serialPort1.Close();
                }
            }
            catch (Exception ex)
            {
                LogCommon.LogFileUtil.Write("Lỗi đóng cổng COM khi form đang đóng: " + ex.Message);
            }
        }
        #endregion

        #region method btnSearchVihecle_Click
        private void btnSearchVihecle_Click(object sender, EventArgs e)
        {
            frmSelectVehicle objfrmSelectVehicle = new frmSelectVehicle();
            objfrmSelectVehicle.ShowDialog();
            if (objfrmSelectVehicle.objVehicleOffline.id > 0)
            {
                this.vehicleid = objfrmSelectVehicle.objVehicleOffline.id;
                this.vehicleCode = objfrmSelectVehicle.objVehicleOffline.vehiceCode;
                this.txtVehicle.Text = this.vehicleCode;

                if (this.cbbType.SelectedIndex == 2 && objfrmSelectVehicle.objVehicleOffline.tonnageDefault > 0)
                {
                    this.txtWeight2.Text = objfrmSelectVehicle.objVehicleOffline.tonnageDefault.ToString();
                }

            }
            this.setDataToVehicleCollection();
            this.LoadCustomer();
        }
        #endregion

        #region method cbbType_SelectedIndexChanged
        private void cbbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Common.Scale_Type = this.cbbType.Text;
            for (int i = 0; i < this.objTableProduct.Rows.Count; i++)
            {
                if (this.objTableProduct.Rows[i]["name"].ToString().Trim().ToUpper() == this.txtProductName.Text.Trim().ToUpper() || this.objTableProduct.Rows[i]["code"].ToString().Trim().ToUpper() == this.txtProductName.Text.Trim().ToUpper())
                {
                    this.productId = int.Parse(this.objTableProduct.Rows[i]["id"].ToString());
                    this.txtProductName.Text = this.objTableProduct.Rows[i]["name"].ToString();
                    if (this.cbbType.SelectedIndex == 0)
                    {
                        this.productPrice = float.Parse(this.objTableProduct.Rows[i]["priceInput"].ToString());
                    }
                    else if (this.cbbType.SelectedIndex == 1)
                    {
                        this.productPrice = float.Parse(this.objTableProduct.Rows[i]["priceOutput"].ToString());
                    }
                    else
                    {
                        this.productPrice = 0;
                    }
                    this.proportion = float.Parse(this.objTableProduct.Rows[i]["proportion"].ToString());
                    this.txtPrice.Text = string.Format("{0:#,##0}", double.Parse(this.productPrice.ToString()));
                    this.txtProportion.Text = string.Format("{0:#,##0}", double.Parse(this.proportion.ToString()));
                    break;
                }
            }

            //this.setWidth();
        }
        #endregion

        #region method setWidth
        private void setWidth()
        {
            if (this.cbbType.SelectedIndex == 2)
            {
                this.txtCustomerAddress.ReadOnly = false;
                this.txtPhone.ReadOnly = false;
                this.txtDriverName.ReadOnly = false;
                this.txtProportion.ReadOnly = false;
                this.txtPercentageOfImpurities.ReadOnly = false;

                this.lblProportion.Visible = false;
                this.lblProportionExt.Visible = false;
                this.txtProportion.Visible = false;

                this.lblPercentageOfImpurities.Visible = false;
                this.lblPercentageOfImpuritiesExt.Visible = false;
                this.txtPercentageOfImpurities.Visible = false;

                this.lblImpurities.Visible = false;
                this.txtImpurities.Visible = false;

                this.lblTopSeal.Visible = false;
                this.txtTopSeal.Visible = false;

                this.lblNote.Visible = false;
                this.txtNote.Visible = false;

                this.txtProductName.Width = this.grbBillScale.Width - 109;
                this.btnAddItems1.Visible = false;
                this.btnAddItems2.Visible = true;

                this.txtWeight2.Width = this.grbBillScale.Width - 369;
                this.txtPrice.Width = this.grbBillScale.Width - 369;

                this.grbBillScale.Height = 246;
            }
            else
            {
                this.lblProportion.Visible = true;
                this.lblProportionExt.Visible = true;
                this.txtProportion.Visible = true;

                this.lblPercentageOfImpurities.Visible = true;
                this.lblPercentageOfImpuritiesExt.Visible = true;
                this.txtPercentageOfImpurities.Visible = true;

                this.lblImpurities.Visible = true;
                this.txtImpurities.Visible = true;

                this.lblTopSeal.Visible = true;
                this.txtTopSeal.Visible = true;

                this.lblNote.Visible = true;
                this.txtNote.Visible = true;

                this.txtProductName.Width = this.txtCustomerName.Width;
                this.btnAddItems1.Visible = true;
                this.btnAddItems2.Visible = false;

                this.txtWeight2.Width = 126;
                this.txtPrice.Width = 126;

                this.grbBillScale.Height = 246;
            }
        }
        #endregion

        #region method btnSearchPartner_Click
        private void btnSearchPartner_Click(object sender, EventArgs e)
        {
            frmSelectPartner objfrmSelectPartner = new frmSelectPartner();
            objfrmSelectPartner.ShowDialog();
            if (objfrmSelectPartner.objCustomerOffline.id > 0)
            {
                this.customerId = objfrmSelectPartner.objCustomerOffline.id;
                this.CustomerName = objfrmSelectPartner.objCustomerOffline.name;
                this.customerAddress = objfrmSelectPartner.objCustomerOffline.address;
                this.txtCustomerName.Text = this.CustomerName;
                this.txtCustomerAddress.Text = customerAddress;
                this.customerPhone = "";// objfrmSelectPartner.objCustomer.address;
            }
            this.setDataToCustomerCollection();
        }       
        #endregion

        #region method txtCustomerName_KeyDown
        private void txtCustomerName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.txtCustomerName.Text.Trim() != "")
            {
                bool findItem = false;
                for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
                {
                    if (this.objTableCustomer.Rows[i]["name"].ToString().Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper() || this.objTableCustomer.Rows[i]["code"].ToString().Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper())
                    {
                        findItem = true;
                        this.customerId = int.Parse(this.objTableCustomer.Rows[i]["id"].ToString().Trim());
                        this.CustomerName = this.objTableCustomer.Rows[i]["name"].ToString().Trim();
                        this.customerAddress = this.objTableCustomer.Rows[i]["address"].ToString().Trim();
                        this.customerPhone = this.objTableCustomer.Rows[i]["phone"].ToString().Trim();
                        this.txtCustomerName.Text = this.objTableCustomer.Rows[i]["name"].ToString().Trim();
                        this.txtCustomerAddress.Text = this.objTableCustomer.Rows[i]["address"].ToString().Trim();
                        this.txtPhone.Text = this.objTableCustomer.Rows[i]["phone"].ToString().Trim();
                        this.txtVehicle.Focus();
                        break;
                    }
                }
                if (!findItem)
                {
                    this.AddCustomer();
                    for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
                    {
                        if (this.objTableCustomer.Rows[i]["name"].ToString().Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper() || this.objTableCustomer.Rows[i]["code"].ToString().Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper())
                        {
                            this.customerId = int.Parse(this.objTableCustomer.Rows[i]["id"].ToString().Trim());
                            this.CustomerName = this.objTableCustomer.Rows[i]["name"].ToString().Trim();
                            this.customerAddress = this.objTableCustomer.Rows[i]["address"].ToString().Trim();
                            this.customerPhone = this.objTableCustomer.Rows[i]["phone"].ToString().Trim();
                        }
                    }
                    this.txtVehicle.Focus();
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                this.txtVehicle.Focus();
            }
        }
        #endregion

        #region method dgvScale_CellDoubleClick
        private void dgvScale_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.viewInfo();
        }
        #endregion

        #region method viewInfo
        private void viewInfo()
        {
            if (this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString() != "0" && this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString() != "0")
            {
                MessageBox.Show("Phiếu cân đã hoàn thành, không thể cân lại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.dtpDayCreate.Value = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCreatedOn"].Value.ToString());
            this.txtId.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleId"].Value.ToString();
            this.scaleId = int.Parse(this.txtId.Text);
            this.cbbType.SelectedIndex = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTypeId"].Value.ToString());

            this.customerId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerId"].Value.ToString());
            this.CustomerName = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            this.customerAddress = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            this.txtCustomerName.Text = this.CustomerName;
            this.txtCustomerAddress.Text = customerAddress;
            this.customerPhone = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerPhone"].Value.ToString();

            this.vehicleCode = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            this.txtVehicle.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            this.txtDriverName.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleDriverName"].Value.ToString();

            this.productId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductId"].Value.ToString());
            this.productName = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductName"].Value.ToString();
            this.txtProductName.Text = this.productName;
            this.productPrice = float.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString());
            this.productMoney = float.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductMoney"].Value.ToString());

            this.txtPrice.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString()));
            this.txtProportion.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProportion"].Value.ToString()));

            this.timeIn = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeIn"].Value.ToString());

            this.txtWeight1.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString()));
            this.txtWeight2.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString()));
            this.txtWeight.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value.ToString()));

            try
            {
                if (!string.IsNullOrEmpty(this.dgvScale.Rows[this.currIndex].Cells[clmOperatingEntityId.Name].Value.ToString()))
                {
                    this.customerId_IsDVKT = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["clmOperatingEntityId"].Value.ToString());
                    this.txtDVKT.Text = this.dgvScale.Rows[this.currIndex].Cells["clmOperatingEntityName"].Value.ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.ToString());
                return;
            }


            #region Lấy khối lượng mặc định đối với trường hợp cân dịch vụ
            if (this.cbbType.SelectedIndex == 2 && this.txtWeight2.Text == "0")
            {
                for (int i = 0; i < this.objTableVehicle.Rows.Count; i++)
                {
                    if (this.objTableVehicle.Rows[i]["vehiceCode"].ToString().Trim().ToUpper() == this.txtVehicle.Text.Trim().ToUpper())
                    {
                        if ( float.Parse(this.objTableVehicle.Rows[i]["tonnageDefault"].ToString()) > 0)
                        {
                            this.txtWeight2.Text = this.objTableVehicle.Rows[i]["tonnageDefault"].ToString();
                        }
                        break;
                    }
                }
            }
            #endregion

            this.btnScaleCancel.Enabled = true;
            this.btnAdd.Enabled = false;
            this.btnScale1.Enabled = false;
            this.btnScale2.Enabled = true;
            this.dgvScale.Enabled = false;

            this.txtWeight2.ReadOnly = false;
            //this.txtProductName.ReadOnly = true;
            this.txtTopSeal.ReadOnly = false;
            this.txtNote.ReadOnly = false;

            this.btnDel.Enabled = false;
            this.btnPrint.Enabled = false;
            this.btnPayment.Enabled = false;
            this.btnSearch.Enabled = false;
            this.cbbTypeIdSearch.Enabled = false;
            this.txtPercentageOfImpurities.ReadOnly = false;
            //this.txtSearchKey.ReadOnly = true;

            this.btnSaveChange.Enabled = true;

            this.txtTopSeal.Focus();
        }
        private void viewScaleChangeInfo()
        {
            
            this.dtpDayCreate.Value = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCreatedOn"].Value.ToString());
            this.txtId.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleId"].Value.ToString();
            this.scaleId = int.Parse(this.txtId.Text);
            this.cbbType.SelectedIndex = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTypeId"].Value.ToString());

            this.customerId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerId"].Value.ToString());
            this.CustomerName = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            this.customerAddress = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            this.txtCustomerName.Text = this.CustomerName;
            this.txtCustomerAddress.Text = customerAddress;
            this.customerPhone = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerPhone"].Value.ToString();

            this.vehicleCode = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            this.txtVehicle.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            this.txtDriverName.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleDriverName"].Value.ToString();

            this.productId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductId"].Value.ToString());
            this.productName = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductName"].Value.ToString();
            this.txtProductName.Text = this.productName;
            this.productPrice = float.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString());
            this.productMoney = float.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductMoney"].Value.ToString());

            this.txtPrice.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString()));
            this.txtProportion.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProportion"].Value.ToString()));

            if (!string.IsNullOrEmpty(this.dgvScale.Rows[this.currIndex].Cells[clmWeightImpurityPercent.Name].Value.ToString()))
            {
                this.txtPercentageOfImpurities.Text = this.dgvScale.Rows[this.currIndex].Cells[clmWeightImpurityPercent.Name].Value.ToString();
            }

            this.txtImpurities.Text = string.Format("{0:#,##0.0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightImpurity"].Value.ToString()));

            try
            {
                this.timeIn = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeIn"].Value.ToString());
            }
            catch (Exception ex)
            {
                // Phieu chua co gio can lan 1 thi coi nhu trong, nhung van ghi log de biet
                LogCommon.LogFileUtil.Write("Không đọc được giờ cân lần 1 của phiếu: " + ex.Message);
            }

            try
            {
                if (!string.IsNullOrEmpty(this.dgvScale.Rows[this.currIndex].Cells[clmOperatingEntityId.Name].Value.ToString()))
                {
                    this.customerId_IsDVKT = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["clmOperatingEntityId"].Value.ToString());
                    this.txtDVKT.Text = this.dgvScale.Rows[this.currIndex].Cells["clmOperatingEntityName"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.ToString());
                return;
            }

            this.txtWeight1.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString()));
            this.txtWeight2.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString()));
            this.txtWeight.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value.ToString()));

            this.btnScaleCancel.Enabled = true;
            this.btnAdd.Enabled = false;
            this.btnScale1.Enabled = false;
            this.btnScale2.Enabled = true;
            this.dgvScale.Enabled = false;

            this.txtWeight2.ReadOnly = false;
            //this.txtProductName.ReadOnly = true;
            this.txtTopSeal.ReadOnly = false;
            this.txtNote.ReadOnly = false;

            this.btnDel.Enabled = false;
            this.btnPrint.Enabled = false;
            this.btnPayment.Enabled = false;
            this.btnSearch.Enabled = false;
            this.cbbTypeIdSearch.Enabled = false;
            this.txtSearchKey.ReadOnly = true;

            //
            this.btnScale1.Enabled = false;
            this.btnScale2.Enabled = false;
            this.btnScaleCancel.Enabled = true;
            this.dgvScale.Enabled = false;
            //this.txtBillId.ReadOnly = !state;
            this.cbbType.Enabled = true;
            this.txtCustomerName.ReadOnly = false;
            this.btnSearchPartner.Enabled = true;
            this.txtCustomerAddress.Enabled = true;
            this.txtVehicle.Enabled = true;
            this.btnSearchVihecle.Enabled = true;
            this.txtPhone.ReadOnly = false;
            this.txtProductName.ReadOnly = false;

            this.txtProportion.ReadOnly = false;
            this.txtPercentageOfImpurities.ReadOnly = false;
            this.txtImpurities.ReadOnly = true;
            this.txtWeight.ReadOnly = false;
            this.txtWeight1.ReadOnly = false;
            this.txtWeight2.ReadOnly = false;

            this.btnSaveChange.Enabled = true;

            this.txtTopSeal.Focus();
        }

        private void viewInfoToPrint()
        {
            this.dtpDayCreate.Value = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCreatedOn"].Value.ToString());
            this.txtId.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleId"].Value.ToString();
            this.scaleId = int.Parse(this.txtId.Text);
            this.cbbType.SelectedIndex = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTypeId"].Value.ToString());

            this.customerId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerId"].Value.ToString());
            this.CustomerName = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            this.customerAddress = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            this.txtCustomerName.Text = this.CustomerName;
            this.txtCustomerAddress.Text = customerAddress;
            this.customerPhone = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerPhone"].Value.ToString();

            this.vehicleCode = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            this.txtVehicle.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleVehicle"].Value.ToString();
            this.txtDriverName.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleDriverName"].Value.ToString();

            this.productId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductId"].Value.ToString());
            this.productName = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductName"].Value.ToString();
            this.txtProductName.Text = this.productName;
            this.productPrice = float.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString());
            this.productMoney = float.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductMoney"].Value.ToString());

            this.txtPrice.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductPrice"].Value.ToString()));
            this.txtProportion.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProportion"].Value.ToString()));

            this.timeIn = DateTime.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleTimeIn"].Value.ToString());

            this.txtWeight1.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightIn"].Value.ToString()));
            this.txtWeight2.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleWeightOut"].Value.ToString()));
            this.txtWeight.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleProductNumber"].Value.ToString()));

            #region Lấy khối lượng mặc định đối với trường hợp cân dịch vụ
            if (this.cbbType.SelectedIndex == 2 && this.txtWeight2.Text == "0")
            {
                for (int i = 0; i < this.objTableVehicle.Rows.Count; i++)
                {
                    if (this.objTableVehicle.Rows[i]["vehiceCode"].ToString().Trim().ToUpper() == this.txtVehicle.Text.Trim().ToUpper())
                    {
                        if (float.Parse(this.objTableVehicle.Rows[i]["tonnageDefault"].ToString()) > 0)
                        {
                            this.txtWeight2.Text = this.objTableVehicle.Rows[i]["tonnageDefault"].ToString();
                        }
                        break;
                    }
                }
            }
            else if (Common.ScaleOneTimes && this.txtWeight2.Text == "0")
            {
                for (int i = 0; i < this.objTableVehicle.Rows.Count; i++)
                {
                    if (this.objTableVehicle.Rows[i]["vehiceCode"].ToString().Trim().ToUpper() == this.txtVehicle.Text.Trim().ToUpper())
                    {
                        if (float.Parse(this.objTableVehicle.Rows[i]["tonnageDefault"].ToString()) > 0)
                        {
                            this.txtWeight2.Text = this.objTableVehicle.Rows[i]["tonnageDefault"].ToString();
                            this.txtWeight2.Text = string.Format("{0:#,##0}", double.Parse(this.txtWeight2.Text));

                            this.btnScaleCancel.Enabled = true;
                            this.btnAdd.Enabled = false;
                            this.btnScale1.Enabled = false;
                            this.btnScale2.Enabled = true;
                            this.dgvScale.Enabled = false;

                            this.txtWeight2.ReadOnly = false;
                           // this.txtProductName.ReadOnly = true;
                            this.txtTopSeal.ReadOnly = false;
                            this.txtNote.ReadOnly = false;

                            this.btnDel.Enabled = false;
                            this.btnPrint.Enabled = false;
                            this.btnPayment.Enabled = false;
                            this.btnSearch.Enabled = false;
                            this.cbbTypeIdSearch.Enabled = false;
                            this.txtPercentageOfImpurities.ReadOnly = false;
                            this.txtSearchKey.ReadOnly = true;
                            this.btnSaveChange.Enabled = false;
                            this.btnClose.Enabled = false;
                        }
                        break;
                    }
                }
            }
            #endregion
        }

        #endregion

        #region method txtProductName_KeyDown
        private void txtProductName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.txtProductName.Text.Trim() != "")
            {
                for (int i = 0; i < this.objTableProduct.Rows.Count; i++)
                {
                    if (this.objTableProduct.Rows[i]["name"].ToString().Trim().ToUpper() == this.txtProductName.Text.Trim().ToUpper() || this.objTableProduct.Rows[i]["code"].ToString().Trim().ToUpper() == this.txtProductName.Text.Trim().ToUpper())
                    {
                        this.productId = int.Parse(this.objTableProduct.Rows[i]["id"].ToString());
                        this.txtProductName.Text = this.objTableProduct.Rows[i]["name"].ToString();
                        if (this.cbbType.SelectedIndex == 0)
                        {
                            this.productPrice = float.Parse(this.objTableProduct.Rows[i]["priceInput"].ToString());
                        }
                        else if (this.cbbType.SelectedIndex == 1)
                        {
                            this.productPrice = float.Parse(this.objTableProduct.Rows[i]["priceOutput"].ToString());
                        }
                        else
                        {
                            this.productPrice = 0;
                        }
                        this.proportion = float.Parse(this.objTableProduct.Rows[i]["proportion"].ToString());
                        this.txtPrice.Text = string.Format("{0:#,##0}", double.Parse(this.productPrice.ToString()));
                        this.txtProportion.Text = string.Format("{0:#,##0}", double.Parse(this.proportion.ToString()));
                        this.txtTopSeal.Focus();
                        break;
                    }
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                this.txtTopSeal.Focus();
            }
        }
        #endregion

        #region method btnScaleCancel_Click
        private void btnScaleCancel_Click(object sender, EventArgs e)
        {
            this.timeIn = null;
            this.setControlState(false);
            this.btnScale2.Enabled = false;

            this.cbbTypeIdSearch.Enabled = true;
            this.txtSearchKey.ReadOnly = false;
            this.btnSearch.Enabled = true;
            this.btnSaveChange.Enabled = false;
        }
        #endregion

        #region method dgvScale_CellEnter
        private void dgvScale_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
            this.scaleId = int.Parse(this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleId"].Value.ToString());

            if (this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleTypeId"].Value.ToString() == "0" || this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleTypeId"].Value.ToString() == "1")
            {
                if (this.dgvScale.Rows[e.RowIndex].Cells["dgvScaleProductNumber"].Value.ToString() != "0")
                {
                    this.btnPrint.Enabled = true;
                    if (float.Parse(this.dgvScale.Rows[e.RowIndex].Cells["dgvScalemoneyDebt"].Value.ToString()) > 0)
                    {
                        this.btnPayment.Enabled = true;
                    }
                    else
                    {
                        this.btnPayment.Enabled = false;
                    }
                }
                else if (Common.PrintNoControl)
                {
                    this.btnPrint.Enabled = true;
                    this.btnPayment.Enabled = false;
                }
                else
                {
                    this.btnPrint.Enabled = false;
                    this.btnPayment.Enabled = false;
                }
            }
            else
            {
                this.btnPrint.Enabled = true;

                if (float.Parse(this.dgvScale.Rows[e.RowIndex].Cells["dgvScalemoneyDebt"].Value.ToString()) > 0)
                {
                    this.btnPayment.Enabled = true;
                }
                else if (Common.PrintNoControl)
                {
                    this.btnPrint.Enabled = true;
                }
                else
                {
                    this.btnPayment.Enabled = false;
                }

            }
            this.btnDel.Enabled = true;
        }

        private void frmScaleOffline_FormLeave(object sender, EventArgs e)
        {
            try
            {
                this.Close();
                if (this.serialPort1.IsOpen)
                {
                    this.serialPort1.Close();
                }

                NETClient.StopRealPlay(_PlayID);
                _PlayID = IntPtr.Zero;
                this.cameraPreview1.Refresh();
                NETClient.Logout(_LoginID);
                _LoginID = IntPtr.Zero;

                NETClient.StopRealPlay(_PlayID2);
                _PlayID2 = IntPtr.Zero;
                this.cameraPreview2.Refresh();
                NETClient.Logout(_LoginID2);
                _LoginID2 = IntPtr.Zero;
                this.cameraPreview1.Refresh();
                this.cameraPreview1.Image = null;
                this.cameraPreview1.Refresh();

                this.cameraPreview2.Refresh();
                this.cameraPreview2.Image = null;
                this.cameraPreview2.Refresh();



            }
            catch (Exception ex)
            {
                LogCommon.LogFileUtil.Write("Lỗi dọn dẹp khi rời form cân: " + ex.Message);
            }
        }

        private void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            if (this.txtCustomerName.Text == "")
            {
                this.customerId = 0;
            }
        }

        private void txtVehicle_TextChanged(object sender, EventArgs e)
        {
            if (this.txtVehicle.Text == "")
            {
                this.vehicleid = 0;
                this.vehicleCode = "";
            }            
        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {
            if (this.txtProductName.Text == "")
            {
                this.productId = 0;
                this.productPrice = 0;
                this.productName = "";
                this.proportion = 1;
                this.txtPrice.Text = "0";
            }
        }
        #endregion

        #region method txtPrice_Leave
        private void txtPrice_Leave(object sender, EventArgs e)
        {
            if (this.txtPrice.Text == "")
            {
                this.txtPrice.Text = "0";
            }
            try
            {
                this.txtPrice.Text = string.Format("{0:#,##0}", double.Parse(this.txtPrice.Text));
            }
            catch
            {
                this.txtPrice.Text = "0";
            }
        }
        #endregion

        #region method txtSearchKey_TextChanged
        private void txtSearchKey_TextChanged(object sender, EventArgs e)
        {

        }
        #endregion

        #region method cbbTypeIdSearch_SelectedIndexChanged
        private void cbbTypeIdSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.getScaleData();
        }
        #endregion

        #region method xóaPhiếuToolStripMenuItem_Click
        private void xóaPhiếuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.btnDel.PerformClick();
        }
        #endregion

        #region method inPhiếuCânToolStripMenuItem_Click
        private void inPhiếuCânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.btnPrint.PerformClick();
        }
        #endregion

        #region method ctmScaleUpdate_Click
        private void ctmScaleUpdate_Click(object sender, EventArgs e)
        {
            this.viewInfo();
        }
        #endregion

        #region method ctmScaleDel_Click
        private void ctmScaleDel_Click(object sender, EventArgs e)
        {
            this.btnDel.PerformClick();
        }
        #endregion

        #region method ctmScalePrint_Click
        private void ctmScalePrint_Click(object sender, EventArgs e)
        {
            this.btnPrint.PerformClick();
        }
        #endregion

        #region method ctmScalePayment_Click
        private void ctmScalePayment_Click(object sender, EventArgs e)
        {
            this.btnPayment.PerformClick();
        }
        #endregion

        #region method ctmChangeScaleInfo_Click
        private void ctmChangeScaleInfo_Click(object sender, EventArgs e)
        {
            this.viewScaleChangeInfo();
        }
        #endregion

        #region method btnSaveChange_Click
        private void btnSaveChange_Click(object sender, EventArgs e)
        {
            frmScaleUpdateConfirm objfrmScaleUpdateConfirm = new frmScaleUpdateConfirm();
            objfrmScaleUpdateConfirm.ShowDialog();
            if (!objfrmScaleUpdateConfirm.statusOK)
            {
                return;
            }

            float weight1 = 0; float.TryParse(this.txtWeight1.Text, out weight1);
            float weight2 = 0; float.TryParse(this.txtWeight2.Text, out weight2);
            float productNumber = weight2 < 0.01f ? 0 : Math.Abs(weight1 - weight2);


            var proportion = 1; int.TryParse(this.txtProportion.Text.Replace(",", "").Replace(".", ""), out proportion);

            float weightImpurity = 0;
            int WeightImpurityPercent = 0;
            try
            {
                WeightImpurityPercent = int.Parse(this.txtPercentageOfImpurities.Text);
                weightImpurity = productNumber * float.Parse(this.txtPercentageOfImpurities.Text) / 100;
                weightImpurity = (float)Math.Round((decimal)weightImpurity, 0, MidpointRounding.AwayFromZero);
            }
            catch
            {
                weightImpurity = 0;
                MessageBox.Show("Khối lượng tạp chất không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPercentageOfImpurities.Focus();
                return;
            }


            var scaleUpdate = new SGS.Models.Scale_Offline
            {
                id = int.Parse(this.txtId.Text),
                customerId = this.customerId,
                customerName = this.txtCustomerName.Text.Trim(),
                customerAddress = this.txtCustomerAddress.Text.Trim(),
                customerPhone = this.customerPhone,
                productId = this.productId,
                productName = this.txtProductName.Text,
                productNumber = productNumber - weightImpurity,
                productPrice = float.Parse(this.txtPrice.Text),
                // Sua 2 loi: (1) lay objScale.productNumber (gia tri cu) thay vi khoi luong vua tinh,
                // (2) weight2 < 1 coi nhu chua can nen hang duoi 1 kg bi mat tien.
              //  productMoney = weight2 < 0.01f ? 0 : Math.Abs(weight1 - weight2) * float.Parse(this.txtPrice.Text),
                driverName = this.txtDriverName.Text,
                vehicle = this.txtVehicle.Text,
                timeIn = DateTime.Now,
                weightIn = weight1,
                timeOut =  DateTime.Now,
                weightOut = weight2,
                proportion = proportion,
                exchange = weight2 < 1 ? 0 : TinhKhoiLuongQuyDoi(weight1, weight2, proportion, weightImpurity),
               // productMoney = weight2 < 0.01f ? 0 : exchange * float.Parse(this.txtPrice.Text),
                note = "Cập nhật cân lúc " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                typeId = this.cbbType.SelectedIndex,
                topSeal = this.txtTopSeal.Text,
                createdOn = this.timeIn,
                createdBy = Common.userName,
                weightImpurity = weightImpurity,
                WeightImpurityPercent = WeightImpurityPercent
            };
            scaleUpdate.productMoney = weight2 < 0.01f ? 0 : scaleUpdate.exchange * float.Parse(this.txtPrice.Text);
            scaleUpdate.totalMoney = weight2 < 0.01f ? 0 : scaleUpdate.exchange * float.Parse(this.txtPrice.Text);

            string statusCode = "";
            int id = objScale.UpdateScaleChange(scaleUpdate,ref statusCode);

            if (statusCode == "OK")
            {
                this.getScaleData();
                this.setControlState(false);

                this.cbbTypeIdSearch.Enabled = true;
                this.txtSearchKey.ReadOnly = false;
                this.btnSearch.Enabled = true;
                this.btnSaveChange.Enabled = false;
            }
        }
        #endregion

        #region method txtDriverName_KeyDown
        private void txtDriverName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.txtProductName.Focus();
            }
        }
        #endregion

        #region method btnAddItems1_Click
        private void btnAddItems1_Click(object sender, EventArgs e)
        {
            this.addProduct();
        }
        #endregion

        #region method mnuConfig_Click
        private void mnuConfig_Click(object sender, EventArgs e)
        {
            frmScaleListConfig objfrmScaleListConfig = new frmScaleListConfig();
            objfrmScaleListConfig.ShowDialog();

            this.dgvScale.Columns["dgvScaleTimeIn"].Visible = Common.ScaleTimeIn;
            this.dgvScale.Columns["dgvScaleWeightIn"].Visible = Common.ScaleWeightIn;
            this.dgvScale.Columns["dgvScaleTimeOut"].Visible = Common.ScaleTimeOut;
            this.dgvScale.Columns["dgvScaleWeightOut"].Visible = Common.ScaleWeightOut;
            this.dgvScale.Columns["dgvScaleWeightImpurity"].Visible = Common.ScaleWeightImpurity;
            this.dgvScale.Columns["dgvScaleTotalMoney"].Visible = Common.ScaleTotalMoney;
        }
        #endregion

        #region method btnAddVehicle_Click
        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            frmDirVehicle objfrmDirVehicle = new frmDirVehicle();
            objfrmDirVehicle.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            objfrmDirVehicle.WindowState = FormWindowState.Normal;
            objfrmDirVehicle.Size = new Size(850, 550);
            objfrmDirVehicle.MinimumSize = new Size(850, 550);
            objfrmDirVehicle.MaximumSize = new Size(850, 550);
            objfrmDirVehicle.StartPosition = FormStartPosition.CenterScreen;
            objfrmDirVehicle.ShowDialog();

            this.setDataToVehicleCollection();
            if (this.btnScale1.Enabled && this.txtVehicle.Text.Trim() == "")
            {
                this.txtVehicle.Text = objfrmDirVehicle.currVehicle;
            }
            this.txtVehicle.Focus();
        }
        #endregion

        #region method addProduct
        private void addProduct()
        {
            frmDirProduct objfrmDirProduct = new frmDirProduct();
            objfrmDirProduct.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            objfrmDirProduct.WindowState = FormWindowState.Normal;
            objfrmDirProduct.Size = new Size(850, 550);
            objfrmDirProduct.MinimumSize = new Size(850, 550);
            objfrmDirProduct.MaximumSize = new Size(850, 550);
            objfrmDirProduct.StartPosition = FormStartPosition.CenterScreen;
            objfrmDirProduct.ShowDialog();

            if (objfrmDirProduct.objProduct_Offline.id > 0)
            {
                this.productId = objfrmDirProduct.objProduct_Offline.id;
                this.productName = objfrmDirProduct.objProduct_Offline.name;
                //   this.txtProductDescription.Text = this.productDescription;
                // this.productPrice = objfrmDirProduct.objProduct_Offline.price;

                for (int i = 0; i < this.objTableProduct.Rows.Count; i++)
                {
                    if (this.objTableProduct.Rows[i]["name"].ToString().Trim().ToUpper() == this.productName.Trim().ToUpper() || this.objTableProduct.Rows[i]["code"].ToString().Trim().ToUpper() == this.productName.Trim().ToUpper())
                    {
                        this.productId = int.Parse(this.objTableProduct.Rows[i]["id"].ToString());
                        this.txtProductName.Text = this.objTableProduct.Rows[i]["name"].ToString();
                        if (this.cbbType.SelectedIndex == 0)
                        {
                            this.productPrice = float.Parse(this.objTableProduct.Rows[i]["priceInput"].ToString());
                        }
                        else if (this.cbbType.SelectedIndex == 1)
                        {
                            this.productPrice = float.Parse(this.objTableProduct.Rows[i]["priceOutput"].ToString());
                        }
                        else
                        {
                            this.productPrice = 0;
                        }
                        this.proportion = float.Parse(this.objTableProduct.Rows[i]["proportion"].ToString());
                        this.txtPrice.Text = string.Format("{0:#,##0}", double.Parse(this.productPrice.ToString()));
                        this.txtProportion.Text = string.Format("{0:#,##0}", double.Parse(this.proportion.ToString()));
                        break;
                    }
                }




            }


            this.setDataToProductCollection();
            this.txtProductName.Focus();
            
        }
        #endregion

        #region method btnAddItems2_Click
        private void btnAddItems2_Click(object sender, EventArgs e)
        {
            this.addProduct();
        }
        #endregion  

        #region method btnConnectCom_Click
        private void btnConnectCom_Click(object sender, EventArgs e)
        {
            try
            {
                frmScaleUpdateConfirm objfrmScaleUpdateConfirm = new frmScaleUpdateConfirm();
                objfrmScaleUpdateConfirm.ShowDialog();
                if (!objfrmScaleUpdateConfirm.statusOK)
                {
                    return;
                }
                if (this.serialPort1.IsOpen)
                {
                    MessageBox.Show("Đang ngắt kết nối cân điện tử!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.AutoConnectScale = false;
                    this.serialPort1.Close();
                    this.btnConnectCom.Text = "Mở kết nối cân";
                }
                else
                {
                    MessageBox.Show("Đang bật kết nối cân điện tử!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.AutoConnectScale = true;
                    this.serialPort1.Open();
                    this.btnConnectCom.Text = "Đóng kết nối cân";
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAutoSyncGSKS_Click(object sender, EventArgs e)
        {
            bool currentState = (bool)(btnAutoSyncGSKS.Tag ?? true);
            bool newState = !currentState;

            SetAutoSyncState(newState);
        }
        #endregion

        #region method txtVehicle_KeyDown
        private void txtVehicle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && this.txtVehicle.Text.Trim() != "")
            {
                bool findItem = false;
                for (int i = 0; i < this.objTableVehicle.Rows.Count; i++)
                {
                    if (this.objTableVehicle.Rows[i]["vehiceCode"].ToString().Trim().ToUpper() == this.txtVehicle.Text.Trim().ToUpper())
                    {
                        findItem = true;
                        this.vehicleid = int.Parse(this.objTableVehicle.Rows[i]["id"].ToString());
                        this.vehicleCode = this.objTableVehicle.Rows[i]["vehiceCode"].ToString();

                        if (this.cbbType.SelectedIndex == 2 && float.Parse(this.objTableVehicle.Rows[i]["tonnageDefault"].ToString()) > 0)
                        {
                            this.txtWeight2.Text = this.objTableVehicle.Rows[i]["tonnageDefault"].ToString();
                        }

                        this.txtDriverName.Text = this.objTableVehicle.Rows[i]["DriverName"].ToString();

                        this.txtDriverName.Focus();
                        break;
                    }
                }
                if (!findItem)
                {
                    this.AddVehicle();
                    findItem = false;
                    for (int i = 0; i < this.objTableVehicle.Rows.Count; i++)
                    {
                        if (this.objTableVehicle.Rows[i]["vehiceCode"].ToString().Trim().ToUpper() == this.txtVehicle.Text.Trim().ToUpper())
                        {
                            this.vehicleid = int.Parse(this.objTableVehicle.Rows[i]["id"].ToString());
                            this.vehicleCode = this.objTableVehicle.Rows[i]["vehiceCode"].ToString();

                            if (this.cbbType.SelectedIndex == 2 && float.Parse(this.objTableVehicle.Rows[i]["tonnageDefault"].ToString()) > 0)
                            {
                                this.txtWeight2.Text = this.objTableVehicle.Rows[i]["tonnageDefault"].ToString();
                            }

                            this.txtDriverName.Text = this.objTableVehicle.Rows[i]["DriverName"].ToString();

                            this.txtDriverName.Focus();
                            break;
                        }
                    }
                }
                this.LoadCustomer();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                this.txtDriverName.Focus();
            }
        }
        #endregion

        #region method setControlState
        private void setControlState(bool state)
        {
            this.btnAdd.Enabled = !state;
            this.btnScale1.Enabled = state;
            this.btnScale2.Enabled = state;
            this.btnScaleCancel.Enabled = state;
            this.dgvScale.Enabled = !state;
            //this.txtBillId.ReadOnly = !state;
            //tạm bỏ để cho sửa
            //this.cbbType.Enabled = state;
            //this.txtCustomerName.ReadOnly = !state;
            //this.btnSearchPartner.Enabled = state;
            //this.txtCustomerAddress.Enabled = state;
            //this.txtVehicle.Enabled = state;
            //this.btnSearchVihecle.Enabled = state;
            //this.txtPhone.ReadOnly = !state;
            //this.txtProductName.ReadOnly = !state;
            
            //this.txtProportion.ReadOnly = !state;
            //this.txtPercentageOfImpurities.ReadOnly = !state;
            //this.txtImpurities.ReadOnly = true;
            this.txtWeight.ReadOnly = true;
            this.txtWeight1.ReadOnly = true;
            this.txtWeight2.ReadOnly = true;
            this.txtPercentageOfImpurities.ReadOnly = true;

            this.txtId.Text = "";

            this.customerId = 0;
            this.CustomerName = "";
            this.customerAddress = "";
            this.txtCustomerName.Text = "";
            this.txtCustomerAddress.Text = "";
            this.txtPhone.Text = "";
            this.customerPhone = "";

            this.vehicleid = 0;
            this.vehicleCode = "";
            this.txtVehicle.Text = "";
            this.txtDriverName.Text = "";

            this.txtProductName.Text = "";
            this.txtPrice.Text = "0";
            this.txtProportion.Text = "0";
            this.txtPercentageOfImpurities.Text = "0";
            this.txtImpurities.Text = "0";
            this.txtWeight1.Text = "0";
            this.txtWeight2.Text = "0";
            this.txtWeight.Text = "0";

            this.txtTopSeal.ReadOnly = !state;
            this.txtTopSeal.Text = "";

            this.txtNote.ReadOnly = !state;
            this.txtNote.Text = "";

            this.ptbImg1.Image = null;
            this.ptbImg2.Image = null;
            this.ptbImg3.Image = null;

            if (state)
            {
                this.cbbType.Focus();
            }
            else
            {
                this.btnAdd.Focus();
            }
        }
        #endregion

        #region method btnGetLicensePlate_Click
        private void btnGetLicensePlate_Click(object sender, EventArgs e)
        {
            this.getLicensePlate1();
            if (this.txtVehicle.Text.Trim() == "")
            {
                this.getLicensePlate2();
            }
        }

        private void ctmScaleClone1_Click(object sender, EventArgs e)
        {
            var idString = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleId"].Value.ToString();
            var id = int.Parse(idString);
            objScale.CloneScaleIn(id);
            this.getScaleData();
        }

        private void btnUpdateBiXe_Click(object sender, EventArgs e)
        {
            try
            {
                string vehicleCode = this.txtVehicle.Text?.Trim();
                if (string.IsNullOrWhiteSpace(vehicleCode))
                {
                    MessageBox.Show("Vui lòng nhập biển số xe.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.txtVehicle.Focus();
                    return;
                }

                // Thêm nếu biển số chưa có
                this.AddVehicleAuto();

                // Parse theo NumberStyles.Any và InvariantCulture/CurrentCulture để tránh lỗi dấu phẩy/chấm thập phân
                if (!double.TryParse(this.lblScaleInfo.Text?.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out double tonnageDefault) &&
                    !double.TryParse(this.lblScaleInfo.Text?.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out tonnageDefault))
                {
                    MessageBox.Show("Số cân không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (tonnageDefault <= 0)
                {
                    MessageBox.Show("Số cân phải lớn hơn 0 trước khi cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn cập nhật bì xe [{vehicleCode}] thành [{tonnageDefault:0.##}] không?",
                    "Xác nhận cập nhật bì",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                string result = this.objVehicle.updateTonnageDefault(vehicleCode, tonnageDefault);

                if (string.Equals(result, "OK", StringComparison.OrdinalIgnoreCase))
                {
                    this.setDataToVehicleCollection();
                    MessageBox.Show("Cập nhật bì xe thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(string.IsNullOrWhiteSpace(result) ? "Cập nhật thất bại." : result, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region method getLicensePlate1
        // LUU Y: phan nhan dien bien so da bi vo hieu tu truoc (code cu bi comment het).
        // Hien tai bam nut "lay bien so" khong lam gi ca. Giu lai khung ham de sau nay
        // noi lai API neu can, va de khong phai sua day noi su kien trong Designer.
        private async Task getLicensePlate1()
        { 
            var myBase64Image = "";
            if (this.TypeCamera == "DAHUA")
            {
                  this.CaptureCameraDahuaBMP(1, CameraChannelOf(1), LoginIdOf(1), ref myBase64Image);
            }
            else
            {
                 this.CaptureCameraHikvision(CameraChannelOf(1), HikUserIdOf(1), ref myBase64Image);
                
            }
          
            // Dùng await trực tiếp, giúp ứng dụng không bị đơ giao diện
            var result = await CallRecognizeApiAsync(myBase64Image, x: 0, y: 0, width: 0, height: 0);

            if (result != null && !string.IsNullOrEmpty(result.Text))
            {
                AppendLogSafe($"Biển số nhận diện cam1: {result.Text}");
                lblMsg.Text = $"{result.Text}";
                this.txtVehicle.Text = $"{result.Text}";

                this.AddVehicleAuto();
                this.LoadCustomer();
            }
            else
            {
                AppendLogSafe("Không nhận được kết quả từ API cam1.");
                lblMsg.Text = $"-/-";
            }
        }
        #endregion

        #region method getLicensePlate2
        private async Task getLicensePlate2()
        {
            var myBase64Image = "";
            if (this.TypeCamera == "DAHUA")
            {
                this.CaptureCameraDahuaBMP(2, CameraChannelOf(2), LoginIdOf(2), ref myBase64Image);
            }
            else
            {
                this.CaptureCameraHikvision(CameraChannelOf(2), HikUserIdOf(2), ref myBase64Image);

            }

            // Dùng await trực tiếp, giúp ứng dụng không bị đơ giao diện
            var result = await CallRecognizeApiAsync(myBase64Image, x: 0, y: 0, width: 0, height: 0);

            if (result != null && !string.IsNullOrEmpty(result.Text))
            {
                AppendLogSafe($"Biển số nhận diện cam2: {result.Text}");
                lblMsg.Text = $"{result.Text}";
                this.txtVehicle.Text = $"{result.Text}";

                this.AddVehicleAuto();
                this.LoadCustomer();
            }
            else
            {
                AppendLogSafe("Không nhận được kết quả từ API cam2.");
                lblMsg.Text = $"-/-";
            }
        }
        #endregion

        #region gọi lpr server

        private async Task<OcrReply> CallRecognizeApiAsync(string base64Image, int x = 0, int y = 0, int width = 0, int height = 0)
        {
            string apiPathLPR = this.objConfigXMLSystem.GetKey("apiLPR");
            try
            {
                var requestData = new
                {
                    base64 = base64Image,
                    x = x,
                    y = y,
                    width = width,
                    height = height
                };

                // 1. Chuyển object thành chuỗi JSON bằng Newtonsoft.Json
                string jsonPayload = JsonConvert.SerializeObject(requestData);
                var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    
                    string url = $"{apiPathLPR}/api/recognize";

                    // 2. Dùng PostAsync thay vì PostAsJsonAsync
                    var response = await client.PostAsync(url, httpContent);

                    if (response.IsSuccessStatusCode)
                    {
                        // 3. Đọc chuỗi kết quả trả về từ server
                        string responseString = await response.Content.ReadAsStringAsync();

                        // 4. Parse ngược lại thành object OcrReply
                        var result = JsonConvert.DeserializeObject<OcrReply>(responseString);
                        return result;
                    }
                    else
                    {
                        Console.WriteLine($"API trả về lỗi: {(int)response.StatusCode} - {response.ReasonPhrase}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi kết nối tới API: {ex.Message}");
            }

            return null;
        }

        private void btnDVKT_Click(object sender, EventArgs e)
        {
            frmSelectPartner objfrmSelectPartner = new frmSelectPartner();
            objfrmSelectPartner.isDVKT = true;
            objfrmSelectPartner.ShowDialog();
            if (objfrmSelectPartner.objCustomerOffline.id > 0)
            {
                this.customerId_IsDVKT = objfrmSelectPartner.objCustomerOffline.id;
                this.txtDVKT.Text = objfrmSelectPartner.objCustomerOffline.name;
            }
            this.setDataToCustomerCollectionIsDVKT();
        }

        #endregion

        #region method btnSearch_Click
        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.getScaleData();
        }
        #endregion

        #region method btnPayment_Click
        private void btnPayment_Click(object sender, EventArgs e)
        {
            frmScalePaymentOffline objfrmScalePaymentOffline = new frmScalePaymentOffline();
            objfrmScalePaymentOffline.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            objfrmScalePaymentOffline.Text = "Thanh toán";
            objfrmScalePaymentOffline.cbbTypeId.SelectedIndex = 1;
            objfrmScalePaymentOffline.cbbTypeId.Enabled = false;
            objfrmScalePaymentOffline.customerId = int.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerId"].Value.ToString());
            objfrmScalePaymentOffline.txtCustomerName.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerName"].Value.ToString();
            objfrmScalePaymentOffline.btnSearchPartner.Enabled = false;
            objfrmScalePaymentOffline.txtCustomerAddress.Text = this.dgvScale.Rows[this.currIndex].Cells["dgvScaleCustomerAddress"].Value.ToString();
            objfrmScalePaymentOffline.txtScaleId.Text = this.scaleId.ToString();
            objfrmScalePaymentOffline.txtMoney.Text = string.Format("{0:#,##0}", double.Parse(this.dgvScale.Rows[this.currIndex].Cells["dgvScalemoneyDebt"].Value.ToString()));
            objfrmScalePaymentOffline.txtMoney.ReadOnly = false;
            objfrmScalePaymentOffline.btnAdd.Enabled = false;
            objfrmScalePaymentOffline.scaleId = this.scaleId;
            objfrmScalePaymentOffline.billId = 0;

            objfrmScalePaymentOffline.ShowDialog();
            if (objfrmScalePaymentOffline.statusCode == "OK")
            {
                this.getScaleData();
            }
        }
        #endregion

        #region method setDataToCustomerCollection
        private void setDataToCustomerCollection()
        {
            AutoCompleteStringCollection auto1 = new AutoCompleteStringCollection();
            txtCustomerName.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtCustomerName.AutoCompleteSource = AutoCompleteSource.CustomSource;

            this.objTableCustomer = this.objCustomer.getCustomer();
            for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
            {
                auto1.Add(this.objTableCustomer.Rows[i]["name"].ToString());
            }
            txtCustomerName.AutoCompleteCustomSource = auto1;
        }

        private void setDataToCustomerCollectionIsDVKT()
        {
            AutoCompleteStringCollection auto1 = new AutoCompleteStringCollection();
            txtDVKT.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtDVKT.AutoCompleteSource = AutoCompleteSource.CustomSource;

            this.objTableCustomer = this.objCustomer.getCustomer();
            for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
            {
                auto1.Add(this.objTableCustomer.Rows[i]["name"].ToString());
            }
            txtDVKT.AutoCompleteCustomSource = auto1;
        }

        #endregion

        #region method setDataToVehicleCollection
        private void setDataToVehicleCollection()
        {
            AutoCompleteStringCollection auto1 = new AutoCompleteStringCollection();
            txtVehicle.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtVehicle.AutoCompleteSource = AutoCompleteSource.CustomSource;

            this.objTableVehicle = this.objVehicle.getVehicle();
            for (int i = 0; i < this.objTableVehicle.Rows.Count; i++)
            {
                auto1.Add(this.objTableVehicle.Rows[i]["VehiceCode"].ToString());
            }

            txtVehicle.AutoCompleteCustomSource = auto1;
        }
        #endregion

        #region method setDataToProductCollection
        private void setDataToProductCollection()
        {
            AutoCompleteStringCollection auto1 = new AutoCompleteStringCollection();
            this.txtProductName.AutoCompleteMode = AutoCompleteMode.Suggest;
            this.txtProductName.AutoCompleteSource = AutoCompleteSource.CustomSource;

            this.objTableProduct = this.objProduct.getProduct();
            for (int i = 0; i < this.objTableProduct.Rows.Count; i++)
            {
                auto1.Add(this.objTableProduct.Rows[i]["Name"].ToString());
            }

            this.txtProductName.AutoCompleteCustomSource = auto1;
        }
        #endregion

        #region method sy_Callback
        void sy_Callback(string data, string deviceId, string cardNo)
        {
            //this.lblCardData.BeginInvoke((MethodInvoker)delegate () { this.lblCardData.Text = data; });
            //this.lblCarddeviceId.BeginInvoke((MethodInvoker)delegate () { this.lblCarddeviceId.Text = deviceId; });
            //this.lblCardNo.BeginInvoke((MethodInvoker)delegate () {
            //    this.txtVehicle.Text = this.objVehicle.getDetailByCardNo(cardNo);
            //});
        }
        #endregion

        #region method AddCustomer
        private void AddCustomer()
        {
            Customer_Offline objCustomerNew = new Customer_Offline();
            objCustomerNew.id = 0;
            objCustomerNew.code = "";
            objCustomerNew.name = this.txtCustomerName.Text;
            objCustomerNew.address = this.txtCustomerAddress.Text;
            objCustomerNew.phone = this.txtPhone.Text;
            objCustomerNew.email = "";
            objCustomerNew.bankAccount = "";
            objCustomerNew.debtFirst = 0;
            objCustomerNew.note = "";
            objCustomerNew.createdBy = Common.userName;

            string msg = objCustomerNew.updateCustomer();
            if (msg == "OK")
            {
                this.setDataToCustomerCollection();
            }
        }
        #endregion

        #region method AddVehicle
        private void AddVehicle()
        {
            Vehicle_Offline objVehicleNew = new Vehicle_Offline();

            objVehicleNew.id = 0;
            objVehicleNew.vehiceCode = this.txtVehicle.Text;
            objVehicleNew.rfidCode = "";
            objVehicleNew.driverName = this.txtDriverName.Text;
            objVehicleNew.driverPhone = "";
            objVehicleNew.tonnageDefault = 0;
            objVehicleNew.transportationCompany = "";
            objVehicleNew.createdBy = Common.userName;

            string msg = objVehicleNew.updateVehicle();
            if (msg == "OK")
            {
                this.setDataToVehicleCollection();
            }
        }
        #endregion

        #region method chup anh tu camera

        /// <summary>
        /// Chup anh tu 3 camera, gan vao phieu can va upload len server.
        /// frameCode: 11/12/13 cho lan can 1, 21/22/23 cho lan can 2.
        /// </summary>
        private void CaptureScaleImages(int frameCode, int weighCount)
        {
            for (int camera = 1; camera <= 3; camera++)
            {
                if (PictureOf(camera).Image != null)
                {
                    continue;
                }
                if (!UsingCameraOf(camera))
                {
                    continue;
                }
                // Camera 3 chi xu ly khi da co dia chi camera
                if (camera == 3 && string.IsNullOrEmpty(this.CameraUrl3))
                {
                    continue;
                }
                this.CaptureOneImage(camera, frameCode + camera - 1, weighCount);
            }
        }

        /// <summary>
        /// Chup 1 anh: uu tien chup tu SDK, neu khong duoc thi chup lai vung xem truoc tren man hinh.
        /// </summary>
        private void CaptureOneImage(int camera, int uploadCode, int weighCount)
        {
            string imgSigBase64 = "";
            Bitmap captured = null;

            if (this.TypeCamera == "DAHUA")
            {
                captured = this.CaptureCameraDahuaBMP(camera, CameraChannelOf(camera), LoginIdOf(camera), ref imgSigBase64);
            }
            else
            {
                captured = this.CaptureCameraHikvision(CameraChannelOf(camera), HikUserIdOf(camera), ref imgSigBase64);
                if (captured == null)
                {
                    captured = this.CaptureCameraHikvisionBMP(CameraChannelOf(camera), HikUserIdOf(camera), ref imgSigBase64, HikRealHandleOf(camera));
                }
            }

            if (captured != null)
            {
                PictureOf(camera).Image = captured;
                this.objImages.scaleId = this.scaleId.ToString();
                this.objImages.companyCode = "huehoai";
                this.objImages.base64 = imgSigBase64;
                this.UploadScaleImage(imgSigBase64, uploadCode, weighCount);
                return;
            }

            // Du phong: chup lai phan dang xem truoc cua camera
            imgSigBase64 = this.CaptureCameraPreviewScreen(camera);
            this.UploadScaleImage(imgSigBase64, uploadCode, weighCount);
        }

        /// <summary>
        /// Chup lai vung xem truoc cua camera tren man hinh, tra ve chuoi base64.
        /// </summary>
        private string CaptureCameraPreviewScreen(int camera)
        {
            PictureBox preview = CameraPreviewOf(camera);
            Bitmap captured = new Bitmap(preview.Width, preview.Height);
            using (Graphics g = Graphics.FromImage(captured))
            {
                g.CopyFromScreen(preview.PointToScreen(Point.Empty), Point.Empty, preview.Size);
            }
            PictureOf(camera).Image = captured;

            string base64 = "";
            using (MemoryStream ms = new MemoryStream())
            {
                using (Bitmap bitmap = new Bitmap(PictureOf(camera).Image))
                {
                    bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    base64 = Convert.ToBase64String(ms.ToArray());
                }
            }
            return base64;
        }

        /// <summary>
        /// Upload anh len server va gan duong dan vao dung cot anh cua phieu can.
        /// Cot anh: Img11/12/13 la lan can 1, Img21/22/23 la lan can 2.
        /// </summary>
        private void UploadScaleImage(string imgSigBase64, int uploadCode, int weighCount)
        {
            if (imgSigBase64 == "")
            {
                return;
            }

            this.objImages.companyCode = "huehoai";
            this.objImages.base64 = imgSigBase64;
            this.objImages.scaleId = this.scaleId.ToString();

            string pathUrl = this.objImages.uploadImage(uploadCode);
            if (pathUrl.Trim() == "")
            {
                return;
            }

            if (weighCount == 1)
            {
                switch (uploadCode)
                {
                    case 11: this.objScale.scaleImageCreate(this.scaleId, pathUrl, "", "", "", "", ""); break;
                    case 12: this.objScale.scaleImageCreate(this.scaleId, "", pathUrl, "", "", "", ""); break;
                    case 13: this.objScale.scaleImageCreate(this.scaleId, "", "", pathUrl, "", "", ""); break;
                }
            }
            else
            {
                switch (uploadCode)
                {
                    case 21: this.objScale.scaleImageCreate(this.scaleId, "", "", "", pathUrl, "", ""); break;
                    case 22: this.objScale.scaleImageCreate(this.scaleId, "", "", "", "", pathUrl, ""); break;
                    case 23: this.objScale.scaleImageCreate(this.scaleId, "", "", "", "", "", pathUrl); break;
                }
            }
        }

        private PictureBox PictureOf(int camera)
        {
            switch (camera)
            {
                case 1: return this.ptbImg1;
                case 2: return this.ptbImg2;
                default: return this.ptbImg3;
            }
        }

        private bool UsingCameraOf(int camera)
        {
            switch (camera)
            {
                case 1: return UsingCamera1;
                case 2: return UsingCamera2;
                default: return UsingCamera3;
            }
        }

        #endregion

        private void AppendLogSafe(string message)
        {
            // Kiểm tra nếu Form này đã hoặc đang bị đóng/hủy thì chặn đứng lập tức, không cho xử lý tiếp
            if (this.IsDisposed || this.Disposing)
            {
                System.Diagnostics.Debug.WriteLine($"[CẢNH BÁO] Form ma mang ID {this.GetHashCode()} định ghi log: {message}");
                return;
            }

            if (txtLogTest.InvokeRequired)
            {
                // Nếu gọi từ thread khác => quay lại UI thread
                txtLogTest.Invoke(new Action(() => AppendLogSafe(message)));
            }
            else
            {
                try
                {
                    // Kiểm tra an toàn cho TextBox trước khi thao tác
                    if (txtLogTest == null || txtLogTest.IsDisposed) return;

                    // Thêm dòng mới lên đầu
                    string time = DateTime.Now.ToString("HH:mm:ss");
                    string newLine = $"[{time}] {message}\r\n";

                    // In ra cửa sổ Output để bạn đối chiếu ID Form nào đang thực sự được ghi log
                    System.Diagnostics.Debug.WriteLine($"[LOG THÀNH CÔNG] Form ID: {this.GetHashCode()} - Text: {message}");

                    // Ghép log mới lên trước nội dung cũ
                    txtLogTest.Text = newLine + txtLogTest.Text;

                    // Giữ lại tối đa 10000 ký tự để tránh nặng
                    if (txtLogTest.TextLength > 10000)
                    {
                        txtLogTest.Text = txtLogTest.Text.Substring(0, 10000);
                    }

                    // Ép UI vẽ lại chữ ngay lập tức
                    txtLogTest.Refresh();
                }
                catch (Exception e)
                {
                    /* bỏ qua lỗi nếu textbox dispose */
                    System.Diagnostics.Debug.WriteLine("Lỗi ghi log: " + e.Message);
                }
            }
        }
        private float TinhKhoiLuongQuyDoi(float weight1, float weight2, float proportion, float weightImpurity)
        {
            if (proportion == 0f)
                return 0f;

            int decimals = 2;
            string configVal = this.objConfigXML?.GetKey("lamtronm3");
            if (!string.IsNullOrWhiteSpace(configVal) && int.TryParse(configVal.Trim(), out int parsedDecimals))
            {
                // Giới hạn 0..28 cho decimal, và thực tế float chỉ có ~6-7 chữ số có nghĩa
                decimals = Math.Max(0, Math.Min(28, parsedDecimals));
            }

            // Làm tròn tạp chất lấy nguyên
            

            decimal rawValue = ((Math.Abs((decimal)weight1 - (decimal)weight2) - (decimal)weightImpurity) / (decimal)proportion) ;
            decimal rounded = Math.Round(rawValue, decimals, MidpointRounding.AwayFromZero);

            return (float)rounded;
        }
        private void AddVehicleAuto()
        {
            try
            {
                bool findItem = false;
                for (int i = 0; i < this.objTableVehicle.Rows.Count; i++)
                {
                    if (this.objTableVehicle.Rows[i]["vehiceCode"].ToString().Trim().ToUpper() == this.txtVehicle.Text.Trim().ToUpper())
                    {
                        findItem = true;
                        this.vehicleid = int.Parse(this.objTableVehicle.Rows[i]["id"].ToString());
                        this.vehicleCode = this.objTableVehicle.Rows[i]["vehiceCode"].ToString();

                        if (this.cbbType.SelectedIndex == 2 && float.Parse(this.objTableVehicle.Rows[i]["tonnageDefault"].ToString()) > 0)
                        {
                            this.txtWeight2.Text = this.objTableVehicle.Rows[i]["tonnageDefault"].ToString();
                        }

                        this.txtDriverName.Text = this.objTableVehicle.Rows[i]["DriverName"].ToString();

                        this.txtDriverName.Focus();
                        break;
                    }
                }
                if (!findItem)
                {
                    this.AddVehicle();
                    findItem = false;
                    for (int i = 0; i < this.objTableVehicle.Rows.Count; i++)
                    {
                        if (this.objTableVehicle.Rows[i]["vehiceCode"].ToString().Trim().ToUpper() == this.txtVehicle.Text.Trim().ToUpper())
                        {
                            this.vehicleid = int.Parse(this.objTableVehicle.Rows[i]["id"].ToString());
                            this.vehicleCode = this.objTableVehicle.Rows[i]["vehiceCode"].ToString();

                            if (this.cbbType.SelectedIndex == 2 && float.Parse(this.objTableVehicle.Rows[i]["tonnageDefault"].ToString()) > 0)
                            {
                                this.txtWeight2.Text = this.objTableVehicle.Rows[i]["tonnageDefault"].ToString();
                            }

                            this.txtDriverName.Text = this.objTableVehicle.Rows[i]["DriverName"].ToString();

                            this.txtDriverName.Focus();
                            break;
                        }
                    }
                }
            }
            catch { }
        }

        private void AddCustomerAuto()
        {
            bool findItem = false;
            for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
            {
                if (this.objTableCustomer.Rows[i]["name"].ToString().Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper() || this.objTableCustomer.Rows[i]["code"].ToString().Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper())
                {
                    findItem = true;
                    this.customerId = int.Parse(this.objTableCustomer.Rows[i]["id"].ToString().Trim());
                    this.CustomerName = this.objTableCustomer.Rows[i]["name"].ToString().Trim();
                    this.customerAddress = this.objTableCustomer.Rows[i]["address"].ToString().Trim();
                    this.customerPhone = this.objTableCustomer.Rows[i]["phone"].ToString().Trim();
                    this.txtCustomerName.Text = this.objTableCustomer.Rows[i]["name"].ToString().Trim();
                    this.txtCustomerAddress.Text = this.objTableCustomer.Rows[i]["address"].ToString().Trim();
                    this.txtPhone.Text = this.objTableCustomer.Rows[i]["phone"].ToString().Trim();
                    this.txtVehicle.Focus();
                    break;
                }
            }
            if (!findItem)
            {
                this.AddCustomer();
                for (int i = 0; i < this.objTableCustomer.Rows.Count; i++)
                {
                    if (this.objTableCustomer.Rows[i]["name"].ToString().Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper() || this.objTableCustomer.Rows[i]["code"].ToString().Trim().ToUpper() == this.txtCustomerName.Text.Trim().ToUpper())
                    {
                        this.customerId = int.Parse(this.objTableCustomer.Rows[i]["id"].ToString().Trim());
                        this.CustomerName = this.objTableCustomer.Rows[i]["name"].ToString().Trim();
                        this.customerAddress = this.objTableCustomer.Rows[i]["address"].ToString().Trim();
                        this.customerPhone = this.objTableCustomer.Rows[i]["phone"].ToString().Trim();
                    }
                }
                this.txtVehicle.Focus();
            }
        }

        private void LoadCustomer()
        {
            if (!Common.RecommendAuto) return;
            try
            {
                var objCustomer = this.objScale.getCustomerByBSX(this.txtVehicle.Text);

                if (objCustomer.Rows.Count > 0)
                {
                    this.customerId = int.Parse(objCustomer.Rows[0]["CustomerId"].ToString());
                    this.txtCustomerName.Text = objCustomer.Rows[0]["CustomerName"].ToString();
                    this.txtCustomerAddress.Text = objCustomer.Rows[0]["CustomerAddress"].ToString();
                    this.txtPhone.Text = objCustomer.Rows[0]["CustomerPhone"].ToString();
                    this.txtDriverName.Text = objCustomer.Rows[0]["DriverName"].ToString();
                    this.CustomerName = this.txtCustomerName.Text;
                    this.customerAddress = this.txtCustomerAddress.Text;
                    this.customerPhone = this.txtPhone.Text;
                    this.AddVehicleAuto();
                }
                else
                {
                    this.AddVehicleAuto();
                }

                // Load thông tin hàng hóa

                if (chkAutoProduct.Checked)
                {
                    try
                    {
                        this.productId = int.Parse(objCustomer.Rows[0]["ProductId"].ToString());
                        this.productName = objCustomer.Rows[0]["PName"].ToString();
                        this.txtProductName.Text = objCustomer.Rows[0]["PName"].ToString();
                        if (this.cbbType.SelectedIndex == 0)
                        {
                            this.productPrice = float.Parse(objCustomer.Rows[0]["priceInput"].ToString());
                        }
                        else if (this.cbbType.SelectedIndex == 1)
                        {
                            this.productPrice = float.Parse(objCustomer.Rows[0]["priceOutput"].ToString());
                        }
                        else
                        {
                            this.productPrice = 0;
                        }
                        this.proportion = float.Parse(objCustomer.Rows[0]["proportion"].ToString());
                        this.txtPrice.Text = string.Format("{0:#,##0}", double.Parse(this.productPrice.ToString()));
                        this.txtProportion.Text = string.Format("{0:#,##0}", double.Parse(this.proportion.ToString()));
                    }
                    catch
                    {
                        this.productId = 0;
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }
    }
}
