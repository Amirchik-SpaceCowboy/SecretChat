namespace SecretChat
{
    partial class SecretChat
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SecretChat));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.usernameBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chatBox = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.createRoomBtn = new System.Windows.Forms.Button();
            this.authRoomBtn = new System.Windows.Forms.Button();
            this.messageBox = new System.Windows.Forms.TextBox();
            this.leaveRoomBtn = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.takeEmojiBtn = new System.Windows.Forms.Button();
            this.pinFileBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(79, 42);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(103, 106);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // usernameBox
            // 
            this.usernameBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.usernameBox.Location = new System.Drawing.Point(36, 313);
            this.usernameBox.Multiline = true;
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.Size = new System.Drawing.Size(192, 31);
            this.usernameBox.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(32, 290);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Username:";
            // 
            // chatBox
            // 
            this.chatBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.chatBox.FormattingEnabled = true;
            this.chatBox.ItemHeight = 16;
            this.chatBox.Location = new System.Drawing.Point(322, 94);
            this.chatBox.Name = "chatBox";
            this.chatBox.Size = new System.Drawing.Size(348, 212);
            this.chatBox.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mistral", 36F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(36, 166);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(183, 57);
            this.label2.TabIndex = 4;
            this.label2.Text = "SecretChat";
            // 
            // createRoomBtn
            // 
            this.createRoomBtn.Location = new System.Drawing.Point(322, 42);
            this.createRoomBtn.Name = "createRoomBtn";
            this.createRoomBtn.Size = new System.Drawing.Size(161, 33);
            this.createRoomBtn.TabIndex = 5;
            this.createRoomBtn.Text = "Создать комнату";
            this.createRoomBtn.UseVisualStyleBackColor = true;
            // 
            // authRoomBtn
            // 
            this.authRoomBtn.Location = new System.Drawing.Point(500, 42);
            this.authRoomBtn.Name = "authRoomBtn";
            this.authRoomBtn.Size = new System.Drawing.Size(170, 33);
            this.authRoomBtn.TabIndex = 6;
            this.authRoomBtn.Text = "Войти в комнату";
            this.authRoomBtn.UseVisualStyleBackColor = true;
            // 
            // messageBox
            // 
            this.messageBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.messageBox.Location = new System.Drawing.Point(322, 323);
            this.messageBox.Multiline = true;
            this.messageBox.Name = "messageBox";
            this.messageBox.Size = new System.Drawing.Size(244, 37);
            this.messageBox.TabIndex = 7;
            // 
            // leaveRoomBtn
            // 
            this.leaveRoomBtn.Location = new System.Drawing.Point(322, 42);
            this.leaveRoomBtn.Name = "leaveRoomBtn";
            this.leaveRoomBtn.Size = new System.Drawing.Size(348, 33);
            this.leaveRoomBtn.TabIndex = 8;
            this.leaveRoomBtn.Text = "Покинуть комнату";
            this.leaveRoomBtn.UseVisualStyleBackColor = true;
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusLabel.ForeColor = System.Drawing.Color.Green;
            this.statusLabel.Location = new System.Drawing.Point(497, 383);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(87, 15);
            this.statusLabel.TabIndex = 9;
            this.statusLabel.Text = "• В комнате";
            // 
            // takeEmojiBtn
            // 
            this.takeEmojiBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("takeEmojiBtn.BackgroundImage")));
            this.takeEmojiBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.takeEmojiBtn.Location = new System.Drawing.Point(624, 323);
            this.takeEmojiBtn.Name = "takeEmojiBtn";
            this.takeEmojiBtn.Size = new System.Drawing.Size(46, 37);
            this.takeEmojiBtn.TabIndex = 10;
            this.takeEmojiBtn.UseVisualStyleBackColor = true;
            this.takeEmojiBtn.Click += new System.EventHandler(this.takeEmojiBtn_Click);
            // 
            // pinFileBtn
            // 
            this.pinFileBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pinFileBtn.BackgroundImage")));
            this.pinFileBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pinFileBtn.Location = new System.Drawing.Point(572, 323);
            this.pinFileBtn.Name = "pinFileBtn";
            this.pinFileBtn.Size = new System.Drawing.Size(46, 37);
            this.pinFileBtn.TabIndex = 11;
            this.pinFileBtn.UseVisualStyleBackColor = true;
            this.pinFileBtn.Click += new System.EventHandler(this.pinFileBtn_Click);
            // 
            // SecretChat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(704, 421);
            this.Controls.Add(this.pinFileBtn);
            this.Controls.Add(this.takeEmojiBtn);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.messageBox);
            this.Controls.Add(this.authRoomBtn);
            this.Controls.Add(this.createRoomBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.chatBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.usernameBox);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.leaveRoomBtn);
            this.Name = "SecretChat";
            this.Text = "SecretChat";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox usernameBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox chatBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button createRoomBtn;
        private System.Windows.Forms.Button authRoomBtn;
        private System.Windows.Forms.TextBox messageBox;
        private System.Windows.Forms.Button leaveRoomBtn;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button takeEmojiBtn;
        private System.Windows.Forms.Button pinFileBtn;
    }
}

