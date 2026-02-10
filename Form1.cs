using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SecretChat
{
    public partial class SecretChat : Form
    {
        private string _username = "";
        private bool _isInRoom = false;
        private bool _isHost = false;
        private string _currentRoomIP = "";

        private EmojiPopupForm emojiPopup;
        private bool emojiPopupVisible = false;

        // ДОБАВЛЯЕМ СЕТЕВОЙ МЕНЕДЖЕР
        private NetworkManager _networkManager;

        private OpenFileDialog openFileDialog;
        private ContextMenuStrip fileContextMenu;

        public SecretChat()
        {
            InitializeComponent();
            InitializeUI();
            InitializeEmojiPopup();
            InitializeFileContextMenu();
            InitializeFileDialog();
        }

        private void InitializeUI()
        {
            chatBox.Enabled = false;
            messageBox.Enabled = false;
            messageBox.Multiline = true;
            messageBox.AcceptsReturn = true;

            usernameBox.Text = Environment.UserName;
            _username = usernameBox.Text;

            leaveRoomBtn.Visible = false;
            statusLabel.Visible = false;

            messageBox.ForeColor = Color.Gray;
            messageBox.Text = "Введите сообщение... (Enter - отправить)";

            messageBox.Enter += MessageTextBox_Enter;
            messageBox.Leave += MessageTextBox_Leave;
            messageBox.KeyDown += MessageTextBox_KeyDown;
            usernameBox.TextChanged += UsernameBox_TextChanged;
            createRoomBtn.Click += CreateRoomBtn_Click;
            authRoomBtn.Click += AuthRoomBtn_Click;
            leaveRoomBtn.Click += LeaveRoomBtn_Click;

            this.FormClosing += SecretChat_FormClosing;
        }
        private void InitializeEmojiPopup()
        {
            emojiPopup = new EmojiPopupForm();
            emojiPopup.EmojiSelected += OnEmojiSelected;
        }

        private void OnEmojiSelected(string emoji)
        {
            InsertEmojiIntoMessage(emoji);
            emojiPopupVisible = false;
        }

        private void InsertEmojiIntoMessage(string emoji)
        {
            if (!_isInRoom) return;

            int cursorPos = messageBox.SelectionStart;
            messageBox.Text = messageBox.Text.Insert(cursorPos, emoji);
            messageBox.SelectionStart = cursorPos + emoji.Length;
            messageBox.Focus();
        }

        private void InitializeFileDialog()
        {
            openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Выберите файл для отправки";
            openFileDialog.Filter = "Все файлы (*.*)|*.*";
            openFileDialog.Multiselect = false;
            openFileDialog.RestoreDirectory = true;
        }

        private void InitializeFileContextMenu()
        {
            fileContextMenu = new ContextMenuStrip();

            ToolStripMenuItem saveItem = new ToolStripMenuItem("💾 Сохранить файл");
            saveItem.Click += (s, e) => SaveSelectedFile();

            ToolStripMenuItem openItem = new ToolStripMenuItem("🔓 Открыть файл");
            openItem.Click += (s, e) => OpenSelectedFile();

            fileContextMenu.Items.Add(saveItem);
            fileContextMenu.Items.Add(openItem);

            chatBox.ContextMenuStrip = fileContextMenu;
        }


        // --- ОБРАБОТЧИКИ СОБЫТИЙ ---

        private void CreateRoomBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernameBox.Text))
            {
                MessageBox.Show("Введите имя пользователя!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _username = usernameBox.Text.Trim();

            using (var createForm = new CreateRoomForm())
            {
                if (createForm.ShowDialog() == DialogResult.OK)
                {
                    CreateRoom(createForm.RoomIP, createForm.Password);
                }

                if (_networkManager != null)
                {
                    _networkManager.OnFileReceived += OnFileReceivedFromNetwork;
                }
            }
        }

        private void AuthRoomBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernameBox.Text))
            {
                MessageBox.Show("Введите имя пользователя!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _username = usernameBox.Text.Trim();

            using (var connectForm = new ConnectRoomForm())
            {
                if (connectForm.ShowDialog() == DialogResult.OK)
                {
                    JoinRoom(connectForm.TargetIP, connectForm.Password);
                }

                if (_networkManager != null)
                {
                    _networkManager.OnFileReceived += OnFileReceivedFromNetwork;
                }
            }
        }

        private void LeaveRoomBtn_Click(object sender, EventArgs e)
        {
            if (!_isInRoom) return;

            if (MessageBox.Show("Вы уверены, что хотите покинуть комнату?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LeaveRoom();
            }
        }
        // --- ЛОГИКА КОМНАТ ---

        private void CreateRoom(string roomIP, string password)
        {
            _isInRoom = true;
            _isHost = true;
            _currentRoomIP = roomIP;

            // ЗАПУСКАЕМ СЕРВЕР
            _networkManager = new NetworkManager(_username, OnNetworkMessageReceived);

            // ВАЖНО: Привязываем обработчик файлов
            _networkManager.OnFileReceived += OnFileReceivedFromNetwork;

            _networkManager.StartServer(8888);

            UpdateUIForRoom();
            AddSystemMessage($"✅ Вы создали комнату (порт 8888)");

            if (!string.IsNullOrEmpty(password))
            {
                AddSystemMessage($"🔒 Комната защищена паролем");
            }

            messageBox.Focus();
        }

        private void JoinRoom(string targetIP, string password)
        {
            _isInRoom = true;
            _isHost = false;
            _currentRoomIP = targetIP;

            _networkManager = new NetworkManager(_username, OnNetworkMessageReceived);

            _networkManager.OnFileReceived += OnFileReceivedFromNetwork;

            bool connected = _networkManager.ConnectToServer(targetIP, 8888);

            if (connected)
            {
                UpdateUIForRoom();
                AddSystemMessage($"✅ Подключились к комнате {targetIP}");

                if (!string.IsNullOrEmpty(password))
                {
                    AddSystemMessage($"🔐 Использован пароль для подключения");
                }
            }
            else
            {
                MessageBox.Show("Не удалось подключиться к комнате",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetUI();
                return;
            }

            messageBox.Focus();
        }

        // ОБНОВЛЕННЫЙ МЕТОД: обработка сетевых сообщений
        private void OnNetworkMessageReceived(string sender, string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnNetworkMessageReceived(sender, message)));
                return;
            }

            if (sender == "System" || sender == _username)
            {
                if (sender == "System")
                {
                    chatBox.Items.Add($"[{DateTime.Now:HH:mm}] ⚡ {message}");
                    chatBox.SelectedIndex = chatBox.Items.Count - 1;
                }
                return;
            }

            string formattedMessage = $"[{DateTime.Now:HH:mm}] {sender}: {message}";
            chatBox.Items.Add(formattedMessage);
            chatBox.SelectedIndex = chatBox.Items.Count - 1;
        }

        private void LeaveRoom()
        {
            if (_networkManager != null)
            {
                if (_isHost)
                {
                    _networkManager.SendMessage("Хост покинул комнату");
                }
                _networkManager.Stop();
                _networkManager = null;
            }

            AddSystemMessage("🔴 Вы покинули комнату");
            ResetUI();
            usernameBox.Focus();
        }

        private void UpdateUIForRoom()
        {
            createRoomBtn.Visible = false;
            authRoomBtn.Visible = false;
            leaveRoomBtn.Visible = true;

            chatBox.Enabled = true;
            messageBox.Enabled = true;
            messageBox.ForeColor = Color.Black;
            messageBox.Text = "";

            usernameBox.Enabled = false;

            string statusText = _isHost
                ? $"👑 Вы хост комнаты"
                : $"👤 Вы в комнате";

            statusLabel.Text = statusText;
            statusLabel.ForeColor = _isHost ? Color.Green : Color.Blue;
            statusLabel.Visible = true;

            this.Text = $"Secret Chat - {_username}";
        }

        private void ResetUI()
        {
            createRoomBtn.Visible = true;
            authRoomBtn.Visible = true;
            leaveRoomBtn.Visible = false;

            chatBox.Enabled = false;
            messageBox.Enabled = false;
            messageBox.ForeColor = Color.Gray;
            messageBox.Text = "Введите сообщение... (Enter - отправить)";

            usernameBox.Enabled = true;

            statusLabel.Visible = false;

            _isInRoom = false;
            _isHost = false;
            _currentRoomIP = "";

            this.Text = "Secret Chat";
        }

        // --- РАБОТА С ЧАТОМ ---

        private void AddSystemMessage(string message)
        {
            string formattedMessage = $"[{DateTime.Now:HH:mm}] ⚡ {message}";
            AddMessageToChat(formattedMessage);
        }

        private void AddMessageToChat(string message)
        {
            chatBox.Items.Add(message);
            chatBox.SelectedIndex = chatBox.Items.Count - 1;
            chatBox.SelectedIndex = -1;
        }

        private void MessageTextBox_Enter(object sender, EventArgs e)
        {
            if (messageBox.ForeColor == Color.Gray)
            {
                messageBox.Text = "";
                messageBox.ForeColor = Color.Black;
            }
        }

        private void MessageTextBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(messageBox.Text) && _isInRoom)
            {
                messageBox.ForeColor = Color.Gray;
                messageBox.Text = "Введите сообщение... (Enter - отправить)";
            }
        }

        private void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift && _isInRoom)
            {
                e.SuppressKeyPress = true;
                SendMessage();
            }
        }

        private void SendMessage()
        {
            string message = messageBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(message) ||
                message == "Введите сообщение... (Enter - отправить)")
                return;

            // РАЗНЫЕ ПУТИ ДЛЯ ХОСТА И КЛИЕНТА
            if (_isHost)
            {
                SendMessageAsHost(message);
            }
            else
            {
                if (_networkManager != null)
                {
                    _networkManager.SendMessage(message);

                    string myMessage = $"[{DateTime.Now:HH:mm}] {_username}: {message}";
                    chatBox.Items.Add(myMessage);
                    chatBox.SelectedIndex = chatBox.Items.Count - 1;
                }
            }

            messageBox.Text = "";
            messageBox.Focus();
        }

        // ОБНОВЛЕННЫЙ МЕТОД для хоста
        private void SendMessageAsHost(string message)
        {
            if (_networkManager != null && _isHost)
            {
                _networkManager.BroadcastFromHost(message);

                string myMessage = $"[{DateTime.Now:HH:mm}] {_username}: {message}";
                chatBox.Items.Add(myMessage);
                chatBox.SelectedIndex = chatBox.Items.Count - 1;
            }
        }

        private void UsernameBox_TextChanged(object sender, EventArgs e)
        {
            _username = usernameBox.Text.Trim();
        }

        private void SecretChat_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isInRoom)
            {
                var result = MessageBox.Show("Вы находитесь в комнате. Выйти из программы?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    LeaveRoom();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }

        private void takeEmojiBtn_Click(object sender, EventArgs e)
        {
            if (emojiPopupVisible)
            {
                emojiPopup.Hide();
                emojiPopupVisible = false;
            }
            else
            {
                emojiPopup.ShowNearControl(takeEmojiBtn);
                emojiPopupVisible = true;
            }
        }

        private void pinFileBtn_Click(object sender, EventArgs e)
        {
            if (!_isInRoom)
            {
                MessageBox.Show("Войдите в комнату для отправки файлов",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                SendFile(openFileDialog.FileName);
            }
        }

        private async void SendFile(string filePath)
        {
            try
            {
                string fileName = Path.GetFileName(filePath);
                long fileSize = new FileInfo(filePath).Length;

                long maxSize = 10 * 1024 * 1024;
                if (fileSize > maxSize)
                {
                    MessageBox.Show($"Файл слишком большой! Максимум {maxSize / (1024 * 1024)}MB",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                byte[] fileData = File.ReadAllBytes(filePath);

                if (_networkManager != null)
                {
                    ChatFileItem fileItem = new ChatFileItem(_username, fileName, fileData);
                    chatBox.Items.Add(fileItem);
                    chatBox.SelectedIndex = chatBox.Items.Count - 1;

                    _networkManager.SendFile(fileName, fileData);

                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки файла: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnFileReceivedFromNetwork(string sender, string fileName, byte[] fileData)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnFileReceivedFromNetwork(sender, fileName, fileData)));
                return;
            }

            Console.WriteLine($"OnFileReceivedFromNetwork: {sender} отправил {fileName} ({fileData.Length} байт)");

            try
            {
                ChatFileItem fileItem = new ChatFileItem(sender, fileName, fileData);

                chatBox.Items.Add(fileItem);
                chatBox.SelectedIndex = chatBox.Items.Count - 1;
                chatBox.SelectedIndex = -1;

                System.Media.SystemSounds.Exclamation.Play();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в OnFileReceivedFromNetwork: {ex.Message}");
            }
        }

        private void SaveSelectedFile()
        {
            if (chatBox.SelectedItem is ChatFileItem fileItem)
            {
                SaveFile(fileItem);
            }
            else
            {
                MessageBox.Show("Выберите файл для сохранения",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SaveFile(ChatFileItem fileItem)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.FileName = fileItem.FileName;
            saveDialog.Filter = "Все файлы (*.*)|*.*";
            saveDialog.Title = "Сохранить файл";
            saveDialog.RestoreDirectory = true;

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllBytes(saveDialog.FileName, fileItem.FileData);

                    MessageBox.Show($"✅ Файл сохранен:\n{saveDialog.FileName}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Ошибка сохранения:\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenSelectedFile()
        {
            if (chatBox.SelectedItem is ChatFileItem fileItem)
            {
                OpenFile(fileItem);
            }
        }

        private void OpenFile(ChatFileItem fileItem)
        {
            try
            {
                string tempPath = Path.GetTempPath();
                string tempFile = Path.Combine(tempPath, fileItem.FileName);

                int counter = 1;
                while (File.Exists(tempFile))
                {
                    string nameWithoutExt = Path.GetFileNameWithoutExtension(fileItem.FileName);
                    string extension = Path.GetExtension(fileItem.FileName);
                    tempFile = Path.Combine(tempPath, $"{nameWithoutExt}_{counter}{extension}");
                    counter++;
                }

                File.WriteAllBytes(tempFile, fileItem.FileData);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = tempFile,
                    UseShellExecute = true
                });

                AddSystemMessage($"🔓 Файл открыт: {fileItem.FileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия файла: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chatBox_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int index = chatBox.IndexFromPoint(e.Location);
            if (index >= 0 && index < chatBox.Items.Count)
            {
                if (chatBox.Items[index] is ChatFileItem fileItem)
                {
                    ShowFileOptions(fileItem);
                }
            }
        }

        private void ShowFileOptions(ChatFileItem fileItem)
        {
            ContextMenuStrip miniMenu = new ContextMenuStrip();

            ToolStripMenuItem saveMini = new ToolStripMenuItem("💾 Сохранить");
            saveMini.Click += (s, e) => SaveFile(fileItem);

            ToolStripMenuItem openMini = new ToolStripMenuItem("🔓 Открыть");
            openMini.Click += (s, e) => OpenFile(fileItem);

            miniMenu.Items.Add(saveMini);
            miniMenu.Items.Add(openMini);

            miniMenu.Show(Cursor.Position);
        }
    }
}