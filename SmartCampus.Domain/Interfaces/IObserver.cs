using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Interfaces
{
    public interface IObserver
    {
        string Id { get; }
        string Name { get; }
        string Role { get; } // "Student" veya "Teacher"
        List<string> PreferredChannels { get; } // "Email", "SMS", "Push"
        void Update(Announcement announcement);
    }
}
