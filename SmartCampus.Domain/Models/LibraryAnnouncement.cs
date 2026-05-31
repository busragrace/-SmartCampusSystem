namespace SmartCampus.Domain.Models
{
    public class LibraryAnnouncement : Announcement
    {
        public override string Type => "Library";

        public LibraryAnnouncement(string title, string content) : base(title, content)
        {
        }
    }
}
