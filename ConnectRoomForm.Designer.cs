namespace SecretChat
{
    partial class ConnectRoomForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConnectRoomForm));
            this.connectRoomButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.PasswordBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.TargetIPBox = new System.Windows.Forms.TextBox();
            this.hidePassButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // connectRoomButton
            // 
            this.connectRoomButton.Location = new System.Drawing.Point(34, 162);
            this.connectRoomButton.Name = "connectRoomButton";
            this.connectRoomButton.Size = new System.Drawing.Size(265, 32);
            this.connectRoomButton.TabIndex = 9;
            this.connectRoomButton.Text = "Подключиться";
            this.connectRoomButton.UseVisualStyleBackColor = true;
            this.connectRoomButton.Click += new System.EventHandler(this.connectRoomButton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Пароль(по желанию):";
            // 
            // PasswordBox
            // 
            this.PasswordBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PasswordBox.Location = new System.Drawing.Point(34, 111);
            this.PasswordBox.Multiline = true;
            this.PasswordBox.Name = "PasswordBox";
            this.PasswordBox.PasswordChar = '*';
            this.PasswordBox.Size = new System.Drawing.Size(214, 31);
            this.PasswordBox.TabIndex = 7;
            this.PasswordBox.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "IP-адрес:";
            // 
            // TargetIPBox
            // 
            this.TargetIPBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TargetIPBox.Location = new System.Drawing.Point(34, 48);
            this.TargetIPBox.Multiline = true;
            this.TargetIPBox.Name = "TargetIPBox";
            this.TargetIPBox.Size = new System.Drawing.Size(265, 31);
            this.TargetIPBox.TabIndex = 5;
            // 
            // hidePassButton
            // 
            this.hidePassButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("hidePassButton.BackgroundImage")));
            this.hidePassButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.hidePassButton.Location = new System.Drawing.Point(259, 111);
            this.hidePassButton.Name = "hidePassButton";
            this.hidePassButton.Size = new System.Drawing.Size(40, 31);
            this.hidePassButton.TabIndex = 10;
            this.hidePassButton.UseVisualStyleBackColor = true;
            this.hidePassButton.Click += new System.EventHandler(this.hidePassButton_Click);
            // 
            // ConnectRoomForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 226);
            this.Controls.Add(this.hidePassButton);
            this.Controls.Add(this.connectRoomButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.PasswordBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TargetIPBox);
            this.Name = "ConnectRoomForm";
            this.Text = "ConnectRoomForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button connectRoomButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox PasswordBox;
        public System.Windows.Forms.TextBox TargetIPBox;
        private System.Windows.Forms.Button hidePassButton;
    }
}