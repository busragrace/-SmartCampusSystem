namespace SmartCampus.Domain.Models
{
    public class EventAnnouncement : Announcement
    {
        public override string Type => "Event";

        public EventAnnouncement(string title, string content) : base(title, content)
        {
        }
    }
}
