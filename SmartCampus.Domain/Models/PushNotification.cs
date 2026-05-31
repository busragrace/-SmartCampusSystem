namespace SmartCampus.Domain.Models
{
    public class PushNotification : Notification
    {
        public override string Channel => "Push";

        public PushNotification(string recipientName, string destination, string title, string message)
            : base(recipientName, destination, title, message)
        {
        }

        public override string GetSendLog()
        {
            return $"[MOBİL PUSH] Alıcı: {RecipientName} (Cihaz: {Destination}) | Başlık: {Title} | İçerik: {Message}";
        }
    }
}
