namespace SmartCampus.Domain.Models
{
    public class SMSNotification : Notification
    {
        public override string Channel => "SMS";

        public SMSNotification(string recipientName, string destination, string title, string message)
            : base(recipientName, destination, title, message)
        {
        }

        public override string GetSendLog()
        {
            return $"[SMS] Alıcı: {RecipientName} ({Destination}) | İçerik: {Message}";
        }
    }
}
