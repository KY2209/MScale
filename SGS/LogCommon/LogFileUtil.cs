using SGS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGS.LogCommon
{
    public class LogFileUtil
    {
        private static string _Path = "C:\\TVS_OFFLINE\\Config\\";
        private static bool DEBUG = true;

        public static void Write(string msg)
        { 
            try
            {
                using (StreamWriter w = File.AppendText(Path.Combine(_Path, "log.txt")))
                {
                    Log(msg, w);
                }
                if (DEBUG)
                    Console.WriteLine(msg);
            }
            catch (Exception e)
            {
                //Handle
            }
        }

        static private void Log(string msg, TextWriter w)
        {
            try
            {
                if (Common.userName != "tvs") return;
                w.Write(Environment.NewLine);
                w.Write("[{0} {1}]", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString());
                w.Write("\t");
                w.WriteLine(" {0}", msg);
            }
            catch (Exception e)
            {
                //Handle
            }
        }
    }
}
