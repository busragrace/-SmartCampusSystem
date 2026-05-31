using System.Collections.Generic;
using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Models;
using SmartCampus.Domain.Interfaces;

namespace SmartCampus.Infrastructure
{
    public class InMemoryDatabase : ICampusDatabase
    {
        private readonly List<User> _users = new List<User>();
        private readonly List<Announcement> _announcements = new List<Announcement>();
        private readonly object _lock = new object();

        public void AddUser(User user)
        {
            lock (_lock)
            {
                _users.Add(user);
            }
        }

        public List<User> GetUsers()
        {
            lock (_lock)
            {
                return new List<User>(_users);
            }
        }

        public void AddAnnouncement(Announcement announcement)
        {
            lock (_lock)
            {
                _announcements.Add(announcement);
            }
        }

        public List<Announcement> GetAnnouncements()
        {
            lock (_lock)
            {
                return new List<Announcement>(_announcements);
            }
        }
    }
}
