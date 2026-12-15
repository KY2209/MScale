using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.IO;

namespace SGS.Models
{
    public class Lamp
    {
        static ASCIIEncoding encoding = new ASCIIEncoding();
        public void openLamp(string IpAddress)
        {
            try
            {
                int PORT_NUMBER = 10000;
                TcpClient client = new TcpClient();
                client.Connect(IpAddress, PORT_NUMBER);
                Stream stream = client.GetStream();
                byte[] data1 = encoding.GetBytes("*[L]ON[T]3000[!]");
                stream.Write(data1, 0, data1.Length);
            }
            catch (Exception Ex)
            {
            }
            finally
            {

            }
        }

        public void openRole(string IpAddress, int portNumber, int cmdNumber)
        {
            try
            {
                int PORT_NUMBER = portNumber;
                TcpClient client = new TcpClient();
                client.Connect(IpAddress, PORT_NUMBER);
                Stream stream = client.GetStream();
                byte[] data1 = encoding.GetBytes(cmdNumber.ToString());
                stream.Write(data1, 0, data1.Length);
            }
            catch (Exception Ex)
            {
            }
            finally
            {

            }
        }
    }
}
