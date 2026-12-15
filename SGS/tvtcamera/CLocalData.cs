using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGS.tvtcamera
{
    class CLocalData
    {
        public static Dictionary<string, FaceMatch_AlbumInfo> m_vecTargetLib = new Dictionary<string, FaceMatch_AlbumInfo>();
        public static List<FaceMatch_TargetInfo> m_vecTarget = new List<FaceMatch_TargetInfo>();
        public static Dictionary<Guid, Plat_ResNodeInfo> m_mapNodeInfo = new Dictionary<Guid, Plat_ResNodeInfo>();
        public static Dictionary<Guid, Plat_AnsiServerInfo> m_mapAIServerInfo = new Dictionary<Guid, Plat_AnsiServerInfo>();
        public static int faceAlarmNotifyNum;
        public static int m_ulLogin;//login handler
        public static int m_iCurWndIndex = 1;
        public static Plat_Preset_Info pInfo;//获取到的预置位信息
        public static Dictionary<string, int> m_mapNodePresets = new Dictionary<string, int>();//节点的预置位信息
        public static Dictionary<int, Plat_Preset_Item> m_mapNodePresetItem = new Dictionary<int, Plat_Preset_Item>();
        public static Plat_CruiseInfo cInfo;//获取到的巡航信息
        public static Dictionary<string, int> m_mapNodeCruises = new Dictionary<string, int>();//节点的巡航信息
        public static Dictionary<int, Plat_CruiseItem> m_mapNodeCruiseItem = new Dictionary<int, Plat_CruiseItem>();
        public static Plat_OSDInfo OSD_Info;//获取到的OSD信息
        public const string m_strFolder = "D:\\PlatSDK_DemoFile\\";
        public static Dictionary<Guid, uint> map_node_talk = new Dictionary<Guid, uint>();
        public static List<Plat_Rec_File> Rec_Files = new List<Plat_Rec_File>();//搜索到的录像
        public static VideoNew[] videos = new VideoNew[4];//视频窗口
        public static Dictionary<int, Plat_Rec_File> map_index_rec = new Dictionary<int, Plat_Rec_File>();//搜索到的录像与列表序号对应字典
        public static Dictionary<Guid, Guid> m_cpcSubscriptionMap = new Dictionary<Guid, Guid>();//人数统计任务，通道guid与智能服务器guid
        public static List<Guid> TaskNodeGuid = new List<Guid>();
        public static List<Guid> TaskServerGuid = new List<Guid>();
        public static List<PassengerInfo> m_vecPassengerInfo = new List<PassengerInfo>();
        public static List<FaceMatch_AttendInfo> m_vecAttendanceInfo = new List<FaceMatch_AttendInfo>();
        public static List<FaceMatch_MatchedImageInfo> l_matchedImage = new List<FaceMatch_MatchedImageInfo>();
        public static Dictionary<Guid, UpdatePassengerInfo> m_mapPassenger = new Dictionary<Guid, UpdatePassengerInfo>();
        public static Dictionary<Guid, Plat_ResVechleNodeInfo> m_mapVechleNodeInfo = new Dictionary<Guid, Plat_ResVechleNodeInfo>();
        public CLocalData()
        {

        }
        public static void SetWndIndex(int nWndIndex)
        {
            int temp = m_iCurWndIndex;
            m_iCurWndIndex = nWndIndex;
            if (temp != m_iCurWndIndex)
            {
                for (int i = 0; i < 4; i++)
                {
                    //Form1.m_pVideoDlg[i].del(nWndIndex);
                    videos[i].del(nWndIndex);
                }
            }
        }
        public static void Clear()
        {
            pInfo = new Plat_Preset_Info();
            m_mapNodePresets.Clear();
            m_mapNodePresetItem.Clear();
            cInfo = new Plat_CruiseInfo();
            m_mapNodeCruises.Clear();
            m_mapNodeCruiseItem.Clear();
            map_node_talk.Clear();
        }


    }
}
