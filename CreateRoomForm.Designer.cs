namespace SecretChat
{
    partial class CreateRoomForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateRoomForm));
            this.hidePassButton = new System.Windows.Forms.Button();
            this.createRoomButton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.PasswordBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.RoomIPBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // hidePassButton
            // 
            this.hidePassButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("hidePassButton.BackgroundImage")));
            this.hidePassButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.hidePassButton.Location = new System.Drawing.Point(259, 110);
            this.hidePassButton.Name = "hidePassButton";
            this.hidePassButton.Size = new System.Drawing.Size(40, 31);
            this.hidePassButton.TabIndex = 16;
            this.hidePassButton.UseVisualStyleBackColor = true;
            this.hidePassButton.Click += new System.EventHandler(this.hidePassButton_Click);
            // 
            // createRoomButton
            // 
            this.createRoomButton.Location = new System.Drawing.Point(34, 161);
            this.createRoomButton.Name = "createRoomButton";
            this.createRoomButton.Size = new System.Drawing.Size(265, 32);
            this.createRoomButton.TabIndex = 15;
            this.createRoomButton.Text = "Создать комнату";
            this.createRoomButton.UseVisualStyleBackColor = true;
            this.createRoomButton.Click += new System.EventHandler(this.createRoomButton_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 13);
            this.label2.TabIndex = 14;
            this.label2.Text = "Пароль(по желанию):";
            // 
            // PasswordBox
            // 
            this.PasswordBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PasswordBox.Location = new System.Drawing.Point(34, 110);
            this.PasswordBox.Multiline = true;
            this.PasswordBox.Name = "PasswordBox";
            this.PasswordBox.PasswordChar = '*';
            this.PasswordBox.Size = new System.Drawing.Size(214, 31);
            this.PasswordBox.TabIndex = 13;
            this.PasswordBox.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "IP-адрес:";
            // 
            // RoomIPBox
            // 
            this.RoomIPBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.RoomIPBox.Location = new System.Drawing.Point(34, 47);
            this.RoomIPBox.Multiline = true;
            this.RoomIPBox.Name = "RoomIPBox";
            this.RoomIPBox.Size = new System.Drawing.Size(265, 31);
            this.RoomIPBox.TabIndex = 11;
            // 
            // CreateRoomForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 226);
            this.Controls.Add(this.hidePassButton);
            this.Controls.Add(this.createRoomButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.PasswordBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.RoomIPBox);
            this.Name = "CreateRoomForm";
            this.Text = "CreateRoomForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button hidePassButton;
        private System.Windows.Forms.Button createRoomButton;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox PasswordBox;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox RoomIPBox;
    }
}