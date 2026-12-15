using Microsoft.AspNetCore.SignalR.Client;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using SGS.Models;
using SGS.Models.ApiResult;
using SGS.Reports;
using SGS.tvtcamera;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS.Gate
{
    public partial class frmGateHistory : Form
    {
        #region declare objects

        private static string hubUrl = "http://103.107.182.150:8013/chathub";
        private static HubConnection objHubConn_GetData = new HubConnectionBuilder()
                .WithUrl(hubUrl)  // URL của SignalR Hub
                .Build();
        private SGS.Models.Report objReport = new Models.Report();
        private int m_ulLogin;
        private UInt32 eer;
        private bool isLogin;//login status
        private static fMessageCallback fmc = null;
        private static fDrawCallback fdc = null;
        private static fAlarmCallback_V2 facb = null;
        private static fAlarmCallbackEx facbEx = null;
        private Dictionary<Guid, TreeNode> m_mapItem;
        private Dictionary<TreeNode, Guid> m_dicItem;
        private SynchronizationContext scc;
        private List<Plat_ResNodeInfo> faceMatchDev;
        private int targetIndex;
        private int m_picIndex;//searched picture index;
        private string userName;
        //private uint nodeID;
        private Guid nodeGuid;
        private Guid guidNull = new Guid(0, 0, 0, new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 });
        private Dictionary<uint, string> m_mapErrorString;
        private Color panelBorderColor = Color.Transparent;
        private bool isSubscribed;
        //public static VideoNew[] m_pVideoDlg;
        private ulong[] m_ulPlayHwnd;//实时播放句柄
        private uint m_nPlaybackhWnd;//回放句柄
        private uint m_ulDownloadstream;//下载句柄
        private uint m_ulDownloadstream1;//下载句柄
        private uint m_ulDownloadstream2;//下载句柄
        private const string m_csBackupPath = @"e:\platSdkDownload";
        private System.Timers.Timer downloadTimer;//下载定时器
        private System.Timers.Timer downloadTimer1;//下载定时器1
        private System.Timers.Timer downloadTimer2;//下载定时器1
        //private System.Timers.Timer requestStatistic;//获取人数统计定时器
        //private bool reqStatTimerStart;
        private Guid m_selNodeGuid;//选中的节点guid
        private Guid m_selAISrvGuid;//选中的智能服务器guid
        private Guid m_displayChlGuid;//选中的要显示人数统计的通道guid
        private bool hasNextPageTarget;//是否还有下页目标
        private uint currentTargetPageIndex;
        private FaceMatch_AlbumInfo selectedAlbum;
        private Dictionary<Guid, TreeNode> m_mapItemVechle;
        private Dictionary<TreeNode, Guid> m_dicItemVechle;
        private Guid nodeParkGuid;
        private Guid gateWayGuid;
        private Guid LaneGuid;
        //private AttendanceDetail adDlg;

        //string broker = "trungvietdemo.ddns.net";
        //int port = 18899;
        //string clientId = Guid.NewGuid().ToString();
        //string topic = "Parking/000-13914672/Online";
        //string username = "demotv";
        //string password = "trungviet123";
       
        private IMqttClient mqttClient;
        private string Topic = "Parking/000-13914672/Reader"; // Topic MQTT

        private SGS.Models.Vehicle objVehicle = new Models.Vehicle();
        private List<Customer> objListCustomer = new List<Customer>();
        private List<Vehicle> objListVehicle = new List<Vehicle>();
        private List<Product> objListProduct = new List<Product>();

        private string mqttBrokerName = "";
        private string mqttBrokerSndevice = "";
        private string mqttBrokerDescription = "";
        private int mqttBrokerCompanyId = 0;
        private string mqttBrokerTcpserver = "";
        private int mqttBrokerTcpport = 0;
        private string mqttBrokerUserName = "";
        private string mqttBrokerPassword = "";
        private bool mqllConnectStatus = false;

        private string camTvtName = "";
        private string camTvtSndevice = "";
        private string camTvtDescription = "";
        private string camTvtGuidDevice = "";
        private string camTvtTcpserver = "";
        private int camTvttcpport = 0;
        private string camTvtUserName = "";
        private string camTvtPassword = "";

        private int currIndex = -1;

        #endregion

        #region method frmGateHistory
        public frmGateHistory()
        {
           
            InitializeComponent();
           
           
        }
        #endregion

        #region method InitVehicleList
        private void InitVehicleList()
        {
            try
            {
                this.objListVehicle = this.objVehicle.getVehicleAsList("", Common.companyId);
            }
            catch (Exception ex)
            {

            }
        }
        #endregion

        #region methods tvtcamera
        private void GetSDKVersion()
        {
            string sdkVersion = Convert.ToString(PlatformSDKHelperEx.Plat_GetSDKVersionEx(), 16);
            string rightHalf = sdkVersion.Substring(sdkVersion.Length - 8, 8);
            string leftHalf = sdkVersion.Substring(0, sdkVersion.Length - 8);
            while (leftHalf.Length < 8)
                leftHalf = "0" + leftHalf;
        }
        private void MyInitial()
        {
            //m_pVideoDlg = new VideoNew[4];
            for (int i = 0; i < 1; i++)
            {
                VideoNew vd = new VideoNew();
                vd.index = i;
                if (i % 2 == 0)
                    vd.Location = new Point(4, 5 + (i / 2) * (vd.Height + 2));
                else
                    vd.Location = new Point(4 + (vd.Width + 2), 5 + (i / 2) * (vd.Height + 2));

                vd.Width = 300;
                vd.Height = 200;
                CLocalData.videos[i] = vd;
                panel1.Controls.Add(CLocalData.videos[i]);
                vd.SetWndIndex(i + 1);//

                //m_pVideoDlg[i] = vd;
            }
            
            CLocalData.videos[0].Video_Click(null, null);
            userName = "";
            isLogin = false;
            
            //nodeID = 0;
            nodeGuid = guidNull;
            isSubscribed = false; 
            CLocalData.m_ulLogin = 0; 
            m_ulPlayHwnd = new ulong[4]; 
        }
        #endregion

        #region method InitMqtt
        private async void InitMqtt()
        {
            try
            {               
                var factory = new MqttFactory();
                mqttClient = factory.CreateMqttClient();
                var guid = Guid.NewGuid();
                var mqttOptions = new MqttClientOptionsBuilder()
                    .WithClientId(guid.ToString())
                    .WithKeepAlivePeriod(TimeSpan.FromSeconds(60))
                    .WithTcpServer(this.mqttBrokerTcpserver, this.mqttBrokerTcpport) // Broker công khai
                    .WithCredentials(this.mqttBrokerUserName, this.mqttBrokerPassword) // Set username and password
                    .WithCleanSession()
                    .Build();

                // Xử lý sự kiện khi nhận tin nhắn
                mqttClient.ApplicationMessageReceivedAsync += async e =>
                {
                    string topic = e.ApplicationMessage.Topic;


                    string payload = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment.Array);
                // Hiển thị tin nhắn trên giao diện
                Invoke((MethodInvoker)(async () =>
                    {
                    //listBox1.Items.Add($"📩 {topic}: {payload}");
                    await ProcessCardReceived(payload);
                    }));

                    await Task.CompletedTask;
                };

                // Xử lý khi kết nối thành công
                mqttClient.ConnectedAsync += async e =>
                {
                    Invoke((MethodInvoker)(() =>
                    {
                        lblStatus.Text = "✅ Đã kết nối mqtt!";
                        lblStatus.ForeColor = System.Drawing.Color.Green;
                        this.mqllConnectStatus = true;
                    }));

                    await mqttClient.SubscribeAsync(Topic);
                };

                // Xử lý khi bị ngắt kết nối
                mqttClient.DisconnectedAsync += async e =>
                {
                    Invoke((MethodInvoker)(() =>
                    {
                        lblStatus.Text = "❌ Mất kết nối mqtt!";
                        lblStatus.ForeColor = System.Drawing.Color.Red;
                        this.mqllConnectStatus = false;
                    }));

                    await Task.Delay(TimeSpan.FromSeconds(5)); // Chờ 5 giây và thử kết nối lại
                await mqttClient.ConnectAsync(mqttOptions);
                };

                // Thực hiện kết nối MQTT
                await mqttClient.ConnectAsync(mqttOptions);
            }
            catch (Exception Ex)
            {
                this.mqllConnectStatus = false;
                //MessageBox.Show("Thông báo","Có lỗi xảy ra khi kết nối tới máy chủ!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ProcessCardReceived(string message)
        {
            listBox1.Items.Add($"📩 cardnumber: {message}");
            listBox1.TopIndex = listBox1.Items.Count - 1;
            var cardNo = ProcessCardNo(message);
            //var resId = await CaptureCameraAsync(cardNo);
            //if(resId > 0)
            //{
            //    // Gửi dữ liệu đến topic
            //    var messageCtrl = new MqttApplicationMessageBuilder()
            //        .WithTopic($"Parking/{this.mqttBrokerSndevice}/Ctrl/Action")     // Topic MQTT
            //        .WithPayload("*[1]ON[Time]10000[!]")                      // Dữ liệu gửi đi
            //        .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce) // QoS = 1
            //        .WithRetainFlag(false)                    // Không lưu lại tin nhắn cuối cùng
            //        .Build();

            //    await mqttClient.PublishAsync(messageCtrl);
            //}
            //this.getReportData();

           
        }
        private void InsertLog(object obj)
        {

            Task.Run(() =>
            {
                if (listBox1.InvokeRequired)
                {
                    listBox1.Invoke((MethodInvoker)(() =>
                    {
                        listBox1.Items.Add($"📩 camera: {obj}");
                        listBox1.TopIndex = listBox1.Items.Count - 1;
                    }));
                }
                else
                {
                    listBox1.Items.Add($"📩 camera: {obj}");
                    listBox1.TopIndex = listBox1.Items.Count - 1;
                }
                
            });

        }
        public async Task<int> CaptureCameraAsyncByLicensePlate(string vehicleCode)
        {
            var resId = 0;

            try
            {
                var res = await LogGatewayInOutByLicensePlateAsync(vehicleCode, Common.companyId, true, usingUHF: true, usingSyal: false, Common.access_token);
                if (res.Id > 0)
                {
                    resId = res.Id;
                    var vehicle = this.objListVehicle.FirstOrDefault(x => x.vehiceCode == vehicleCode);
                    InsertLog($"📩 nhận diện biển số xe: {vehicle?.vehiceCode} lúc {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}");
                    //this.listBox1.Items.Add($"📩 nhận diện biển số xe: {vehicle?.vehiceCode} lúc {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}");
                }
                //_log.Debug("Login capture:" + 1);
                //this.Init();

                var imgSigBase64 = "";
                string path = AppDomain.CurrentDomain.BaseDirectory + "images";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                DateTime now = DateTime.Now;
                string filePath = path + "\\" + string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second) + ".jpg";

                string savePath = filePath;
                int picSize = 1000 * 1024;
                IntPtr sp = Marshal.AllocHGlobal(picSize);
                int size = 0;
                var guidNode = new Guid(this.camTvtGuidDevice);
                bool ret = PlatformSDKHelperEx.Plat_CaptureJpgPictureDataEx(m_ulLogin, guidNode, sp, 10 * 1024 * 1024, ref size);
                if (ret)
                {
                    byte[] data = new byte[size];
                    Marshal.Copy(sp, data, 0, size);
                    if (File.Exists(savePath))
                        File.Delete(savePath);
                    FileStream fs = new FileStream(savePath, FileMode.Create);
                    BinaryWriter bw = new BinaryWriter(fs);
                    bw.Write(data, 0, data.Length);
                    fs.Flush();//数据写入图片文件
                    fs.Close();


                    var bitmap = (Bitmap)((new ImageConverter()).ConvertFrom(data));
                    System.IO.MemoryStream ms2 = new MemoryStream();
                    bitmap.Save(ms2, ImageFormat.Jpeg);
                    byte[] byteImage2 = ms2.ToArray();
                    imgSigBase64 = Convert.ToBase64String(byteImage2);

                    File.Delete(filePath);


                    // chỗ này xử lý thêm logic, nếu đã có thẻ vừa quét thì thôi, còn không thì upload ảnh lên với một vehicleCode mặc định

                    if (res.Id > 0)
                    {
                        var resUpload = await UploadImageAsync(new UploadImageRequestModel
                        {
                            companyCode = Common.companyCode,
                            base64 = imgSigBase64

                        }, Common.access_token);
                        if (!String.IsNullOrEmpty(resUpload?.pathUrl))
                        {
                            await InsertVehicleImageAsync(new CreateVehicleImageDTO
                            {
                                GatewayInOutId = res.Id,
                                Area = "gateway",
                                CompanyId = Common.companyId,
                                Direction = "gatewayin",
                                UrlImage = resUpload.pathUrl
                            }, Common.access_token);
                        }
                    }
                    resId = res.Id;
                }
                Marshal.FreeHGlobal(sp);
            }
            catch (Exception ex)
            {
            }
            return resId;
        }
        public async Task<int> CaptureCameraAsync(string cardNo)
        {
            var resId = 0;
            
            try
            {
                var res = await LogGatewayInOutAsync(cardNo, Common.companyId, true, usingUHF: true, usingSyal: false, Common.access_token);
                if(res.Id > 0)
                {
                    resId = res.Id;
                    var vehicle = this.objListVehicle.FirstOrDefault(x => x.rfidCode == cardNo);
                    this.listBox1.Items.Add($"📩 nhận diện biển số xe: {vehicle?.vehiceCode} lúc {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}");
                }
                //_log.Debug("Login capture:" + 1);
                //this.Init();
                 
                var imgSigBase64 = "";
                string path = AppDomain.CurrentDomain.BaseDirectory + "images";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                DateTime now = DateTime.Now;
                string filePath = path + "\\" + string.Format("{0}-{1}-{2}-{3}-{4}-{5}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second) + ".jpg";

                string savePath = filePath;
                int picSize = 1000 * 1024;
                IntPtr sp = Marshal.AllocHGlobal(picSize);
                int size = 0;
                var guidNode = new Guid(this.camTvtGuidDevice);
                bool ret = PlatformSDKHelperEx.Plat_CaptureJpgPictureDataEx(m_ulLogin, guidNode, sp, 1000 * 1024, ref size);
                if (ret)
                {
                    byte[] data = new byte[size];
                    Marshal.Copy(sp, data, 0, size);
                    if (File.Exists(savePath))
                        File.Delete(savePath);
                    FileStream fs = new FileStream(savePath, FileMode.Create);
                    BinaryWriter bw = new BinaryWriter(fs);
                    bw.Write(data, 0, data.Length);
                    fs.Flush();//数据写入图片文件
                    fs.Close();


                    var bitmap = (Bitmap)((new ImageConverter()).ConvertFrom(data));
                    System.IO.MemoryStream ms2 = new MemoryStream();
                    bitmap.Save(ms2, ImageFormat.Jpeg);
                    byte[] byteImage2 = ms2.ToArray();
                    imgSigBase64 = Convert.ToBase64String(byteImage2);

                    File.Delete(filePath);


                    // chỗ này xử lý thêm logic, nếu đã có thẻ vừa quét thì thôi, còn không thì upload ảnh lên với một vehicleCode mặc định

                    if (res.Id > 0)
                    {
                        var resUpload = await UploadImageAsync(new UploadImageRequestModel
                        {
                            companyCode = Common.companyCode,
                            base64 = imgSigBase64

                        }, Common.access_token);
                        if (!String.IsNullOrEmpty(resUpload?.pathUrl))
                        {
                            await InsertVehicleImageAsync(new CreateVehicleImageDTO
                            {
                                GatewayInOutId = res.Id,
                                Area = "gateway",
                                CompanyId = Common.companyId,
                                Direction = "gatewayin",
                                UrlImage = resUpload.pathUrl
                            }, Common.access_token);
                        }
                    }
                    resId = res.Id;
                }
                Marshal.FreeHGlobal(sp);
            }
            catch (Exception ex)
            {
            }
            return resId;
        }
        public async Task<ResponseGatewayInOutDTO> LogGatewayInOutAsync(string rfidCode, int companyId, bool inGateway, bool usingUHF, bool usingSyal, string token)
        {
            try
            {
                var client = new RestClient($@"{Common.api}/api/GatewayInOut/Create");
                var model = new
                {
                    RfidCode = rfidCode,
                    CompanyId = companyId,
                    InGateway = inGateway,
                    UsingSoyal = usingSyal,
                    UsingUHF = usingUHF,
                };
                var request = new RestRequest();
                request.Method = Method.Post;
                request.AddJsonBody(model);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("content-type", "application/json");
                request.AddHeader("Authorization", $"Bearer {token}");
                var response = client.Execute(request);
                string data = response.Content;
                var res = JsonConvert.DeserializeObject<ResponseGatewayInOutDTO>(data);
                return res;

            }
            catch (Exception ex)
            {

            }
            return new ResponseGatewayInOutDTO();
        }
        public async Task<ResponseGatewayInOutDTO> LogGatewayInOutByLicensePlateAsync(string vehicleCode, int companyId, bool inGateway, bool usingUHF, bool usingSyal, string token)
        {
            try
            {
                var client = new RestClient($@"{Common.api}/api/GatewayInOut/CreateByLicensePlate");
                var model = new
                {
                    vehicleCode = vehicleCode,
                    CompanyId = companyId,
                    InGateway = inGateway,
                    timeTrigger = 10
                };
                var request = new RestRequest();
                request.Method = Method.Post;
                request.AddJsonBody(model);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("content-type", "application/json");
                request.AddHeader("Authorization", $"Bearer {token}");
                var response = client.Execute(request);
                string data = response.Content;
                var res = JsonConvert.DeserializeObject<ResponseGatewayInOutDTO>(data);
                return res;

            }
            catch (Exception ex)
            {

            }
            return new ResponseGatewayInOutDTO();
        }
        public async Task<UploadImageResponseModel> InsertVehicleImageAsync(CreateVehicleImageDTO model, string token)
        {
            try
            {
                var client = new RestClient($@"{Common.api}/api/VehicleImage/Create");
                var request = new RestRequest();
                request.Method = Method.Post;
                request.AddJsonBody(model);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("content-type", "application/json");
                request.AddHeader("Authorization", $"Bearer {token}");
                var response = client.Execute(request);
                string data = response.Content;
                var res = JsonConvert.DeserializeObject<UploadImageResponseModel>(data);
                return res;

            }
            catch (Exception ex)
            {

            } 
            return new UploadImageResponseModel();
        }
        public async Task<UploadImageResponseModel> UploadImageAsync(UploadImageRequestModel model, string token)
        {
            try
            {

               // đẩy ảnh lên server để lưu, trả ra url
                var client = new RestClient($@"{Common.api}/api/UploadImage/upload");

                var request = new RestRequest();
                request.Method = Method.Post;
                request.AddJsonBody(model);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("content-type", "application/json");
                request.AddHeader("Authorization", $"Bearer {token}");
                var response = client.Execute(request);
                string data = response.Content;
                var res = JsonConvert.DeserializeObject<UploadImageResponseModel>(data);
                return res;
            }
            catch (Exception ex)
            {

            }
            return new UploadImageResponseModel();
        }
        public string ProcessCardNo(string message)
        {
            //*[Reader][2]16048673[!]
            var cardNo = message;
            try
            {
                cardNo = message.Replace("*[Reader][1]", "").Replace("*[Reader][2]", "").Replace("*[Reader][3]", "").Replace("*[Reader][4]", "").Replace("[!]", "");
            }
            catch (Exception ex)
            { 
            }
            return cardNo;
        }
        #endregion

        #region method frmGateHistory_Load
        private void frmGateHistory_Load(object sender, EventArgs e)
        {
            if(Common.companyCode != "tvs") this.Close();
            InitVehicleList();

            scc = SynchronizationContext.Current;
            m_mapItem = new Dictionary<Guid, TreeNode>();
            m_dicItem = new Dictionary<TreeNode, Guid>();

            m_mapItemVechle = new Dictionary<Guid, TreeNode>();
            m_dicItemVechle = new Dictionary<TreeNode, Guid>();
            faceMatchDev = new List<Plat_ResNodeInfo>();
            this.getMqttBroker();
            InitMqtt();

            GetSDKVersion();
            MyInitial();

            m_displayChlGuid = guidNull;

            hasNextPageTarget = false;
            currentTargetPageIndex = 0;
            nodeParkGuid = guidNull;
            gateWayGuid = guidNull;
            LaneGuid = guidNull;
            //this.btnStartCamTvt.PerformClick();
            //requestStatistic = new System.Timers.Timer(1000);
            //requestStatistic.Elapsed +=new System.Timers.ElapsedEventHandler(requestStatistic_Elapsed);
            //reqStatTimerStart = false;
            InitializeSignalR_getData();

            this.dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0).AddDays(-1);
            this.dtpTo.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            
            this.getReportData();
            this.txtKeyword.Focus();
        }
        #endregion

        #region method getReportData
        private void getReportData()
        {
            try
            {
                //string tmpTimeFrom = this.dtpFrom.Value.ToString("yyyy-MM-ddThh:mm:ss.fffZ");
                //string tmpTimeTo = this.dtpTo.Value.ToString("yyyy-MM-ddThh:mm:ss.fffZ");

                string tmpTimeFrom = this.dtpFrom.Value.ToString("yyyy-MM-dd") + "T" + this.dtpFrom.Value.ToString("HH:mm:ss");
                string tmpTimeTo = this.dtpTo.Value.ToString("yyyy-MM-dd") + "T" + this.dtpTo.Value.ToString("HH:mm:ss");


                DataTable objTableScale = this.objReport.getall(this.txtKeyword.Text, tmpTimeFrom, tmpTimeTo);

                this.dgvBill.AutoGenerateColumns = false;
                this.dgvBill.AllowUserToAddRows = false;

                if (objTableScale != null)
                {
                    this.dgvBill.DataSource = objTableScale;
                }

                if (objTableScale.Rows.Count > 0)
                {
                    this.btnPrintReport.Enabled = true;
                }
                else
                {
                    this.btnPrintReport.Enabled = false;
                }

                this.lblTotalItems.Text = this.dgvBill.RowCount.ToString();
                this.btnPrintBill.Enabled = false;
            }
            catch
            {

            }
        }
        #endregion

        #region method frmGateHistory_KeyDown
        private void frmGateHistory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                this.btnPrintBill.PerformClick();
            }
            else if (e.KeyCode == Keys.F9)
            {
                this.btnPrintReport.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.btnClose.PerformClick();
            }
        }
        #endregion

        #region method btnSearchPartner_Click
        private void btnSearchPartner_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region method btnPrintBill_Click
        private void btnPrintBill_Click(object sender, EventArgs e)
        {

        }
        #endregion

        #region method btnPrintReport_Click
        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            frmReportsView objfrmReportsView = new frmReportsView();
            objfrmReportsView.ReportName = "ReportsGatRepInOut";
            objfrmReportsView.objTableReportsGatRepInOut = (DataTable)this.dgvBill.DataSource;
            objfrmReportsView.ThoiGian = "Từ ngày " + this.dtpFrom.Value.ToString("dd/MM/yyyy") + " đến ngày " + this.dtpTo.Value.ToString("dd/MM/yyyy");
            objfrmReportsView.ShowDialog();
        }
        #endregion

        #region method btnClose_Click
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region method btnSearchVehicle_Click
        private void btnSearchVehicle_Click(object sender, EventArgs e)
        {
            this.getReportData();
        }
        #endregion

        #region method txtKeyword_KeyDown
        private void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.getReportData();
            }
        }
        #endregion

        #region method btnEnter_Click
        private void btnEnter_Click(object sender, EventArgs e)
        {
            this.getReportData();
        }
        #endregion

        #region method btnStartCamTvt_Click
        private void btnStartCamTvt_Click(object sender, EventArgs e)
        {
            //if (!isLogin)
            if (true)
            {
                this.getCameraTvtConfig();

                this.lblCamMsg.Text = "";
                this.btnStartCamTvt.Text = "Đang kết nối...";
                this.btnStartCamTvt.Refresh();
                this.lblCamMsg.Text = "";
                this.lblCamMsg.Refresh();

                //byte[] temp = Encoding.Default.GetBytes(lg.ip);
                //IntPtr hostAddr = Marshal.AllocHGlobal(temp.Length);
                //Marshal.Copy(temp, 0, hostAddr, temp.Length);
                //m_ulLogin = PlatformSDKHelperEx.Plat_Login(hostAddr, lg.port, lg.user, lg.psw);
                PlatformSDKHelperEx.Plat_InitializeEx(IntPtr.Zero, 0);
                fmc = MessageCb;
                if (!PlatformSDKHelperEx.Plat_SetMessageCBEx(fmc, IntPtr.Zero))
                    CommonMethods.ShowErrorMessage("Plat_SetMessageCB error");
                m_ulLogin = PlatformSDKHelperEx.Plat_LoginEx(this.camTvtTcpserver, this.camTvttcpport , this.camTvtUserName, this.camTvtPassword);
                Thread.Sleep(2000);
                eer = PlatformSDKHelperEx.Plat_GetLastErrorEx();
                //Marshal.FreeHGlobal(hostAddr);
                if (m_ulLogin > 0)
                {
                    isLogin = true;
                    CLocalData.m_ulLogin = m_ulLogin;
                    //load
                    //67ac84e7-0223-4b3a-9e34-b075962da042_TrungViet_Area\67ad484c-02ba-4087-aadf-c7dec8ce2d26_IPC\67ad484c-02ba-0000-bf74-fd72eb482fbf_IPC
                    // nodeGuid = m_dicItem[e.Node];
                    var guidNode = new Guid(this.camTvtGuidDevice);
                    int videoIndex = 0;
                    byte streamType = (byte)(0 + 1);
                    CLocalData.videos[videoIndex].StartPlay(guidNode, streamType);
                    this.btnStartCamTvt.Text = "Đã kết nối Camera";
                    this.btnStartCamTvt.Enabled = false;
                }
                else
                {
                    this.btnStartCamTvt.Text = "Kết nối Camera";
                    this.lblCamMsg.Text = "Lỗi khi kết nối Camera";
                }    
            }
            else
            {
                PlatformSDKHelperEx.Plat_SetMessageCBEx(null, IntPtr.Zero);
                bool ret = PlatformSDKHelperEx.Plat_LogOutEx(m_ulLogin);
                if (ret)
                {
                    m_mapItem.Clear();
                    m_dicItem.Clear();
                    m_mapItemVechle.Clear();
                    m_dicItemVechle.Clear();
                    isLogin = false;
                }
            }

            //if (!this.mqllConnectStatus)
            //{
            //    this.InitMqtt();
            //}
        }
        private void MessageCb(UInt32 lLoginID, UInt32 lMsgType, IntPtr szBuf, UInt32 nLen, IntPtr pUser)
        {
            //InsertLog(lMsgType);
            if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_CONNECT_NTF) //Login
            {
                Login_MsgResult LoginResult = (Login_MsgResult)Marshal.PtrToStructure(szBuf, typeof(Login_MsgResult));
                int statusID = LoginResult.nConnectState;
                if (statusID == (int)enPlat_ConnectState.PLAT_CONNECT_FAIL)
                    InsertLog("PLAT_CONNECT_FAIL");
                else if (statusID == (int)enPlat_ConnectState.PLAT_CONNECT_SUCCESS)
                    InsertLog("PLAT_CONNECT_SUCCESS");
                else if (statusID == (int)enPlat_ConnectState.PLAT_LOGINING)
                    InsertLog("PLAT_LOGINING");
                else if (statusID == (int)enPlat_ConnectState.PLAT_LOGIN_FAIL)
                    InsertLog("PLAT_LOGIN_FAIL, error:" + LoginResult.nErrorID);
                else if (statusID == (int)enPlat_ConnectState.PLAT_LOGIN_SUCCESS)
                {
                    InsertLog("PLAT_LOGIN_SUCCESS");

                }

                else if (statusID == (int)enPlat_ConnectState.PLAT_DISCONNECT)
                    InsertLog("PLAT_DISCONNECT");
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_RESLIST_NTF)// Device Node Information
            {
              //  DevResourceMsgCB(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_LIVEPLAY)
            {
                LivePlayMsg(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_PRESETINFO)
            {
             //   PresetMsg(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_CRUISEINFO)
            {
              // CruiseMsg(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_CONFIG)
            {
               // DevConfigMsg(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_AISERVER)//AI Server
            {
                AIServerMsgCB(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_FACE_MATCH || (UInt32)Plat_MsgType.MSGTYPE_ATTEND_INFO == lMsgType || (UInt32)Plat_MsgType.MSGTYPE_CPC_INFO == lMsgType)//
            {
              //  FaceMatchMsgCB(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_PLAYBACK_NTF)
            {
                //PlaybackMsg(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_LABEL_NTF)
            {
                if (nLen <= 0)
                    return;
                RecordLabel_MsgResult pResult = (RecordLabel_MsgResult)Marshal.PtrToStructure(szBuf, typeof(RecordLabel_MsgResult));
                szBuf += Marshal.SizeOf(typeof(RecordLabel_MsgResult));//地址偏移
                string log = string.Format("Label Result :  ret:{0}, err:{1}, label size:{2} ", pResult.nResult, pResult.nErrorID, pResult.nBufSize);
                InsertLog(log);
                if (pResult.nResult == 1 && pResult.pBuffer != null && pResult.nBufSize > 0)
                {
                    int labelSize = Marshal.SizeOf(typeof(RecordLabel));
                    int labelCount = pResult.nBufSize / labelSize;
                    for (int i = 0; i < labelCount; i++)
                    {
                        RecordLabel temp = (RecordLabel)Marshal.PtrToStructure(pResult.pBuffer, typeof(RecordLabel));
                        //CLocalData.Rec_Labels.Add(temp);
                        szBuf += labelSize;//地址偏移
                        string labelName = PlatformSDKHelperEx.ByteToStr(temp.szLabelName);
                        log = string.Format("Label info n:{0} , chlID:{1}, label_name:{2}, time:{3} ",
                            i, temp.lChlNodeID, labelName, temp.LabelTime);
                        InsertLog(log);
                        MessageBox.Show(labelName);
                    }
                }

            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_TARGET_INFO)
            {
             //   TargetInfoDataCB(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_ORG_INFO)
            {
               // AIOrgMsgCB(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_MATCH_UPDATE_PERSION_DEV)
            {
               // UpdatePersionRetCB(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_MATCH_GET_PERSION_DEV)
            {
                //GetPersionDevInfoCB(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_CMD_VECHLE_INFO)
            {
               // GetParkGateWayInfoCB(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_CMD_PASSRECORD_INFO)
            {
               // GetPassRecordInfo(szBuf, nLen);
            }
            else if (lMsgType == (UInt32)Plat_MsgType.MSGTYPE_LICENSE_PLATE_PICTURE)
            {
              //  GetLicensePlateMsgCB(szBuf, nLen);
            }

            else if ((UInt32)Plat_MsgType.MSGTYPE_CMD_PEOPLE_DETECION == lMsgType || (UInt32)Plat_MsgType.MSGTYPE_CMD_MOTOR_VEHICLE_DETECION == lMsgType || (UInt32)Plat_MsgType.MSGTYPE_CMD_NON_MOTOR_VEHICLE_DETECION == lMsgType)  //ÈË¡¢³µ¡¢·Ç×¥ÅÄ
            {
                Updateanh(szBuf, nLen);
                string log = string.Format(("receive AI snap msg. type = %d"), lMsgType);
                InsertLog(log);
            }

        }
        private void LivePlayMsg(IntPtr szBuf, UInt32 nLen)
        {
            StreamPlay_MsgResult pRet = (StreamPlay_MsgResult)Marshal.PtrToStructure(szBuf, typeof(StreamPlay_MsgResult));
            Guid temp = pRet.GuidNodeID;
            if (pRet.nOptType == (int)enPlat_PalyMsgType.PLAT_PLAYOPT_REALSTREAM)
            {
                string log = string.Format("realstream result, guid:{0},play,ret:{1},errid:{2}, ErrString:{3}", temp.ToString(), pRet.nResult,
            pRet.nErrorID, m_mapErrorString[pRet.nErrorID]);
                InsertLog(log);

            }
            else if (pRet.nOptType == (int)enPlat_PalyMsgType.PLAT_PLAYOPT_TALK)
            {
                string log = string.Format("Request Talk result, guid:{0},play,ret:{1},errid:{2}, ErrString:{3}", temp.ToString(), pRet.nResult,
            pRet.nErrorID, m_mapErrorString[pRet.nErrorID]);
                InsertLog(log);
            }
        }
        private void AIServerMsgCB(IntPtr szBuf, UInt32 nLen)
        {
            Plat_AnsiServerListMsg pResList = (Plat_AnsiServerListMsg)Marshal.PtrToStructure(szBuf, typeof(Plat_AnsiServerListMsg));
            if (pResList.nOptType == (int)enPlat_NodeOptType.NODEOPTTYPE_CREATE)//Received New Node
            {
                if (pResList.bFinshed == 0)
                {
                    Plat_AnsiServerInfo pNode = (Plat_AnsiServerInfo)Marshal.PtrToStructure(pResList.lpNodeinfo, typeof(Plat_AnsiServerInfo));
                    InsertAnsiServer(pNode);
                    CLocalData.m_mapAIServerInfo.Add(pNode.guid, pNode);
                }
                else
                {
                    string log = string.Format("Recv AI Server Info Finish,opt:{0},finish:{1}", pResList.nOptType, pResList.bFinshed);
                    InsertLog(log);
                }
            }
        }
        private void InsertAnsiServer(Plat_AnsiServerInfo pas)
        {
            ListViewItem item = new ListViewItem(ChangeToItems(pas));
            scc.Post(AddAnsiServer, item);
        }
        private string[] ChangeToItems(Plat_AnsiServerInfo pas)
        {
            //string tempStr = Encoding.Default.GetString(pas.szName);
            string tempStr = PlatformSDKHelperEx.ByteToStr(pas.szName);
            string[] tempStrings = { tempStr, pas.guid.ToString() };
            return tempStrings;
        }
        private void AddAnsiServer(object obj)
        {
           // lv_Server.Items.Add((ListViewItem)obj);
        }

        private void Updateanh(IntPtr szBuf, UInt32 nLen)
        {
            // Giải mã SnapInfo_MsgResult từ szBuf
            SnapInfo_MsgResult pRes = Marshal.PtrToStructure<SnapInfo_MsgResult>(szBuf);

            // Tính offset
            int offset = Marshal.SizeOf(typeof(SnapInfo_MsgResult));

            // Trỏ đến phần dữ liệu tiếp theo nếu cần
            IntPtr nextDataPtr = IntPtr.Add(szBuf, offset);

            // Xử lý theo nCmdType
            switch (pRes.nCmdType)
            {

                case (Int32)Plat_MsgType.MSGTYPE_CMD_MOTOR_VEHICLE_DETECION:
                    {
                        //InsertLog("MOTOR DETECT");
                        List<Plat_SnapMotor> motorList = new List<Plat_SnapMotor>();
                        Dictionary<byte[], int> mapData = new Dictionary<byte[], int>();

                        int offset1 = Marshal.SizeOf<SnapInfo_MsgResult>();
                        IntPtr currentPtr = IntPtr.Add(szBuf, offset1);

                        for (int i = 0; i < pRes.targetCount; i++)
                        {
                            // Parse 1 SnapMotor
                            var snapMotor = Plat_SnapMotor.ParseFrom(currentPtr);


                            Guid guid = new Guid(snapMotor.Header.chnlGuid);

                            // Chuyển Guid thành chuỗi
                            string guidString = guid.ToString();


                            motorList.Add(snapMotor);

                            // Di chuyển con trỏ
                            currentPtr = IntPtr.Add(currentPtr, snapMotor.SubImages.Sum(x => x.GetTotalSize()) + Marshal.SizeOf<Plat_SnapMotor_Head>());

                            // Lưu ảnh (khác IMAGE_SENCE)
                            foreach (var img in snapMotor.SubImages)
                            {
                                if (img.Head.type != ImageType.IMAGE_SENCE && img.ImageData != null && img.ImageData.Length > 0)
                                {
                                    mapData[img.ImageData] = img.ImageData.Length;
                                }
                            }
                        }

                        // Gọi showSnapData nếu có ảnh
                        if (mapData.Count > 0)
                        {
                            //m_pPreViewDlg.ShowSnapData(mapData);y
                            InsertLog("show anh");
                        }

                        // Xử lý biển số
                        if (motorList.Count > 0)
                        {
                            var first = motorList[0];
                            string plateNo = first.GetPlateNumber();

                            if (string.IsNullOrEmpty(plateNo))
                            {
                                // chưa nhận dạng
                                InsertLog("Chưa nhận dạng");
                            }
                            else
                            {
                                // đã nhận dạng biển số
                                
                                InsertLog(plateNo); 
                           

                              //  var resId =  CaptureCameraAsyncByLicensePlate(plateNo).GetAwaiter().GetResult();
                             
                             //   this.getReportData();
                            }
                        }

                        // Giải phóng ảnh loại IMAGE_SENCE
                        foreach (var motor in motorList)
                        {
                            foreach (var img in motor.SubImages)
                            {
                                if (img.Head.type == ImageType.IMAGE_SENCE && img.ImageData != null)
                                {
                                    img.ImageData = null; // GC sẽ thu gom sau
                                }
                            }
                        }
                        break;
                    }

                // bạn có thể thêm case khác
                default:
                    InsertLog("NO cmdtype");
                    break;
            }
        }
        #endregion

        #region method getCameraTvtConfig
        public void getCameraTvtConfig()
        {
            DataTable objTable = new DataTable();
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("api/CameraTvtConfig/GetList", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);
                //var jo = JObject.Parse(response.Content);
                string data = response.Content;
                var cameraData = response.Content; ;// jo["data"].ToString();
                objTable = (DataTable)JsonConvert.DeserializeObject(cameraData, (typeof(DataTable)));

                this.camTvtGuidDevice = objTable.Rows[0]["guidDevice"].ToString();
                this.camTvtName = objTable.Rows[0]["name"].ToString();
                this.camTvtSndevice = objTable.Rows[0]["sndevice"].ToString();
                this.camTvtDescription = objTable.Rows[0]["description"].ToString();
                this.camTvtTcpserver = objTable.Rows[0]["tcpserver"].ToString();
                this.camTvttcpport = int.Parse(objTable.Rows[0]["tcpport"].ToString());
                this.camTvtUserName = objTable.Rows[0]["cameraUserName"].ToString();
                this.camTvtPassword = objTable.Rows[0]["cameraPassword"].ToString();

                //
                if(Common.companyCode == "tvs")
                {
                    this.camTvtTcpserver = "tvs.camera.vn";// 123.31.29.140 "tvs.camera.vn";
                    this.camTvtPassword = "12345678";
                    this.camTvtGuidDevice = "67d8fb4b-0126-0000-ba3f-7ad93e95fb31";
                  //  this.camTvtGuidDevice = "67F894FE-003A-0000-BCA6-468DABA10DA3";
                }
            }
            catch (Exception Ex)
            {

            }
        }
        #endregion

        #region method getMqttBroker
        public void getMqttBroker()
        {
            try
            {
                var options = new RestClientOptions(Common.api)
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("api/MqttbrokersConfig/GetMqttBroker", Method.Get);
                request.AddHeader("Authorization", "Bearer " + Common.access_token);
                RestResponse response = client.Execute(request);
                var jo = JObject.Parse(response.Content);              

                this.mqttBrokerName = jo["name"].ToString();
                this.mqttBrokerSndevice = jo["sndevice"].ToString();
                this.mqttBrokerDescription = jo["description"].ToString();
                this.mqttBrokerCompanyId = int.Parse(jo["companyId"].ToString());
                this.mqttBrokerTcpserver = jo["tcpserver"].ToString();
                this.mqttBrokerTcpport = int.Parse(jo["tcpport"].ToString());
                this.mqttBrokerUserName = jo["userName"].ToString();
                this.mqttBrokerPassword = jo["password"].ToString();
                this.Topic = $"Parking/{mqttBrokerSndevice}/Reader";
            }
            catch (Exception Ex)
            {

            }
        }
        #endregion

        #region method dgvBill_CellEnter
        private void dgvBill_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.currIndex = e.RowIndex;
            this.btnPrintBill.Enabled = true;
        }
        #endregion

        #region method dgvBill_CellDoubleClick
        private void dgvBill_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (this.currIndex >= 0)
            {
                frmGateDetail objfrmGateDetail = new frmGateDetail();
                objfrmGateDetail.id = int.Parse(this.dgvBill.Rows[this.currIndex].Cells["Column1"].Value.ToString());
                objfrmGateDetail.lblVehicle.Text = this.dgvBill.Rows[this.currIndex].Cells["dgvBillVehicleCode"].Value.ToString();
                objfrmGateDetail.lblAccessTime.Text = DateTime.Parse(this.dgvBill.Rows[this.currIndex].Cells["dgvBillTimeIn"].Value.ToString()).ToString("HH:mm dd/MM/yyyy");
                if (this.dgvBill.Rows[this.currIndex].Cells["dgvBillTimeOut"].Value.ToString() != "")
                {
                    objfrmGateDetail.lblBillTimeOut.Text = DateTime.Parse(this.dgvBill.Rows[this.currIndex].Cells["dgvBillTimeOut"].Value.ToString()).ToString("HH:mm dd/MM/yyyy");
                }
                objfrmGateDetail.lblCustomer.Text = this.dgvBill.Rows[this.currIndex].Cells["dgvBillTransportationCompany"].Value.ToString();
                objfrmGateDetail.ShowDialog();
            }
        }
        #endregion

        #region method frmGateHistory_Shown
        private void frmGateHistory_Shown(object sender, EventArgs e)
        {
            this.btnStartCamTvt.PerformClick();
        }
        #endregion

        #region method InitializeSignalR_getData
        private async void InitializeSignalR_getData()
        {
            // Xử lý nhận message từ group
            objHubConn_GetData.On<object>("ReceiveMessageObject", (message) =>
            {
                 MessageBox.Show(message?.ToString(),"Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //this.getReportData();
            });

            try
            {
                // Kết nối tới Hub
                await objHubConn_GetData.StartAsync();

                // Tham gia group
                await objHubConn_GetData.InvokeAsync("AddToGroup", Common.companyId.ToString());
                Console.WriteLine("Joined group: group1");

                Console.WriteLine("Message sent to group1");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
        #endregion

        #region method btnTriggerBSX_Click
        private void btnTriggerBSX_Click(object sender, EventArgs e)
        {
            var guidNode = new Guid(this.camTvtGuidDevice);
            StartPlay(guidNode);
           /// UpdateNodePreset();
           // UpdateNodeCruise();
        }
        private void StartPlay(Guid guid)
        {
            if (guid == guidNull)
                return;
            else
            {
                try
                {
                    int videoIndex = CLocalData.m_iCurWndIndex - 1;
                    byte streamType = (byte)(0 + 1);
                  //  m_ulPlayHwnd[videoIndex] = CLocalData.videos[videoIndex].StartPlay(guid, streamType);
                    int nSrvID = 0;
                  //  PlatformSDKHelperEx.Plat_LivePlayEx(CLocalData.m_ulLogin, guid, streamType, IntPtr.Zero, null, IntPtr.Zero);
                    PlatformSDKHelperEx.Plat_GetIASrvId(CLocalData.m_ulLogin, ref nSrvID);
                    if (nSrvID != 0)
                    {


                        //GUID_ST[] lstGuid = new GUID_ST[] { ConvertGuidToGUID_ST(guid) };
                        bool test;
                        test = PlatformSDKHelperEx.Plat_SubFacePicSingle(CLocalData.m_ulLogin, nSrvID, ref guid);
                       // InsertLog("TEST");
                    }

                }
                catch
                {

                }

            }
        }
        //private void UpdateNodePreset()
        //{
        //    if (GetPresetInfo())
        //    {
        //        cmb_Preset.Items.Clear();
        //        Thread.Sleep(200);//等待获取到预置点信息
        //        if (CLocalData.m_mapNodePresets.Count > 0)
        //            foreach (string s in CLocalData.m_mapNodePresets.Keys)
        //                cmb_Preset.Items.Add(s);
        //    }
        //}
        //private bool GetPresetInfo()
        //{
        //    Plat_Preset_Item ppi = new Plat_Preset_Item();
        //    return PlatformSDKHelperEx.Plat_PTZPresetInfoEx(CLocalData.m_ulLogin, nodeGuid, 102, ref ppi);
        //}
        //private void UpdateNodeCruise()
        //{
        //    if (GetCruiseInfo())
        //    {
        //        cmb_Cruise.Items.Clear();
        //        Thread.Sleep(1300);//等待获取到巡航信息
        //        if (CLocalData.m_mapNodeCruises.Count > 0)
        //            foreach (string s in CLocalData.m_mapNodeCruises.Keys)
        //                cmb_Cruise.Items.Add(s);
        //    }
        //}
        #endregion
    }
}
