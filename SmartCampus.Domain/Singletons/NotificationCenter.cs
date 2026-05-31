using System;
using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Models;
using SmartCampus.Domain.Factories;

namespace SmartCampus.Domain.Singletons
{
    public sealed class NotificationCenter
    {
        private static readonly Lazy<NotificationCenter> _instance =
            new Lazy<NotificationCenter>(() => new NotificationCenter());

        public static NotificationCenter Instance => _instance.Value;

        private NotificationCenter()
        {
        }

        public void RouteNotification(User user, Announcement announcement)
        {
            foreach (var channel in user.PreferredChannels)
            {
                string destination = channel.Replace(" ", "").ToLower() switch
                {
                    "email" => user.Email,
                    "sms" => user.PhoneNumber,
                    "push" => $"{user.Name.Replace(" ", "")}_DeviceToken",
                    _ => "Bilinmeyen"
                };

                string title = $"Yeni Kampüs Duyurusu: {announcement.Title}";
                string message = $"Sayın {user.Name}, {announcement.Type} kategorisinde yeni bir duyuru yayınlandı. İçerik: {announcement.Content}";

                try
                {
                    var notification = NotificationFactory.CreateNotification(channel, user.Name, destination, title, message);
                    SystemLogger.Instance.LogNotification(notification);
                }
                catch (Exception ex)
                {
                    SystemLogger.Instance.Log($"Hata: Bildirim oluşturulamadı. Kanal: {channel}, Hata: {ex.Message}");
                }
            }
        }
    }
}
