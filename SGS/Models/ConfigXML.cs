using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace SGS.Models
{
    class ConfigXML
    {
        #region method Declare ...
        private XmlDocument xmlDoc = new XmlDocument();
        private string sFileName = "Params.xml";
        private string sSettingsNodeName = "SGS";
        private string Path = "C:\\TVS_OFFLINE\\Config\\";
        #endregion

        #region method UpdateOrCreateAppSetting
        public void UpdateOrCreateAppSetting(string key, string value)
        {
            xmlDoc.Load(Path + sFileName);
            XmlNode appSettingsNode = xmlDoc.SelectSingleNode(sSettingsNodeName);
            XmlElement newItem = xmlDoc.CreateElement("add");
            newItem.SetAttribute("key", key);
            newItem.SetAttribute("value", value);
            appSettingsNode.AppendChild(newItem);
            xmlDoc.Save(Path + sFileName);
        }
        #endregion

        #region method UpdateKey
        public void UpdateKey(string strKey, string newValue)
        {
           xmlDoc.Load(Path + sFileName);
            if (!KeyExists(strKey))
            {
                xmlDoc.Load(Path + sFileName);
                XmlNode appSettingsNode = xmlDoc.SelectSingleNode(sSettingsNodeName);
                XmlElement newItem = xmlDoc.CreateElement("add");
                newItem.SetAttribute("key", strKey);
                newItem.SetAttribute("value", newValue);
                appSettingsNode.AppendChild(newItem);
                xmlDoc.Save(Path + sFileName);
            }
            //throw new ArgumentNullException("Key", "<" + strKey +
            //      "> does not exist in the configuration. Update failed.");
            else
            {
                XmlNode appSettingsNode = xmlDoc.SelectSingleNode(sSettingsNodeName);
                foreach (XmlNode childNode in appSettingsNode)
                {
                    if (childNode.Attributes["key"].Value == strKey)
                        childNode.Attributes["value"].Value = newValue;
                }
            }
            xmlDoc.Save(Path + sFileName);
        }
        #endregion

        #region method KeyExists
        private bool KeyExists(string strKey)
        {
            xmlDoc.Load(Path + sFileName);
            XmlNode appSettingsNode = xmlDoc.SelectSingleNode(sSettingsNodeName);
            foreach (XmlNode childNode in appSettingsNode)
            {
                if (childNode.Attributes["key"].Value == strKey)
                    return true;
            }
            return false;
        }
        #endregion        

        #region method GetKey
        public string GetKey(string strKey)
        {
            string sValue = "";
            try
            {
                xmlDoc.Load(Path + sFileName);
                XmlNode appSettingsNode = xmlDoc.SelectSingleNode(sSettingsNodeName);
                if (appSettingsNode == null)
                {
                    return "";
                }
                foreach (XmlNode childNode in appSettingsNode)
                {
                    if (childNode.Attributes["key"].Value == strKey)
                    {
                        sValue = childNode.Attributes["value"].Value;
                        break;
                    }
                }
                return sValue;
            }
            catch (Exception Ex)
            { 
                //MessageBox.Show(strKey+":"+ sValue+":"+Ex.Message);
                return "";
            }
        }
        #endregion
    }
}
