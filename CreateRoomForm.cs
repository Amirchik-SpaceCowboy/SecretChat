using System;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace SecretChat
{
    public partial class CreateRoomForm : Form
    {
        public string RoomIP { get; private set; } = "";
        public string Password { get; private set; } = "";


        public CreateRoomForm()
        {
            InitializeComponent();
            PasswordBox.UseSystemPasswordChar = !PasswordBox.UseSystemPasswordChar;

            AutoFillIP();
        }

        private void AutoFillIP()
        {
            try
            {
                string localIP = GetLocalIPAddress();
                RoomIPBox.Text = localIP;
                RoomIP = localIP;
            }
            catch
            {
                RoomIPBox.Text = "Не удалось определить IP";
                RoomIPBox.Enabled = false;
            }
        }

        private string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("IPv4 адрес не найден");
        }

        private void hidePassButton_Click(object sender, EventArgs e)
        {
            PasswordBox.UseSystemPasswordChar = !PasswordBox.UseSystemPasswordChar;
        }

        private void createRoomButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(RoomIPBox.Text) ||
                RoomIPBox.Text.Contains("Не удалось"))
            {
                MessageBox.Show("Не удалось определить IP адрес!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RoomIP = RoomIPBox.Text.Trim();
            Password = PasswordBox.Text;

            this.DialogResult = DialogResult.OK;
        }
    }
}