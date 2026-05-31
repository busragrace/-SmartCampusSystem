using System;
using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Factories
{
    public class NotificationFactory
    {
        public static Notification CreateNotification(string channel, string recipientName, string destination, string title, string message)
        {
            return channel.Replace(" ", "").ToLower() switch
            {
                "email" => new EmailNotification(recipientName, destination, title, message),
                "sms" => new SMSNotification(recipientName, destination, title, message),
                "push" => new PushNotification(recipientName, destination, title, message),
                _ => throw new ArgumentException($"Bilinmeyen bildirim kanalı: {channel}")
            };
        }
    }
}
