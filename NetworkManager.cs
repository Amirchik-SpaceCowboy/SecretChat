using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace SecretChat
{
    public class NetworkManager
    {
        private TcpListener _server;
        private TcpClient _client;
        private NetworkStream _stream;
        private Thread _listenerThread;
        private bool _isRunning = false;
        private string _username;
        private Action<string, string> _onMessageReceived;

        private List<TcpClient> _connectedClients = new List<TcpClient>();

        public event Action<string, string, byte[]> OnFileReceived;

        public NetworkManager(string username, Action<string, string> onMessageReceived)
        {
            _username = username;
            _onMessageReceived = onMessageReceived;
        }

        // --- СЕРВЕРНАЯ ЧАСТЬ (для хоста) ---
        public void StartServer(int port = 8888)
        {
            try
            {
                _server = new TcpListener(IPAddress.Any, port);
                _server.Start();
                _isRunning = true;

                _listenerThread = new Thread(() => ListenForClients());
                _listenerThread.IsBackground = true;
                _listenerThread.Start();

                Console.WriteLine($"Сервер запущен на порту {port}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка запуска сервера: {ex.Message}");
            }
        }

        private void ListenForClients()
        {
            while (_isRunning)
            {
                try
                {
                    TcpClient client = _server.AcceptTcpClient();
                    Console.WriteLine("Клиент подключился!");

                    lock (_connectedClients)
                    {
                        _connectedClients.Add(client);
                    }

                    Thread clientThread = new Thread(() => HandleClient(client));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка приема подключения: {ex.Message}");
                }
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024 * 1024];
                int bytesRead;

                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string rawMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    if (rawMessage.StartsWith("FILE|"))
                    {
                        ProcessFileMessage(rawMessage, client);
                    }
                    else
                    {
                        string[] parts = rawMessage.Split('|');
                        if (parts.Length >= 2)
                        {
                            string sender = parts[0];
                            string message = parts[1];

                            if (message.Contains("подключился") && sender != _username)
                            {
                                string systemMsg = $"👤 {sender} подключился к чату";
                                _onMessageReceived?.Invoke("System", systemMsg);
                            }
                            else
                            {
                                _onMessageReceived?.Invoke(sender, message);
                            }

                            BroadcastMessage(rawMessage, client);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки клиента: {ex.Message}");
            }
        }

        private void ProcessFileMessage(string rawMessage, TcpClient senderClient)
        {
            try
            {
                string[] parts = rawMessage.Split('|');
                if (parts.Length >= 5)
                {
                    string sender = parts[1];
                    string fileName = parts[2];
                    long fileSize = long.Parse(parts[3]);

                    int headerLength = parts[0].Length + parts[1].Length +
                                      parts[2].Length + parts[3].Length + 4;

                    if (headerLength < rawMessage.Length)
                    {
                        string dataPart = rawMessage.Substring(headerLength);
                        byte[] fileData = Encoding.UTF8.GetBytes(dataPart);

                        if (fileData.Length > fileSize)
                        {
                            Array.Resize(ref fileData, (int)fileSize);
                        }

                        OnFileReceived?.Invoke(sender, fileName, fileData);

                        if (senderClient != null)
                        {
                            BroadcastMessage(rawMessage, senderClient);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки файла: {ex.Message}");
            }
        }

        // НОВЫЙ МЕТОД: рассылка сообщения всем клиентам
        private void BroadcastMessage(string message, TcpClient senderClient = null)
        {
            lock (_connectedClients)
            {
                foreach (var client in _connectedClients)
                {
                    if (senderClient != null && client == senderClient)
                        continue;

                    try
                    {
                        if (client.Connected)
                        {
                            NetworkStream stream = client.GetStream();
                            byte[] data = Encoding.UTF8.GetBytes(message);
                            stream.Write(data, 0, data.Length);
                            stream.Flush();
                            Console.WriteLine($"Отправлено клиенту: {message}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка отправки клиенту: {ex.Message}");
                    }
                }
            }
        }

        // --- КЛИЕНТСКАЯ ЧАСТЬ (для подключения к хосту) ---
        public bool ConnectToServer(string ipAddress, int port = 8888)
        {
            try
            {
                _client = new TcpClient();
                _client.Connect(ipAddress, port);
                _stream = _client.GetStream();

                _isRunning = true;

                SendMessage($"{_username} подключился");

                _listenerThread = new Thread(() => ListenForMessages());
                _listenerThread.IsBackground = true;
                _listenerThread.Start();

                Console.WriteLine($"Подключились к {ipAddress}:{port}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения: {ex.Message}");
                return false;
            }
        }

        private void ListenForMessages()
        {
            try
            {
                byte[] buffer = new byte[1024 * 1024];
                int bytesRead;

                while (_isRunning && _client.Connected)
                {
                    try
                    {
                        bytesRead = _stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                            Console.WriteLine($"Получено {bytesRead} байт: {message.Substring(0, Math.Min(100, message.Length))}...");

                            if (message.StartsWith("FILE|"))
                            {
                                Console.WriteLine("Обнаружен файл, обрабатываем...");
                                ProcessFileMessage(message);
                            }
                            else
                            {
                                string[] parts = message.Split('|');
                                if (parts.Length >= 2)
                                {
                                    string sender = parts[0];
                                    string msgContent = parts[1];

                                    if (msgContent.Contains("подключился") && sender != _username)
                                    {
                                        string systemMsg = $"👤 {sender} подключился к чату";
                                        _onMessageReceived?.Invoke("System", systemMsg);
                                    }
                                    else
                                    {
                                        _onMessageReceived?.Invoke(sender, msgContent);
                                    }
                                }
                            }
                        }
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine($"Ошибка чтения потока: {ex.Message}");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка приема сообщений: {ex.Message}");
            }
        }

        private void ProcessFileMessage(string message)
        {
            try
            {
                string[] parts = message.Split('|');

                if (parts.Length >= 5)
                {
                    string sender = parts[1];
                    string fileName = parts[2];

                    if (!long.TryParse(parts[3], out long fileSize))
                    {
                        Console.WriteLine($"Ошибка парсинга размера файла: {parts[3]}");
                        return;
                    }

                    Console.WriteLine($"Получен файл: {fileName} от {sender}, размер: {fileSize} байт");

                    int dataStartIndex = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        dataStartIndex += parts[i].Length + 1;
                    }

                    if (dataStartIndex < message.Length)
                    {
                        string dataPart = message.Substring(dataStartIndex);
                        byte[] fileData = Encoding.UTF8.GetBytes(dataPart);

                        
                        if (fileData.Length != fileSize)
                        {
                            Console.WriteLine($"Размер не совпадает! Ожидалось: {fileSize}, получено: {fileData.Length}");
                        }

                        Console.WriteLine($"Файл получен, вызываем событие...");
                        OnFileReceived?.Invoke(sender, fileName, fileData);
                    }
                    else
                    {
                        Console.WriteLine($"Нет данных файла в сообщении!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки файла: {ex.Message}");
            }
        }

        // --- ОТПРАВКА СООБЩЕНИЙ ---
        public void SendMessage(string message)
        {
            try
            {
                if (_stream != null && _stream.CanWrite)
                {
                    string formattedMessage = $"{_username}|{message}";
                    byte[] data = Encoding.UTF8.GetBytes(formattedMessage);
                    _stream.Write(data, 0, data.Length);
                    _stream.Flush();
                    Console.WriteLine($"Отправлено: {formattedMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка отправки: {ex.Message}");
            }
        }

        public void SendFile(string fileName, byte[] fileData)
        {
            try
            {
                if (_stream != null && _stream.CanWrite)
                {
                    string header = $"FILE|{_username}|{fileName}|{fileData.Length}|";
                    byte[] headerBytes = Encoding.UTF8.GetBytes(header);

                    byte[] message = new byte[headerBytes.Length + fileData.Length];
                    Buffer.BlockCopy(headerBytes, 0, message, 0, headerBytes.Length);
                    Buffer.BlockCopy(fileData, 0, message, headerBytes.Length, fileData.Length);

                    _stream.Write(message, 0, message.Length);
                    _stream.Flush();

                    Console.WriteLine($"Файл отправлен: {fileName} ({fileData.Length} байт)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка отправки файла: {ex.Message}");
            }
        }


        // НОВЫЙ МЕТОД: хост отправляет сообщение всем
        public void BroadcastFromHost(string message)
        {
            if (_isRunning && _connectedClients.Count > 0)
            {
                string formattedMessage = $"{_username}|{message}";
                BroadcastMessage(formattedMessage);
            }
        }

        // --- ОСТАНОВКА ---
        public void Stop()
        {
            _isRunning = false;

            if (_client != null && _client.Connected)
            {
                SendMessage("Покинул чат");
            }

            lock (_connectedClients)
            {
                foreach (var client in _connectedClients)
                {
                    client.Close();
                }
                _connectedClients.Clear();
            }

            _stream?.Close();
            _client?.Close();
            _server?.Stop();

            _listenerThread?.Join(1000);
        }
    }
}