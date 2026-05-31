namespace SmartCampus.Domain.Models
{
    public class FoodMenuAnnouncement : Announcement
    {
        public override string Type => "FoodMenu";

        public FoodMenuAnnouncement(string title, string content) : base(title, content)
        {
        }
    }
}
