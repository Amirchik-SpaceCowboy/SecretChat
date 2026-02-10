using System;

namespace SecretChat
{
    public class ChatFileItem
    {
        public string Sender { get; set; }
        public string FileName { get; set; }
        public byte[] FileData { get; set; }
        public long FileSize { get; set; }
        public DateTime SentTime { get; set; }

        public ChatFileItem(string sender, string fileName, byte[] fileData)
        {
            Sender = sender;
            FileName = fileName;
            FileData = fileData;
            FileSize = fileData.Length;
            SentTime = DateTime.Now;
        }

        // Для отображения в ListBox
        public override string ToString()
        {
            return $"[{SentTime:HH:mm}] 📎 {Sender}: {FileName} ({FormatFileSize()})";
        }

        private string FormatFileSize()
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = FileSize;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }
    }
}