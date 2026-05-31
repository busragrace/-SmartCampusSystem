namespace SmartCampus.Domain.Models
{
    public class ExamAnnouncement : Announcement
    {
        public override string Type => "Exam";

        public ExamAnnouncement(string title, string content) : base(title, content)
        {
        }
    }
}
