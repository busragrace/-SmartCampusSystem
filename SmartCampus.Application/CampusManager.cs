using System.Collections.Generic;
using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Models;
using SmartCampus.Domain.Factories;
using SmartCampus.Domain.Singletons;
using SmartCampus.Domain.Interfaces;

namespace SmartCampus.Application
{
    public class CampusManager
    {
        private readonly ICampusDatabase _database;
        private readonly AnnouncementPublisher _publisher;

        public CampusManager(ICampusDatabase database)
        {
            _database = database;
            _publisher = new AnnouncementPublisher();
        }

        public void RegisterUser(string name, string role, string email, string phoneNumber, List<string> preferredChannels)
        {
            User user = role.Replace(" ", "").ToLower() switch
            {
                "student" => new Student(name, email, phoneNumber, preferredChannels),
                "teacher" => new Teacher(name, email, phoneNumber, preferredChannels),
                _ => throw new System.ArgumentException($"Bilinmeyen rol: {role}")
            };

            _database.AddUser(user);
            _publisher.Subscribe(user);
            SystemLogger.Instance.Log($"[CAMPUS MANAGER] Yeni kullanıcı kaydedildi ve yayıncıya abone yapıldı: {name} ({role})");
        }

        public void PublishAnnouncement(string type, string title, string content)
        {
            // Factory deseni kullanılarak Duyuru nesnesi oluşturuluyor
            var announcement = AnnouncementFactory.CreateAnnouncement(type, title, content);

            // Veritabanına kaydet
            _database.AddAnnouncement(announcement);

            // Observer yapısı ile aboneleri bilgilendir
            _publisher.NotifyObservers(announcement);

            SystemLogger.Instance.Log($"[CAMPUS MANAGER] Duyuru işlemi tamamlandı: '{title}'");
        }

        public List<User> GetUsers()
        {
            return _database.GetUsers();
        }

        public List<Announcement> GetAnnouncements()
        {
            return _database.GetAnnouncements();
        }

        public List<string> GetLogs()
        {
            return SystemLogger.Instance.GetLogs();
        }

        public void ClearLogs()
        {
            SystemLogger.Instance.Clear();
        }
    }
}
