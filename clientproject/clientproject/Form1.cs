using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;
namespace clientproject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Socket clientsocket;

        string sfile = "";
        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                clientsocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint ip = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8080);
                await clientsocket.ConnectAsync(ip);
                richTextBox1.Text += "connected to server ...\n";

            }
            catch (Exception ex) 
            {
                MessageBox.Show("connection failed");
            }
        }

       

        private void button2_Click(object sender, EventArgs e)
        {
            BinaryWriter bw = new BinaryWriter(new NetworkStream(clientsocket));
            FileInfo fi = new FileInfo(sfile);
            byte[] data = File.ReadAllBytes(sfile);
            bw.Write(data.Length);
            bw.Write(fi.Name);
            
            bw.Write(data);
            richTextBox1.Text += "file sent \n";

            BinaryReader br = new BinaryReader(new NetworkStream(clientsocket));
            int size=br.ReadInt32();
            data=br.ReadBytes(size);
            string savepath = Path.Combine(Path.GetDirectoryName(sfile), "compressed_" + fi.Name + ".gz");
            File.WriteAllBytes(savepath, data);
            richTextBox1.Text += "compressed file received \n";

        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                sfile = ofd.FileName;
                textBox1.Text = sfile;
            }
        }
    }
}
