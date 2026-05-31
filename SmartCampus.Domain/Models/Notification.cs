using System;

namespace SmartCampus.Domain.Models
{
    public abstract class Notification
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string RecipientName { get; set; }
        public string Destination { get; set; } // E-posta adresi, Telefon numarası veya Cihaz Kimliği
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;
        public abstract string Channel { get; }

        protected Notification(string recipientName, string destination, string title, string message)
        {
            RecipientName = recipientName;
            Destination = destination;
            Title = title;
            Message = message;
        }

        public abstract string GetSendLog();
    }
}
