using System;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace SecretChat
{
    public partial class ConnectRoomForm : Form
    {
        public string TargetIP { get; private set; } = "";
        public string Password { get; private set; } = "";
        public ConnectRoomForm()
        {
            InitializeComponent();

            PasswordBox.UseSystemPasswordChar = !PasswordBox.UseSystemPasswordChar;
        }

        private void connectRoomButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TargetIPBox.Text))
            {
                MessageBox.Show("Введите IP адрес комнаты!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TargetIPBox.Focus();
                return;
            }

            string ip = TargetIPBox.Text.Trim();
            if (!IsValidIP(ip))
            {
                MessageBox.Show("Введите корректный IP адрес!\nПример: 192.168.1.100",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                TargetIPBox.Focus();
                TargetIPBox.SelectAll();
                return;
            }

            TargetIP = ip;
            Password = PasswordBox.Text;

            this.DialogResult = DialogResult.OK;
        }

        private bool IsValidIP(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
                return false;

            string[] parts = ip.Split('.');
            if (parts.Length != 4)
                return false;

            foreach (string part in parts)
            {
                if (!int.TryParse(part, out int num) || num < 0 || num > 255)
                    return false;
            }

            return true;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void TargetIPBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                connectRoomButton.PerformClick();
            }
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                connectRoomButton.PerformClick();
            }
        }

        private void TargetIPBox_TextChanged(object sender, EventArgs e) { }

        private void hidePassButton_Click(object sender, EventArgs e)
        {
            PasswordBox.UseSystemPasswordChar = !PasswordBox.UseSystemPasswordChar;
        }
    }
}