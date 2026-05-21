using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace serverproject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Socket handelingsocket;
        private async void button1_Click(object sender, EventArgs e)
        {

            Socket welcoming = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint ip = new IPEndPoint(IPAddress.Any, 8080);
            welcoming.Bind(ip);
            welcoming.Listen(5);
            richTextBox1.Text += "waiting for client ...\n";
            
            while (true)
            {
                handelingsocket = await welcoming.AcceptAsync();
                richTextBox1.Text += "connected to client sucess \n";
                _ = Task.Run(() =>
                {
                    HandleClient(handelingsocket);
                });
            }
        }
        void HandleClient(Socket client)
        {
            try
            {
                NetworkStream ns = new NetworkStream(client);
                BinaryReader br = new BinaryReader(ns);
                BinaryWriter bw = new BinaryWriter(ns);
                
                int size = br.ReadInt32();
                string fname = br.ReadString();
                byte[] data = br.ReadBytes(size);
                Invoke((MethodInvoker)delegate
                {
                    richTextBox1.Text += $"received : {fname} \n";
                });

                byte[] compdata;
                using (MemoryStream ms = new MemoryStream())
                {
                    using (GZipStream gz = new GZipStream(ms, CompressionMode.Compress))
                    {
                        gz.Write(data, 0, data.Length);
                    }
                    compdata = ms.ToArray();
                }
                bw.Write(compdata.Length);
                bw.Write(compdata);
                Invoke((MethodInvoker)delegate
                {
                    richTextBox1.Text += "compressed file sent\n";
                });
                ns.Close();
                client.Close();
            }
            catch (Exception ex)
            {
                Invoke((MethodInvoker)delegate
                {
                    richTextBox1.Text += ex.Message+"\n";
                });
            }
            
        }
    }
}
