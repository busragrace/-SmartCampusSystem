using System.Collections.Generic;
using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Interfaces
{
    public interface ICampusDatabase
    {
        void AddUser(User user);
        List<User> GetUsers();
        void AddAnnouncement(Announcement announcement);
        List<Announcement> GetAnnouncements();
    }
}
