namespace SmartCampus.Domain.Models
{
    public class EmailNotification : Notification
    {
        public override string Channel => "Email";

        public EmailNotification(string recipientName, string destination, string title, string message)
            : base(recipientName, destination, title, message)
        {
        }

        public override string GetSendLog()
        {
            return $"[E-POSTA] Alıcı: {RecipientName} ({Destination}) | Başlık: {Title} | İçerik: {Message}";
        }
    }
}
