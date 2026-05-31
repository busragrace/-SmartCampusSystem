using System;

namespace SmartCampus.Domain.Models
{
    public abstract class Announcement
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public abstract string Type { get; }

        protected Announcement(string title, string content)
        {
            Title = title;
            Content = content;
        }
    }
}
