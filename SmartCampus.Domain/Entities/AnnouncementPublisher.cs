using System.Collections.Generic;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Domain.Models;
using SmartCampus.Domain.Singletons;

namespace SmartCampus.Domain.Entities
{
    public class AnnouncementPublisher : ISubject
    {
        private readonly List<IObserver> _observers = new List<IObserver>();
        private readonly object _lock = new object();

        public void Subscribe(IObserver observer)
        {
            lock (_lock)
            {
                if (!_observers.Contains(observer))
                {
                    _observers.Add(observer);
                    SystemLogger.Instance.Log($"[PUBLISHER] Yeni abone eklendi: {observer.Name} ({observer.Role})");
                }
            }
        }

        public void Unsubscribe(IObserver observer)
        {
            lock (_lock)
            {
                if (_observers.Contains(observer))
                {
                    _observers.Remove(observer);
                    SystemLogger.Instance.Log($"[PUBLISHER] Abone ayrıldı: {observer.Name} ({observer.Role})");
                }
            }
        }

        public void NotifyObservers(Announcement announcement)
        {
            SystemLogger.Instance.Log($"[PUBLISHER] '{announcement.Title}' başlıklı duyuru yayınlanıyor... [{announcement.Type}]");

            List<IObserver> observersToNotify;
            lock (_lock)
            {
                observersToNotify = new List<IObserver>(_observers);
            }

            foreach (var observer in observersToNotify)
            {
                observer.Update(announcement);
            }
        }
    }
}
