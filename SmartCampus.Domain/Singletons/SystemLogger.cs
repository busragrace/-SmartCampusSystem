using System;
using System.Collections.Generic;
using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Singletons
{
    public sealed class SystemLogger
    {
        private static readonly Lazy<SystemLogger> _instance =
            new Lazy<SystemLogger>(() => new SystemLogger());

        public static SystemLogger Instance => _instance.Value;

        private readonly List<string> _logs = new List<string>();
        private readonly object _lock = new object();

        private SystemLogger()
        {
        }

        public void Log(string message)
        {
            lock (_lock)
            {
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                _logs.Add(logEntry);
                Console.WriteLine(logEntry);
            }
        }

        public void LogNotification(Notification notification)
        {
            Log($"Bildirim Gönderildi: {notification.GetSendLog()}");
        }

        public List<string> GetLogs()
        {
            lock (_lock)
            {
                return new List<string>(_logs);
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _logs.Clear();
            }
        }
    }
}
