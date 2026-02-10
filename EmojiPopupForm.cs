using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SecretChat
{
    public partial class EmojiPopupForm : Form
    {
        public event Action<string> EmojiSelected;

        private string[] popularEmojis =
        {
            "😀", "😂", "🥰", "😎", "🤔", "😴", "🤗", "👋", "👍", "👎",
            "❤️", "🔥", "🎉", "🙏", "💪", "✨", "🤣", "😭", "😡", "😱",
            "🥺", "😍", "🤩", "😜", "😇", "🤪", "🥳", "😏", "😒", "🙄",
            "💀", "👻", "💩", "🤡", "👾", "🐶", "🐱", "🦊", "🐻", "🐼",
            "🍕", "🍔", "🍟", "🥤", "🍰", "🚀", "💎", "💰", "🎮", "📱",
            "💻", "🎵", "🎬", "⚽", "🏀", "🎯", "🌞", "🌙", "⭐", "🌈",
            "☕", "🍺", "🍷", "🎂", "🎁", "🎄", "🎓", "💍", "👑", "👜"
        };

        private FlowLayoutPanel emojiPanel;
        private const int EMOJI_SIZE = 40;
        private const int PANEL_PADDING = 10;

        public EmojiPopupForm()
        {
            InitializeForm();
            InitializeEmojis();
        }

        private void InitializeForm()
        {
            this.Text = "";
            this.FormBorderStyle = FormBorderStyle.None;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = Color.White;
            this.Padding = new Padding(1);

            this.CreateGraphics().DrawRectangle(
                new Pen(Color.LightGray, 1),
                0, 0, this.Width - 1, this.Height - 1
            );
        }

        private void InitializeEmojis()
        {
            emojiPanel = new FlowLayoutPanel();
            emojiPanel.Dock = DockStyle.Fill;
            emojiPanel.Padding = new Padding(PANEL_PADDING);
            emojiPanel.AutoScroll = true;
            emojiPanel.BackColor = Color.White;

            foreach (string emoji in popularEmojis)
            {
                Button emojiBtn = CreateEmojiButton(emoji);
                emojiPanel.Controls.Add(emojiBtn);
            }

            int cols = 8;
            int rows = (int)Math.Ceiling(popularEmojis.Length / (double)cols);

            this.Width = cols * EMOJI_SIZE + PANEL_PADDING * 2 + 20;
            this.Height = Math.Min(rows * EMOJI_SIZE + PANEL_PADDING * 2, 300);

            this.Controls.Add(emojiPanel);
        }

        private Button CreateEmojiButton(string emoji)
        {
            Button btn = new Button();
            btn.Text = emoji;
            btn.Font = new Font("Segoe UI Emoji", 14);
            btn.Size = new Size(EMOJI_SIZE, EMOJI_SIZE);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.White;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Tag = emoji;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.LightBlue;
                btn.FlatAppearance.BorderColor = Color.DodgerBlue;
                btn.FlatAppearance.BorderSize = 1;
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;

            };

            btn.Click += (s, e) =>
            {
                EmojiSelected?.Invoke(emoji);
                this.Hide();
            };

            return btn;
        }

        public void ShowNearControl(Control control)
        {
            Point screenPos = control.PointToScreen(new Point(0, control.Height));
            this.Location = screenPos;
            this.Show();
            this.BringToFront();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            this.Hide();
        }
    }
}