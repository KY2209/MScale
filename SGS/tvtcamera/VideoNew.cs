using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGS.tvtcamera
{
    public partial class VideoNew : UserControl
    {
        private int m_iSubWndIndex;  //窗口索引号
        //private uint m_nNodeID;       //node id	
        private Guid m_nodeGuid;//node guid
        private ulong m_ulPlayHwnd;  // the play handle 

        private Plat_Preset_Info m_PresetInfo;		//preset information
        private Plat_CruiseInfo m_CruisetInfo;
        private Plat_OSDInfo m_OsdInfo;
        private Plat_Stream_QualityConfig m_Main;
        private Plat_Stream_QualityConfig m_sub;
        private Plat_Stream_QualityConfig m_third;
        private bool m_bIsLocalRec;
        private bool m_bFullScreen;//是否全屏

        private fDrawCallback fdc;
        private Color panelBorderColor = Color.Transparent;
        public delChangeBorder del;
        private Point oldPoint;//原位置
        public int index { set; get; }
        public VideoNew()
        {
            InitializeComponent();
            MyInitial();

        }
        private void MyInitial()
        {
            m_iSubWndIndex = -1;
            //m_nNodeID = 0;
            m_nodeGuid = new Guid(0, 0, 0, new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 });
            m_ulPlayHwnd = 0;
            m_bFullScreen = false;
            m_bIsLocalRec = false;
            fdc = null;
            this.Paint += panel_Paint;
            panel1.Click += Video_Click;
            panel1.DoubleClick += Video_DoubleClick;
            del = ChangeBorder;


        }
        public void SetWndIndex(int Index)
        {
            m_iSubWndIndex = Index;
        }
        public ulong StartPlay(Guid guid, byte nStreamType = (byte)enPlat_StreamType.PLAT_LIVE_SUB_STREAM)
        {
            if (m_nodeGuid == guid) //the same node
                return 0;
            if (m_ulPlayHwnd > 0)//is playing
            {
                Stop();
            }
            m_ulPlayHwnd = PlatformSDKHelperEx.Plat_LivePlayEx(CLocalData.m_ulLogin, guid, nStreamType, panel1.Handle, null, IntPtr.Zero);
            if (m_ulPlayHwnd == 0)
                CommonMethods.ShowErrorMessage("Request LivePlay Failed ,Error:");
            m_nodeGuid = guid;
            fdc = OsdDisplay;
            bool ret = PlatformSDKHelperEx.Plat_SetDrawFunCBEx(m_ulPlayHwnd, fdc, IntPtr.Zero);

            return m_ulPlayHwnd;
        }
        public int Stop()
        {
            if (m_ulPlayHwnd == 0)
                return 0;

            //StopLocalrecord();

            bool bRet = PlatformSDKHelperEx.Plat_StopLivePlayEx(m_ulPlayHwnd);
            panel1.BackColor = Color.Transparent;
            panel1.BackColor = Color.Gray;

            m_nodeGuid = new Guid(0, 0, 0, new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 });
            m_ulPlayHwnd = 0;

            return 1;
        }
        private void OsdDisplay(ulong lLiveHandle, IntPtr hDC, IntPtr pUser)
        {
            if (hDC != null && hDC.ToInt32() != 0)
            {
                string txt = "example to show the OSD";
                Font drawFont = new Font("Arial", 18);
                Graphics gh = Graphics.FromHdc(hDC);
                SolidBrush drawBrush = new SolidBrush(Color.Red);
                Point a = new Point(10, 10);
                gh.DrawString(txt, drawFont, drawBrush, a);
            }

        }
        private void panel_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics,
            this.ClientRectangle,
            panelBorderColor, 3, ButtonBorderStyle.Solid,
            panelBorderColor, 3, ButtonBorderStyle.Solid,
            panelBorderColor, 3, ButtonBorderStyle.Solid,
            panelBorderColor, 3, ButtonBorderStyle.Solid);

        }

        public void Video_Click(object sender, EventArgs e)
        {
            CLocalData.SetWndIndex(m_iSubWndIndex);
        }
        public delegate void delChangeBorder(int i);
        public void ChangeBorder(int _index)
        {
            if (m_iSubWndIndex == _index)
                panelBorderColor = Color.Green;
            else
                panelBorderColor = Color.Transparent;
            this.Invalidate();
            this.Update();
        }
        public bool StartLocalRecord(string path)
        {
            if (m_ulPlayHwnd == 0)
                return false;
            m_bIsLocalRec = PlatformSDKHelperEx.Plat_StartLocalRecordEx(m_ulPlayHwnd, path);
            return m_bIsLocalRec;
        }
        public bool StopLocalrecord()
        {
            if (m_ulPlayHwnd == 0)
                return false;
            if (PlatformSDKHelperEx.Plat_StopLocalRecordEx(m_ulPlayHwnd))
            {
                m_bIsLocalRec = false;
                return true;
            }
            return false;
        }
        public bool OpenSound()
        {
            if (m_ulPlayHwnd == 0)
                return false;
            return PlatformSDKHelperEx.Plat_OpenSoundEx(m_ulPlayHwnd);
        }
        public bool CloseSound()
        {
            if (m_ulPlayHwnd == 0)
                return false;
            return PlatformSDKHelperEx.Plat_CloseSoundEx(m_ulPlayHwnd);
        }
        public bool CapturePic(string path)
        {
            return PlatformSDKHelperEx.Plat_CapturePictureEx(m_ulPlayHwnd, path);
        }

        private void Video_DoubleClick(object sender, EventArgs e)
        {
            m_bFullScreen = !m_bFullScreen;
            if (m_bFullScreen)
            {
                oldPoint = Location;
                Location = new Point(5, 8);
                Size = new Size(Width * 2 + 2, Height * 2 + 2);
                panel1.Size = new Size(panel1.Width * 2 + 2, panel1.Height * 2 + 2);
                foreach (VideoNew vn in CLocalData.videos)
                {
                    if (vn.index != index)
                        vn.Hide();
                }
            }
            else
            {
                Location = oldPoint;
                Size = new Size((Width - 2) / 2, (Height - 2) / 2);
                panel1.Size = new Size((panel1.Width - 2) / 2, (panel1.Height - 2) / 2);
                foreach (VideoNew vn in CLocalData.videos)
                    vn.Show();

            }
        }
    }
}
