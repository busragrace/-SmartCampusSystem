using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Interfaces
{
    public interface ISubject
    {
        void Subscribe(IObserver observer);
        void Unsubscribe(IObserver observer);
        void NotifyObservers(Announcement announcement);
    }
}
