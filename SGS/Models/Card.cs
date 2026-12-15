using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using Method = RestSharp.Method;

namespace SGS.Models
{
    public class Card
    {
        public async Task readCardData()
        {
            await Task.Run(() =>
            {
                #region Khởi chạy lắng nghe dữ liệu từ đầu đọc thẻ
                IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, 8031);
                try
                {
                    Socket listener = new Socket(localEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                    listener.Bind(localEndPoint);
                    listener.Listen(10);

                    while (true)
                    {
                        Socket handler = listener.Accept();

                        string data = null;
                        byte[] bytes = null;

                        bytes = new byte[1024];
                        int bytesRec = handler.Receive(bytes);
                        data = Encoding.ASCII.GetString(bytes, 0, bytesRec);

                        if (data.Contains("(M03)Invalid card"))
                        {
                            Common.cardNumber = getCartNumber(data);
                        }

                        if (data.Length > 0)
                        {
                            data = "";
                            GC.Collect();
                        }
                    }

                }
                catch (Exception e)
                {
                }
                #endregion
            });
        }

        #region method readData
        public void readData()
        {
            #region Khởi chạy lắng nghe dữ liệu từ đầu đọc thẻ
            IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, 8031);
            try
            {
                Socket listener = new Socket(localEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                listener.Bind(localEndPoint);
                listener.Listen(10);

                while (true)
                {
                    Socket handler = listener.Accept();

                    string data = null;
                    byte[] bytes = null;

                    bytes = new byte[1024];
                    int bytesRec = handler.Receive(bytes);
                    data = Encoding.ASCII.GetString(bytes, 0, bytesRec);

                    if (data.Contains("(M03)Invalid card"))
                    {
                        Common.cardNumber = getCartNumber(data);
                    }

                    if (data.Length > 0)
                    {
                        data = "";
                        GC.Collect();
                    }
                }

            }
            catch (Exception e)
            {
            }
            #endregion
        }
        #endregion

        #region method getCartNumber
        private static string getCartNumber(string data)
        {
            string CardNumber = "";
            try
            {
                string[] Arr1 = data.Trim().Split(' ');
                string[] Arr2 = Arr1[2].Split(')');
                string[] Arr3 = Arr2[1].Split(':');
                CardNumber = Arr3[1];
            }
            catch (Exception Ex)
            {
                CardNumber = "";
            }
            return CardNumber;
        }
        #endregion
    }
}
