using System;
using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Factories
{
    public class AnnouncementFactory
    {
        public static Announcement CreateAnnouncement(string type, string title, string content)
        {
            return type.Replace(" ", "").ToLower() switch
            {
                "exam" => new ExamAnnouncement(title, content),
                "foodmenu" => new FoodMenuAnnouncement(title, content),
                "event" => new EventAnnouncement(title, content),
                "library" => new LibraryAnnouncement(title, content),
                _ => throw new ArgumentException($"Bilinmeyen duyuru tipi: {type}")
            };
        }
    }
}
