using System;
using System.Collections.Generic;
using SmartCampus.Domain.Models;
using SmartCampus.Domain.Singletons;

namespace SmartCampus.Domain.Entities
{
    public class Teacher : User
    {
        public override string Role => "Teacher";

        public Teacher(string name, string email, string phoneNumber, List<string> preferredChannels)
            : base(name, email, phoneNumber, preferredChannels)
        {
        }

        public override void Update(Announcement announcement)
        {
            SystemLogger.Instance.Log($"[ÖĞRETMEN OBSERVER] {Name} yeni duyurudan haberdar oldu: '{announcement.Title}'");
            NotificationCenter.Instance.RouteNotification(this, announcement);
        }
    }
}
